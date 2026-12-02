namespace AcMECloud.Auth.Application.Contracts.Authentication
{
    /// <summary>
    /// The sign-in of AcMECloud (phase Admin 01): the legacy portal sign-in, the SSO hand-over to the portal, the forced and voluntary
    /// password change, the legacy four-step forgot password and the role switch.
    /// </summary>
    public interface IAuthenticationService
    {
        #region POST Methods

        /// <summary>
        /// Signs a user in with the legacy fields and answers with the portal and a one-time code.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy portal sign-in (Account/portal/Default.aspx).
        /// Business Logic: The head-office code is lower-cased; "portal" signs in against the portal users; a real head-office code answers that
        /// the head-office sign-in is not available yet; an unknown code, unknown or inactive user or wrong password answers the legacy message 3.
        /// Response Details: 200 with SsoSignInResult; 401 InvalidCredentials; 503 SignInNotAvailable; 500 on an exception.
        /// </remarks>
        /// <param name="input">Head-office code, user name and password.</param>
        /// <returns>The ResultArgs of the sign-in.</returns>
        Task<ResultArgs> SignInAsync(SignInDTO input);

        /// <summary>
        /// Exchanges a one-time code for the portal's session.
        /// </summary>
        /// <remarks>
        /// Purpose: The SSO hand-over (ADR-002).
        /// Response Details: 200 with SessionResult (token, user, roles, menu, MustChangePassword, AllRights, Rights); 401 SsoCodeInvalid; 500 on an exception.
        /// </remarks>
        /// <param name="input">The code and the portal that presents it.</param>
        /// <returns>The ResultArgs of the exchange.</returns>
        Task<ResultArgs> ExchangeSsoCodeAsync(ExchangeSsoCodeDTO input);

        /// <summary>
        /// Forgot password, step 1: checks the user name.
        /// </summary>
        /// <remarks>
        /// Purpose: The user name box of the legacy ForgotPassword.aspx.
        /// Response Details: 200 ChooseResetChannel; 422 UserNameIncorrect; 500 on an exception.
        /// </remarks>
        /// <param name="input">The user name.</param>
        /// <returns>The ResultArgs of the check.</returns>
        Task<ResultArgs> ForgotPasswordAsync(AccountUserNameDTO input);

        /// <summary>
        /// Forgot password, step 2: sends a new 4-digit confirmation code by SMS or e-mail.
        /// </summary>
        /// <remarks>
        /// Purpose: The SMS / Email choice and the resend button of the legacy ForgotPassword.aspx.
        /// Response Details: 200 ResetCodeSent; 422 UserNameIncorrect; 503 SmsNotAvailable or ResetCodeNotSent; 500 on an exception.
        /// </remarks>
        /// <param name="input">The user name and the channel.</param>
        /// <returns>The ResultArgs of the send.</returns>
        Task<ResultArgs> SendResetCodeAsync(SendResetCodeDTO input);

        /// <summary>
        /// Forgot password, step 3: checks the confirmation code.
        /// </summary>
        /// <remarks>
        /// Purpose: The confirmation code box of the legacy ForgotPassword.aspx.
        /// Response Details: 200 ResetCodeVerified; 422 ResetCodeIncorrect; 500 on an exception.
        /// </remarks>
        /// <param name="input">The user name and the code.</param>
        /// <returns>The ResultArgs of the check.</returns>
        Task<ResultArgs> VerifyResetCodeAsync(VerifyResetCodeDTO input);

        /// <summary>
        /// Forgot password, step 4: sets the new password after a verified code.
        /// </summary>
        /// <remarks>
        /// Purpose: The Set Password button of the legacy ForgotPassword.aspx.
        /// Response Details: 200 PasswordChanged; 422 ResetCodeIncorrect; 500 on an exception.
        /// </remarks>
        /// <param name="input">The user name, the verified code and the new password.</param>
        /// <returns>The ResultArgs of the reset.</returns>
        Task<ResultArgs> ResetPasswordAsync(ResetPasswordDTO input);

        /// <summary>
        /// Changes the signed-in user's password.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy ChangePassword.aspx, also the forced change after sign-in.
        /// Response Details: 200 PasswordChanged; 401 when there is no signed-in user; 422 CurrentPasswordIncorrect; 500 on an exception.
        /// </remarks>
        /// <param name="input">The current password and the new password.</param>
        /// <returns>The ResultArgs of the change.</returns>
        Task<ResultArgs> ChangePasswordAsync(ChangePasswordDTO input);

        /// <summary>
        /// Issues a new session for another role of the signed-in user.
        /// </summary>
        /// <remarks>
        /// Purpose: The portal's role switch (a legacy user holds one role).
        /// Response Details: 200 with SessionResult; 401 without a signed-in user; 403 RoleNotAssigned; 500 on an exception.
        /// </remarks>
        /// <param name="input">The role to switch to.</param>
        /// <returns>The ResultArgs of the switch.</returns>
        Task<ResultArgs> SwitchRoleAsync(SwitchRoleDTO input);

        /// <summary>
        /// Reads the signed-in user's current menu and rights again from the database.
        /// </summary>
        /// <remarks>
        /// Purpose: The portal refreshes its menu and rights while the user works, so a change on the User Rights page applies without a new sign-in.
        /// Response Details: 200 with SessionAccessResult; 401 without a signed-in user, when the user is gone or inactive, or when the session's role
        /// is no longer the user's; 500 on an exception.
        /// </remarks>
        /// <returns>The ResultArgs with the access.</returns>
        Task<ResultArgs> GetMyAccessAsync();

        #endregion POST Methods
    }
}
