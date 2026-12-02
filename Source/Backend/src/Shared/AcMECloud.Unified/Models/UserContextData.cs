namespace AcMECloud.Unified.Models
{
    /// <summary>
    /// The signed-in user of the current request, rebuilt once per request from the claims of the validated JWT (the claim names are
    /// <c>Constant.SessionField</c>). It is registered per request by <c>AddCommonServicesSetup</c> in AcMECloud.Core and read by the
    /// repositories (audit columns, scope) and services (role checks); no feature writes to it, and no value comes from the request body.
    /// </summary>
    public class UserContextData
    {
        /// <summary>
        /// Gets or sets the user rows; the first row is the signed-in user.
        /// </summary>
        public IEnumerable<UserDetails> UserDetails { get; set; } = [];

        /// <summary>
        /// Gets or sets the identifier of the user; 0 when the request carries no valid token.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the role the user signed in with; 0 when the request carries no valid token.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the portal the token was issued for (Constant.PortalName: Admin, HeadOffice or BranchOffice, ADR-021); empty when the request
        /// carries no valid token or the token has no Portal claim (a token issued before ADR-021, which every portal check refuses).
        /// </summary>
        public string Portal { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the head office the session belongs to (the HeadOfficeCode claim): empty for the admin portal, the signed-in head office's
        /// code for a head-office session. A head-office database is chosen only from this value, never from the request (ADR-020, ADR-021).
        /// </summary>
        public string HeadOfficeCode { get; set; } = string.Empty;

        /// <summary>
        /// Builds the user context of a request from the claims of its validated token.
        /// </summary>
        /// <remarks>
        /// Purpose: The one place where claims become the user context (backend-api-standards rule 0.9).
        /// Business Logic: An absent or unauthenticated principal gives an empty context (UserId 0), which services answer with UnAuthorized.
        /// The numbers are read with ConversionHelper.ToInt32, so a missing or malformed claim gives 0. The head office and branch codes are
        /// read as text (empty when absent), and so is the portal (ADR-021: empty for a token issued before the claim existed). The first
        /// UserDetails row is the signed-in user, marked active because a token is only issued to an active account.
        /// </remarks>
        /// <param name="principal">The user of the HTTP request, or null outside a request.</param>
        /// <returns>The user context; an empty one when the principal is not authenticated.</returns>
        public static UserContextData FromClaims(ClaimsPrincipal? principal)
        {
            if (principal?.Identity?.IsAuthenticated != true)
            {
                return new UserContextData();
            }

            int userId = ConversionHelper.ToInt32(principal.FindFirst(Constant.SessionField.UserId)?.Value);
            int roleId = ConversionHelper.ToInt32(principal.FindFirst(Constant.SessionField.RoleId)?.Value);
            return new UserContextData
            {
                UserId = userId,
                RoleId = roleId,
                Portal = principal.FindFirst(Constant.SessionField.Portal)?.Value ?? string.Empty,
                HeadOfficeCode = principal.FindFirst(Constant.SessionField.HeadOfficeCode)?.Value ?? string.Empty,
                UserDetails =
                [
                    new UserDetails
                    {
                        UserId = userId,
                        UserName = principal.FindFirst(Constant.SessionField.UserName)?.Value ?? string.Empty,
                        Email = principal.FindFirst(Constant.SessionField.Email)?.Value ?? string.Empty,
                        FirstName = principal.FindFirst(Constant.SessionField.FirstName)?.Value ?? string.Empty,
                        LastName = principal.FindFirst(Constant.SessionField.LastName)?.Value ?? string.Empty,
                        RoleId = roleId,
                        HeadOfficeCode = principal.FindFirst(Constant.SessionField.HeadOfficeCode)?.Value ?? string.Empty,
                        BranchCode = principal.FindFirst(Constant.SessionField.BranchCode)?.Value ?? string.Empty,
                        Portal = principal.FindFirst(Constant.SessionField.Portal)?.Value ?? string.Empty,
                        IsActive = true
                    }
                ]
            };
        }
    }

    /// <summary>
    /// Identity, name and role of one user.
    /// </summary>
    public class UserDetails
    {
        /// <summary>
        /// Gets or sets the identifier of the user.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the login name.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the e-mail address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the user's role.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the name of the user's role.
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the head office code of the user (admin_portal user_info.HEAD_OFFICE_CODE), carried in the session.
        /// </summary>
        public string HeadOfficeCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the branch code of the user (admin_portal user_info.BRANCH_CODE), carried in the session.
        /// </summary>
        public string BranchCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the portal the session is for (Constant.PortalName), written into the Portal claim by Auth (ADR-021).
        /// </summary>
        public string Portal { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the account is active.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
