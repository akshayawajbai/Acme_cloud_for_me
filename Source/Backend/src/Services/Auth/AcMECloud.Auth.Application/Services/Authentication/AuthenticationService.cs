namespace AcMECloud.Auth.Application.Services.Authentication
{
    /// <summary>
    /// The sign-in of AcMECloud, phase Admin 01 (Doc/Migration/Admin/01-SignIn) and phase HeadOffice 01 (Doc/Migration/HeadOffice/01-SignIn):
    /// the legacy portal sign-in on the existing admin_portal users and the legacy head-office sign-in on the users of each head office's own
    /// database (ADR-020), the SSO hand-over to the portal with the Portal and HeadOfficeCode claims (ADR-021), Change Password, the legacy
    /// four-step Forgot Password (admin portal) and the role switch. Passwords are encrypted with the existing system's scheme
    /// (ILegacyPasswordCipher) and compared in the existing queries; no password is logged or returned.
    /// </summary>
    /// <param name="userSource">The portal users of admin_portal.</param>
    /// <param name="headOfficeSources">Resolves a head office and the user source of its own database (ADR-020).</param>
    /// <param name="codeStore">The one-time SSO codes.</param>
    /// <param name="resetCodeStore">The forgot-password confirmation codes.</param>
    /// <param name="passwordCipher">The existing system's password encryption.</param>
    /// <param name="mailService">The SMTP mail service (forgot-password mail).</param>
    /// <param name="tokenGenerator">The JWT issuer.</param>
    /// <param name="userContext">The signed-in user (Change Password, role switch).</param>
    /// <param name="timeProvider">The clock.</param>
    /// <param name="logger">The logger.</param>
    public class AuthenticationService(ISignInUserSource userSource, IHeadOfficeSignInSourceFactory headOfficeSources, ISsoCodeStore codeStore, IResetCodeStore resetCodeStore, ILegacyPasswordCipher passwordCipher, ISmtpMailService mailService, IAccessTokenGenerator tokenGenerator, UserContextData userContext, TimeProvider timeProvider, ILogger<AuthenticationService> logger): IAuthenticationService
    {
        #region POST Methods

        /// <summary>
        /// Signs a user in with the legacy fields and answers with the portal and a one-time code.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy portal sign-in (Account/portal/Default.aspx).
        /// Request Flow: AuthenticationController.SignIn() -> AuthenticationService.SignInAsync() -> ISignInUserSource.
        /// Validation Details: SignInDTOValidator (head-office code, user name and password present, within their limits).
        /// Business Logic: The head-office code is lower-cased as the legacy does. "portal" signs in on admin_portal, unchanged. Any other code is a
        /// head office (phase HeadOffice 01, ADR-020): it must be registered and activated, and its database must be configured and reachable,
        /// never with a fallback to admin_portal. Every head-office refusal answers the one legacy message 3, the same as a wrong password (owner
        /// decision D-HO01.5: an anonymous caller cannot tell an unknown, a not activated or an unreachable head office from a wrong password; the
        /// reason is only in the log). As the legacy UserSystem.AuthenticateUser, the password is encrypted, the double-encrypted value is tried
        /// first and then the single-encrypted one, both with STATUS = 1, in the chosen database. A head-office user with a branch code is refused
        /// with the legacy message 3 (HO-Q12a: a branch user never gets a head-office session). A user found gets a one-time code
        /// (SsoCodeLifetimeSeconds) for the Admin portal, or for the HeadOffice portal with the resolved head-office code and name; a head-office
        /// session is never forced to change the password (HO-Q8: the legacy redirect is commented out).
        /// Repository Interaction: IHeadOfficeSignInSourceFactory.ForHeadOfficeAsync(); ISignInUserSource.FindByCredentialsAsync() of the chosen database.
        /// Response Details: 200 with SsoSignInResult; 401 InvalidCredentials (every refusal, the head office's database unreachable included);
        /// 500 on an exception of the admin portal's sign-in (logged).
        /// </remarks>
        /// <param name="input">Head-office code, user name and password.</param>
        /// <returns>The ResultArgs of the sign-in.</returns>
        public async Task<ResultArgs> SignInAsync(SignInDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            string headOfficeCode = input.HeadOfficeCode.ToLowerInvariant();
            bool isAdminPortal = string.Equals(headOfficeCode, AuthenticationLimits.PortalHeadOfficeCode, StringComparison.Ordinal);
            try
            {
                var source = userSource;
                var headOffice = isAdminPortal ? null : await headOfficeSources.ForHeadOfficeAsync(headOfficeCode);
                if (headOffice is not null)
                {
                    if (headOffice.State == HeadOfficeSourceState.NotAvailable)
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.HeadOfficeNotAvailable, headOffice.HeadOfficeCode);
                        result.StatusCode = ErrorCodes.UnAuthorized;
                        result.StatusMessage = AuthMessages.InvalidCredentials;
                        return result;
                    }

                    if (headOffice.State != HeadOfficeSourceState.Ready || headOffice.Source is null)
                    {
                        if (headOffice.State == HeadOfficeSourceState.NotActivated)
                        {
                            AppLogger.LogWarning(logger, null, AuthLogMessages.HeadOfficeNotActivated, headOffice.HeadOfficeCode);
                        }

                        AppLogger.LogWarning(logger, null, AuthLogMessages.SignInRefused, HashEncryption.Sha256Hex(input.UserName.Trim().ToUpperInvariant()));
                        result.StatusCode = ErrorCodes.UnAuthorized;
                        result.StatusMessage = AuthMessages.InvalidCredentials;
                        return result;
                    }

                    source = headOffice.Source;
                }

                string encryptedPassword = passwordCipher.Encrypt(input.Password);
                var user = await source.FindByCredentialsAsync(input.UserName, passwordCipher.Encrypt(encryptedPassword)) ?? await source.FindByCredentialsAsync(input.UserName, encryptedPassword);
                if (user is null)
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.SignInRefused, HashEncryption.Sha256Hex(input.UserName.Trim().ToUpperInvariant()));
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = AuthMessages.InvalidCredentials;
                    return result;
                }

                if (headOffice is not null && !string.IsNullOrEmpty(user.BranchCode))
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.BranchUserRefused, user.UserId, headOffice.HeadOfficeCode);
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = AuthMessages.InvalidCredentials;
                    return result;
                }

                user.Portal = headOffice is null ? SsoPortals.Admin : SsoPortals.HeadOffice;
                if (headOffice is not null)
                {
                    user.HeadOfficeCode = headOffice.HeadOfficeCode;
                    user.OrganizationCode = headOffice.HeadOfficeCode;
                    user.OrganizationName = headOffice.HeadOfficeName;
                    user.MustChangePassword = false;
                }

                string code = HashEncryption.CreateToken(AuthenticationLimits.SsoCodeBytes);
                var expiresAt = timeProvider.GetUtcNow().UtcDateTime.AddSeconds(AuthenticationLimits.SsoCodeLifetimeSeconds);
                codeStore.Save(code, new SsoCodeGrant { User = user, Portal = user.Portal, ExpiresAt = expiresAt });
                AppLogger.LogInformation(logger, null, AuthLogMessages.SsoCodeIssued, user.UserId, user.Portal);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.SignedIn;
                result.ResultData = new SsoSignInResult { Portal = user.Portal, Code = code, ExpiresAt = expiresAt };
            }
            catch (DbException ex) when (!isAdminPortal)
            {
                AppLogger.LogWarning(logger, ex, AuthLogMessages.HeadOfficeNotAvailable, headOfficeCode);
                result.StatusCode = ErrorCodes.UnAuthorized;
                result.StatusMessage = AuthMessages.InvalidCredentials;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.SignInFailed);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Exchanges a one-time code for the portal's session.
        /// </summary>
        /// <remarks>
        /// Purpose: The SSO hand-over (ADR-002): the portal turns the code it received into a session.
        /// Request Flow: AuthenticationController.ExchangeSsoCode() -> AuthenticationService.ExchangeSsoCodeAsync() -> ISsoCodeStore, ISignInUserSource.
        /// Validation Details: ExchangeSsoCodeDTOValidator (code present and short enough, a known portal).
        /// Business Logic: The code is redeemed once; an expired code or one issued for another portal is refused. The token carries the user, the
        /// role, the Portal the code was issued for and the head-office code (ADR-021: empty for the admin portal, the signed-in head office for a
        /// head-office session). Admin portal: the menu the role may see (AcMECloud's menu tables, ADR-016: all of it for the Admin role),
        /// MustChangePassword (legacy PASSWORD_STATUS = 0), AllRights for the Admin role 1 and the rights the role holds. Head-office portal
        /// (ADR-022): the head office is resolved again and must still be activated and reachable; the menu is the head-office menu after the
        /// head office's rules, AllRights for the legacy roles 1 and 2, the legacy rights of the head office's database, the organization code and
        /// name, and MustChangePassword false (HO-Q8).
        /// Repository Interaction: IHeadOfficeSignInSourceFactory.ForHeadOfficeAsync(); ISignInUserSource.GetMenuAsync(), GetRightsAsync() of the portal's database.
        /// Response Details: 200 with SessionResult; 401 SsoCodeInvalid; 503 SignInNotAvailable; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The code and the portal that presents it.</param>
        /// <returns>The ResultArgs of the exchange.</returns>
        public async Task<ResultArgs> ExchangeSsoCodeAsync(ExchangeSsoCodeDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var grant = codeStore.TryRedeem(input.Code);
                if (grant is null || grant.ExpiresAt <= timeProvider.GetUtcNow().UtcDateTime)
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.SsoCodeRefused, input.Portal);
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = AuthMessages.SsoCodeInvalid;
                    return result;
                }

                if (!string.Equals(grant.Portal, input.Portal, StringComparison.Ordinal))
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.SsoCodePortalMismatch, grant.User.UserId, grant.Portal, input.Portal);
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = AuthMessages.SsoCodeInvalid;
                    return result;
                }

                var user = grant.User;
                var source = userSource;
                bool allRights = user.RoleId == AuthenticationLimits.AdminRoleId;
                if (string.Equals(grant.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal))
                {
                    var headOffice = await headOfficeSources.ForHeadOfficeAsync(user.HeadOfficeCode);
                    if (headOffice.State != HeadOfficeSourceState.Ready || headOffice.Source is null)
                    {
                        AppLogger.LogWarning(logger, null, headOffice.State == HeadOfficeSourceState.NotAvailable ? AuthLogMessages.HeadOfficeNotAvailable : AuthLogMessages.HeadOfficeNotActivated, user.HeadOfficeCode);
                        result.StatusCode = headOffice.State == HeadOfficeSourceState.NotAvailable ? AuthErrorCodes.ServiceUnavailable : ErrorCodes.UnAuthorized;
                        result.StatusMessage = headOffice.State == HeadOfficeSourceState.NotAvailable ? AuthMessages.SignInNotAvailable : AuthMessages.SsoCodeInvalid;
                        return result;
                    }

                    source = headOffice.Source;
                    allRights = user.RoleId is AuthenticationLimits.AdminRoleId or AuthenticationLimits.BranchAdminRoleId;
                }

                var token = tokenGenerator.CreateAccessToken(new UserDetails { UserId = user.UserId, UserName = user.UserName, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, RoleId = user.RoleId, RoleName = user.RoleName, HeadOfficeCode = user.HeadOfficeCode, BranchCode = user.BranchCode, Portal = grant.Portal, IsActive = true });
                var menu = await source.GetMenuAsync(user.RoleId, allRights);
                var rights = await source.GetRightsAsync(user.RoleId, allRights);
                AppLogger.LogInformation(logger, null, AuthLogMessages.SessionIssued, user.UserId, user.RoleId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.SignedIn;
                result.ResultData = new SessionResult
                {
                    Portal = grant.Portal,
                    Token = token.Token,
                    ExpiresAt = token.ExpiresAt,
                    User = new SessionUserResult { UserId = user.UserId, OrganizationId = user.OrganizationId, OrganizationName = user.OrganizationName, OrganizationCode = user.OrganizationCode, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, RoleId = user.RoleId, RoleName = user.RoleName },
                    Roles = [.. user.Roles],
                    Menu = menu,
                    MustChangePassword = user.MustChangePassword,
                    AllRights = allRights,
                    Rights = rights
                };
            }
            catch (DbException ex) when (string.Equals(input.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal))
            {
                AppLogger.LogWarning(logger, ex, AuthLogMessages.HeadOfficeNotAvailable, input.Portal);
                result.StatusCode = AuthErrorCodes.ServiceUnavailable;
                result.StatusMessage = AuthMessages.SignInNotAvailable;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.ExchangeSsoCodeFailed);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Forgot password, step 1: checks the user name.
        /// </summary>
        /// <remarks>
        /// Purpose: The user name box of the legacy ForgotPassword.aspx (txtUserName_TextChanged).
        /// Request Flow: AuthenticationController.ForgotPassword() -> AuthenticationService.ForgotPasswordAsync() -> ISignInUserSource.
        /// Validation Details: AccountUserNameDTOValidator.
        /// Business Logic: As the legacy page, an unknown user name is told (legacy behaviour kept on the owner's instruction).
        /// Repository Interaction: ISignInUserSource.FindResetUserAsync().
        /// Response Details: 200 ChooseResetChannel; 422 UserNameIncorrect; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user name.</param>
        /// <returns>The ResultArgs of the check.</returns>
        public async Task<ResultArgs> ForgotPasswordAsync(AccountUserNameDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var user = await userSource.FindResetUserAsync(input.UserName);
                result.StatusCode = user is null ? ErrorCodes.UnprocessableEntity : ErrorCodes.Success;
                result.StatusMessage = user is null ? AuthMessages.UserNameIncorrect : AuthMessages.ChooseResetChannel;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.ForgotPasswordFailed);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Forgot password, step 2: sends a new 4-digit confirmation code by SMS or e-mail.
        /// </summary>
        /// <remarks>
        /// Purpose: The SMS / Email choice and the resend button of the legacy ForgotPassword.aspx (SendSecurityCode, SendConfirmationCode).
        /// Request Flow: AuthenticationController.SendResetCode() -> AuthenticationService.SendResetCodeAsync() -> ISignInUserSource, IResetCodeStore, ISmtpMailService.
        /// Validation Details: SendResetCodeDTOValidator (user name, channel Sms or Email).
        /// Business Logic: SMS: no SMS gateway is configured yet, so it answers SmsNotAvailable and no code is made. Email: the legacy subject and
        /// text to user_info.EMAIL_ID; only once the mail was sent, the code replaces any earlier one of the user (keyed by USER_ID) and is held
        /// for ResetCodeLifetimeMinutes (the legacy session timeout), so an unsent code can never be guessed.
        /// Repository Interaction: ISignInUserSource.FindResetUserAsync().
        /// Response Details: 200 ResetCodeSent; 422 UserNameIncorrect; 503 SmsNotAvailable or ResetCodeNotSent; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user name and the channel.</param>
        /// <returns>The ResultArgs of the send.</returns>
        public async Task<ResultArgs> SendResetCodeAsync(SendResetCodeDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var user = await userSource.FindResetUserAsync(input.UserName);
                if (user is null)
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.UserNameIncorrect;
                    return result;
                }

                if (string.Equals(input.Channel, ResetCodeChannels.Sms, StringComparison.Ordinal))
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.ResetCodeNotSent, user.UserId, input.Channel);
                    result.StatusCode = AuthErrorCodes.ServiceUnavailable;
                    result.StatusMessage = AuthMessages.SmsNotAvailable;
                    return result;
                }

                string code = CommonMethods.GenerateOtp(AuthenticationLimits.ResetCodeDigits);
                bool sent = !string.IsNullOrWhiteSpace(user.EmailId) && await mailService.SendMailAsync(MailContents.LegacyConfirmationCodeSubject, MailContents.LegacyConfirmationCode(code), user.EmailId);
                if (!sent)
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.ResetCodeNotSent, user.UserId, input.Channel);
                    result.StatusCode = AuthErrorCodes.ServiceUnavailable;
                    result.StatusMessage = AuthMessages.ResetCodeNotSent;
                    return result;
                }

                resetCodeStore.Save(user.UserId, new ResetCodeGrant { Code = code, ExpiresAt = timeProvider.GetUtcNow().UtcDateTime.AddMinutes(AuthenticationLimits.ResetCodeLifetimeMinutes) });
                AppLogger.LogInformation(logger, null, AuthLogMessages.ResetCodeSent, user.UserId, input.Channel);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.ResetCodeSent;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.ForgotPasswordFailed);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Forgot password, step 3: checks the confirmation code.
        /// </summary>
        /// <remarks>
        /// Purpose: The confirmation code box of the legacy ForgotPassword.aspx (txtConfirmationCode_TextChanged).
        /// Request Flow: AuthenticationController.VerifyResetCode() -> AuthenticationService.VerifyResetCodeAsync() -> ISignInUserSource, IResetCodeStore.
        /// Validation Details: VerifyResetCodeDTOValidator (user name, 4 digits).
        /// Business Logic: The user name is resolved to its USER_ID; the code must equal the one held for that user and not be expired; it is then
        /// marked verified. Each wrong code is counted; at AuthenticationLimits.ResetCodeMaxAttempts the code is cleared and a new one must be sent
        /// (owner decision, not legacy: it stops guessing the 4 digits).
        /// Repository Interaction: ISignInUserSource.FindResetUserAsync().
        /// Response Details: 200 ResetCodeVerified; 422 ResetCodeIncorrect; 422 ResetCodeAttemptsExceeded; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user name and the code.</param>
        /// <returns>The ResultArgs of the check.</returns>
        public async Task<ResultArgs> VerifyResetCodeAsync(VerifyResetCodeDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var user = await userSource.FindResetUserAsync(input.UserName);
                var grant = user is null ? null : resetCodeStore.Get(user.UserId);
                if (user is null || grant is null || grant.ExpiresAt <= timeProvider.GetUtcNow().UtcDateTime)
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.ResetCodeIncorrect;
                    return result;
                }

                if (!string.Equals(grant.Code, input.Code, StringComparison.Ordinal))
                {
                    if (grant.RegisterFailedAttempt() >= AuthenticationLimits.ResetCodeMaxAttempts)
                    {
                        resetCodeStore.Remove(user.UserId);
                        AppLogger.LogWarning(logger, null, AuthLogMessages.ResetCodeAttemptsExceeded, user.UserId, AuthenticationLimits.ResetCodeMaxAttempts);
                        result.StatusCode = ErrorCodes.UnprocessableEntity;
                        result.StatusMessage = AuthMessages.ResetCodeAttemptsExceeded;
                        return result;
                    }

                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.ResetCodeIncorrect;
                    return result;
                }

                grant.Verified = true;
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.ResetCodeVerified;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.ForgotPasswordFailed);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Forgot password, step 4: sets the new password after a verified code.
        /// </summary>
        /// <remarks>
        /// Purpose: The Set Password button of the legacy ForgotPassword.aspx (SetPasswordButton_click).
        /// Request Flow: AuthenticationController.ResetPassword() -> AuthenticationService.ResetPasswordAsync() -> IResetCodeStore, ISignInUserSource.
        /// Validation Details: ResetPasswordDTOValidator (user name, 4-digit code, the legacy password rule, the confirmation).
        /// Business Logic: The user name is resolved to its USER_ID; the code held for that user must be verified, equal and not expired (the legacy
        /// page showed the password panel only after the code matched) and is claimed once (atomic, so a second reset with the same code fails);
        /// the password is encrypted and stored for that USER_ID with PASSWORD_STATUS = 1, and the code is forgotten. A wrong code counts towards
        /// AuthenticationLimits.ResetCodeMaxAttempts like in step 3; at the limit the code is cleared.
        /// Repository Interaction: ISignInUserSource.FindResetUserAsync(), UpdatePasswordAsync().
        /// Response Details: 200 PasswordChanged; 422 ResetCodeIncorrect; 422 ResetCodeAttemptsExceeded; 422 UserNameIncorrect when no row was changed;
        /// 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The user name, the verified code and the new password.</param>
        /// <returns>The ResultArgs of the reset.</returns>
        public async Task<ResultArgs> ResetPasswordAsync(ResetPasswordDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            try
            {
                var user = await userSource.FindResetUserAsync(input.UserName);
                var grant = user is null ? null : resetCodeStore.Get(user.UserId);
                if (user is not null && grant is not null && !string.Equals(grant.Code, input.Code, StringComparison.Ordinal) && grant.RegisterFailedAttempt() >= AuthenticationLimits.ResetCodeMaxAttempts)
                {
                    resetCodeStore.Remove(user.UserId);
                    AppLogger.LogWarning(logger, null, AuthLogMessages.ResetCodeAttemptsExceeded, user.UserId, AuthenticationLimits.ResetCodeMaxAttempts);
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.ResetCodeAttemptsExceeded;
                    return result;
                }

                if (user is null || grant is null || !grant.Verified || grant.ExpiresAt <= timeProvider.GetUtcNow().UtcDateTime || !string.Equals(grant.Code, input.Code, StringComparison.Ordinal) || !grant.TryClaim())
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.ResetCodeIncorrect;
                    return result;
                }

                resetCodeStore.Remove(user.UserId);
                if (await userSource.UpdatePasswordAsync(user.UserId, passwordCipher.Encrypt(input.NewPassword)) == 0)
                {
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.UserNameIncorrect;
                    return result;
                }

                AppLogger.LogInformation(logger, null, AuthLogMessages.PasswordChanged, user.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.PasswordChanged;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.ForgotPasswordFailed);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Changes the signed-in user's password.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy ChangePassword.aspx, also the forced change after sign-in (PASSWORD_STATUS = 0).
        /// Request Flow: AuthenticationController.ChangePassword() -> AuthenticationService.ChangePasswordAsync() -> ISignInUserSource.
        /// Validation Details: ChangePasswordDTOValidator (current password, the legacy password rule, the confirmation).
        /// Business Logic: The user is the signed-in user (UserContextData), never a value of the request, and must still be active (a deactivated
        /// user is refused even with a valid token). The database is the token's (ADR-021): admin_portal for the Admin portal, the signed-in head
        /// office's own database for the HeadOffice portal (resolved again, ADR-020); a token of no served portal is refused. As the legacy, the
        /// current password is checked (User.CheckOldPassword), then the new one is stored with PASSWORD_STATUS = 1 (User.ResetPassword).
        /// Repository Interaction: IHeadOfficeSignInSourceFactory.ForHeadOfficeAsync(); ISignInUserSource.GetByIdAsync(), IsCurrentPasswordAsync(), UpdatePasswordAsync().
        /// Response Details: 200 PasswordChanged; 401 without a signed-in or active user or a served portal; 422 CurrentPasswordIncorrect;
        /// 503 SignInNotAvailable when the head office's database is not available; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The current password and the new password.</param>
        /// <returns>The ResultArgs of the change.</returns>
        public async Task<ResultArgs> ChangePasswordAsync(ChangePasswordDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            if (userContext.UserId <= 0)
            {
                result.StatusCode = ErrorCodes.UnAuthorized;
                result.StatusMessage = ErrorMessages.UnAuthorized;
                return result;
            }

            try
            {
                var source = string.Equals(userContext.Portal, SsoPortals.Admin, StringComparison.Ordinal) ? userSource : null;
                var headOffice = string.Equals(userContext.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal) ? await headOfficeSources.ForHeadOfficeAsync(userContext.HeadOfficeCode) : null;
                source ??= headOffice?.State == HeadOfficeSourceState.Ready ? headOffice.Source : null;
                if (source is null)
                {
                    if (headOffice?.State == HeadOfficeSourceState.NotAvailable)
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.HeadOfficeNotAvailable, userContext.HeadOfficeCode);
                    }
                    else
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.SessionPortalRefused, userContext.UserId, userContext.Portal);
                    }

                    result.StatusCode = headOffice?.State == HeadOfficeSourceState.NotAvailable ? AuthErrorCodes.ServiceUnavailable : ErrorCodes.UnAuthorized;
                    result.StatusMessage = headOffice?.State == HeadOfficeSourceState.NotAvailable ? AuthMessages.SignInNotAvailable : ErrorMessages.UnAuthorized;
                    return result;
                }

                if (await source.GetByIdAsync(userContext.UserId) is null)
                {
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = ErrorMessages.UnAuthorized;
                    return result;
                }

                if (!await source.IsCurrentPasswordAsync(userContext.UserId, passwordCipher.Encrypt(input.CurrentPassword)))
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.CurrentPasswordRefused, userContext.UserId);
                    result.StatusCode = ErrorCodes.UnprocessableEntity;
                    result.StatusMessage = AuthMessages.CurrentPasswordIncorrect;
                    return result;
                }

                await source.UpdatePasswordAsync(userContext.UserId, passwordCipher.Encrypt(input.NewPassword));
                AppLogger.LogInformation(logger, null, AuthLogMessages.PasswordChanged, userContext.UserId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.PasswordChanged;
            }
            catch (DbException ex) when (string.Equals(userContext.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal))
            {
                AppLogger.LogWarning(logger, ex, AuthLogMessages.HeadOfficeNotAvailable, userContext.HeadOfficeCode);
                result.StatusCode = AuthErrorCodes.ServiceUnavailable;
                result.StatusMessage = AuthMessages.SignInNotAvailable;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.ChangePasswordFailed, userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Issues a new session for another role of the signed-in user.
        /// </summary>
        /// <remarks>
        /// Purpose: The portal's role switch (a legacy user holds one role, so only that role is accepted).
        /// Request Flow: AuthenticationController.SwitchRole() -> AuthenticationService.SwitchRoleAsync() -> ISignInUserSource.
        /// Validation Details: SwitchRoleDTOValidator (a positive role identifier).
        /// Business Logic: The user and the role are re-read from the database of the token's portal (admin_portal, or the signed-in head office's
        /// own database, ADR-021), never trusted from the token. The new token keeps the portal and the head-office code; a head-office session
        /// keeps its organization and AllRights for the legacy roles 1 and 2 (ADR-022).
        /// Repository Interaction: IHeadOfficeSignInSourceFactory.ForHeadOfficeAsync(); ISignInUserSource.GetByIdAsync(), GetMenuAsync(), GetRightsAsync().
        /// Response Details: 200 with SessionResult; 401 without a signed-in user, a served portal, or when the user is gone; 403 RoleNotAssigned;
        /// 503 SignInNotAvailable when the head office's database is not available; 500 on an exception (logged).
        /// </remarks>
        /// <param name="input">The role to switch to.</param>
        /// <returns>The ResultArgs of the switch.</returns>
        public async Task<ResultArgs> SwitchRoleAsync(SwitchRoleDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var result = new ResultArgs();
            if (userContext.UserId <= 0)
            {
                result.StatusCode = ErrorCodes.UnAuthorized;
                result.StatusMessage = ErrorMessages.UnAuthorized;
                return result;
            }

            try
            {
                var source = string.Equals(userContext.Portal, SsoPortals.Admin, StringComparison.Ordinal) ? userSource : null;
                var headOffice = string.Equals(userContext.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal) ? await headOfficeSources.ForHeadOfficeAsync(userContext.HeadOfficeCode) : null;
                source ??= headOffice?.State == HeadOfficeSourceState.Ready ? headOffice.Source : null;
                if (source is null)
                {
                    if (headOffice?.State == HeadOfficeSourceState.NotAvailable)
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.HeadOfficeNotAvailable, userContext.HeadOfficeCode);
                    }
                    else
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.SessionPortalRefused, userContext.UserId, userContext.Portal);
                    }

                    result.StatusCode = headOffice?.State == HeadOfficeSourceState.NotAvailable ? AuthErrorCodes.ServiceUnavailable : ErrorCodes.UnAuthorized;
                    result.StatusMessage = headOffice?.State == HeadOfficeSourceState.NotAvailable ? AuthMessages.SignInNotAvailable : ErrorMessages.UnAuthorized;
                    return result;
                }

                var user = await source.GetByIdAsync(userContext.UserId);
                if (user is null)
                {
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = ErrorMessages.UnAuthorized;
                    return result;
                }

                var role = user.Roles.FirstOrDefault(candidate => candidate.RoleId == input.RoleId);
                if (role is null)
                {
                    AppLogger.LogWarning(logger, null, AuthLogMessages.RoleSwitchRefused, user.UserId, input.RoleId);
                    result.StatusCode = ErrorCodes.Forbidden;
                    result.StatusMessage = AuthMessages.RoleNotAssigned;
                    return result;
                }

                bool allRights = role.RoleId == AuthenticationLimits.AdminRoleId || (headOffice is not null && role.RoleId == AuthenticationLimits.BranchAdminRoleId);
                var token = tokenGenerator.CreateAccessToken(new UserDetails { UserId = user.UserId, UserName = user.UserName, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, RoleId = role.RoleId, RoleName = role.RoleName, HeadOfficeCode = user.HeadOfficeCode, BranchCode = user.BranchCode, Portal = userContext.Portal, IsActive = true });
                var menu = await source.GetMenuAsync(role.RoleId, allRights);
                var rights = await source.GetRightsAsync(role.RoleId, allRights);
                AppLogger.LogInformation(logger, null, AuthLogMessages.SessionIssued, user.UserId, role.RoleId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = AuthMessages.RoleSwitched;
                result.ResultData = new SessionResult
                {
                    Portal = userContext.Portal,
                    Token = token.Token,
                    ExpiresAt = token.ExpiresAt,
                    User = new SessionUserResult { UserId = user.UserId, OrganizationId = user.OrganizationId, OrganizationName = headOffice?.HeadOfficeName ?? user.OrganizationName, OrganizationCode = headOffice?.HeadOfficeCode, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, RoleId = role.RoleId, RoleName = role.RoleName },
                    Roles = [.. user.Roles],
                    Menu = menu,
                    AllRights = allRights,
                    Rights = rights
                };
            }
            catch (DbException ex) when (string.Equals(userContext.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal))
            {
                AppLogger.LogWarning(logger, ex, AuthLogMessages.HeadOfficeNotAvailable, userContext.HeadOfficeCode);
                result.StatusCode = AuthErrorCodes.ServiceUnavailable;
                result.StatusMessage = AuthMessages.SignInNotAvailable;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.SwitchRoleFailed, userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        /// <summary>
        /// Reads the signed-in user's current menu and rights again from the database.
        /// </summary>
        /// <remarks>
        /// Purpose: The portal refreshes its menu and rights (on load, on return to the tab, every few minutes), so a change on the User Rights page
        /// applies without a new sign-in.
        /// Request Flow: AuthenticationController.GetMyAccess() -> AuthenticationService.GetMyAccessAsync() -> ISignInUserSource.
        /// Business Logic: The user is re-read from the database of the token's portal (admin_portal, or the signed-in head office's own database,
        /// ADR-021; an unknown or inactive user is refused) and the session's role must still be one of the user's roles. Admin portal: the menu
        /// and rights of that role (ADR-016), all rights for the Admin role. Head-office portal: the head-office menu after the head office's rules
        /// and the legacy rights, all rights for the legacy roles 1 and 2 (ADR-022).
        /// Repository Interaction: IHeadOfficeSignInSourceFactory.ForHeadOfficeAsync(); ISignInUserSource.GetByIdAsync(), GetMenuAsync(), GetRightsAsync().
        /// Response Details: 200 with SessionAccessResult; 401 without a signed-in user, a served portal, for a user who is gone or inactive, or a
        /// role no longer held; 503 SignInNotAvailable when the head office's database is not available; 500 on an exception (logged).
        /// </remarks>
        /// <returns>The ResultArgs with the access.</returns>
        public async Task<ResultArgs> GetMyAccessAsync()
        {
            var result = new ResultArgs();
            if (userContext.UserId <= 0)
            {
                result.StatusCode = ErrorCodes.UnAuthorized;
                result.StatusMessage = ErrorMessages.UnAuthorized;
                return result;
            }

            try
            {
                var source = string.Equals(userContext.Portal, SsoPortals.Admin, StringComparison.Ordinal) ? userSource : null;
                var headOffice = string.Equals(userContext.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal) ? await headOfficeSources.ForHeadOfficeAsync(userContext.HeadOfficeCode) : null;
                source ??= headOffice?.State == HeadOfficeSourceState.Ready ? headOffice.Source : null;
                if (source is null)
                {
                    if (headOffice?.State == HeadOfficeSourceState.NotAvailable)
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.HeadOfficeNotAvailable, userContext.HeadOfficeCode);
                    }
                    else
                    {
                        AppLogger.LogWarning(logger, null, AuthLogMessages.SessionPortalRefused, userContext.UserId, userContext.Portal);
                    }

                    result.StatusCode = headOffice?.State == HeadOfficeSourceState.NotAvailable ? AuthErrorCodes.ServiceUnavailable : ErrorCodes.UnAuthorized;
                    result.StatusMessage = headOffice?.State == HeadOfficeSourceState.NotAvailable ? AuthMessages.SignInNotAvailable : ErrorMessages.UnAuthorized;
                    return result;
                }

                var user = await source.GetByIdAsync(userContext.UserId);
                var role = user?.Roles.FirstOrDefault(candidate => candidate.RoleId == userContext.RoleId);
                if (user is null || role is null)
                {
                    result.StatusCode = ErrorCodes.UnAuthorized;
                    result.StatusMessage = ErrorMessages.UnAuthorized;
                    return result;
                }

                bool allRights = role.RoleId == AuthenticationLimits.AdminRoleId || (headOffice is not null && role.RoleId == AuthenticationLimits.BranchAdminRoleId);
                result.StatusCode = ErrorCodes.Success;
                result.StatusMessage = ErrorMessages.DataRetrievedSuccessfully;
                result.ResultData = new SessionAccessResult
                {
                    Menu = await source.GetMenuAsync(role.RoleId, allRights),
                    AllRights = allRights,
                    Rights = await source.GetRightsAsync(role.RoleId, allRights)
                };
            }
            catch (DbException ex) when (string.Equals(userContext.Portal, SsoPortals.HeadOffice, StringComparison.Ordinal))
            {
                AppLogger.LogWarning(logger, ex, AuthLogMessages.HeadOfficeNotAvailable, userContext.HeadOfficeCode);
                result.StatusCode = AuthErrorCodes.ServiceUnavailable;
                result.StatusMessage = AuthMessages.SignInNotAvailable;
            }
            catch (Exception ex)
            {
                AppLogger.LogError(logger, ex, AuthLogMessages.GetMyAccessFailed, userContext.UserId);
                result.StatusCode = ErrorCodes.InternalServerError;
                result.StatusMessage = ErrorMessages.InternalServerError;
            }

            return result;
        }

        #endregion POST Methods
    }
}
