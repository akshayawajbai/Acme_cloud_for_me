namespace AcMECloud.Unified
{
    /// <summary>
    /// Action names of the API endpoints, grouped by service. Use them in the ActionName attribute of a controller action
    /// (<c>[ActionName(ApiActionName.Masters.GetCountries)]</c>) so the route segment and the Swagger operation name stay in one place.
    /// Add a constant as <c>public const string GetCountries = nameof(GetCountries);</c> when an endpoint is built.
    /// </summary>
    public static class ApiActionName
    {
        /// <summary>
        /// Action names of the Auth service.
        /// </summary>
        public static class Auth
        {
            /// <summary>Signs a user in and answers with the user's portal and a one-time code (AuthenticationController).</summary>
            public const string SignIn = nameof(SignIn);

            /// <summary>Exchanges the one-time code of the SSO hand-off for the portal's session (AuthenticationController).</summary>
            public const string ExchangeSsoCode = nameof(ExchangeSsoCode);

            /// <summary>Forgot password, step 1: checks the user name (AuthenticationController).</summary>
            public const string ForgotPassword = nameof(ForgotPassword);

            /// <summary>Forgot password, step 2: sends a 4-digit confirmation code by SMS or e-mail (AuthenticationController).</summary>
            public const string SendResetCode = nameof(SendResetCode);

            /// <summary>Forgot password, step 3: checks the confirmation code (AuthenticationController).</summary>
            public const string VerifyResetCode = nameof(VerifyResetCode);

            /// <summary>Forgot password, step 4: sets the new password after a verified code (AuthenticationController).</summary>
            public const string ResetPassword = nameof(ResetPassword);

            /// <summary>Changes the signed-in user's password, also the forced change after sign-in (AuthenticationController).</summary>
            public const string ChangePassword = nameof(ChangePassword);

            /// <summary>Issues a new session for another role of the signed-in user (AuthenticationController).</summary>
            public const string SwitchRole = nameof(SwitchRole);

            /// <summary>Authentication/GetMyAccess: the signed-in user's current menu and rights, read again from the database.</summary>
            public const string GetMyAccess = nameof(GetMyAccess);

            /// <summary>Lists the portal users created by the signed-in user (UserController).</summary>
            public const string GetUsers = nameof(GetUsers);

            /// <summary>Reads one portal user, without the password (UserController).</summary>
            public const string GetUserById = nameof(GetUserById);

            /// <summary>Tells whether a user name is already used (UserController).</summary>
            public const string CheckUserName = nameof(CheckUserName);

            /// <summary>Lists the roles the user form offers (UserController).</summary>
            public const string GetRoleOptions = nameof(GetRoleOptions);

            /// <summary>Adds a portal user with a password (UserController).</summary>
            public const string SaveUser = nameof(SaveUser);

            /// <summary>Updates a portal user, without the password (UserController).</summary>
            public const string UpdateUser = nameof(UpdateUser);

            /// <summary>Activates or deactivates a portal user (UserController).</summary>
            public const string UpdateUserStatus = nameof(UpdateUserStatus);

            /// <summary>Sets a random password for a portal user and mails it (UserController).</summary>
            public const string ResetUserPassword = nameof(ResetUserPassword);

            /// <summary>Deletes an inactive portal user (UserController).</summary>
            public const string DeleteUser = nameof(DeleteUser);

            /// <summary>Lists the portal roles (RoleController).</summary>
            public const string GetRoles = nameof(GetRoles);

            /// <summary>Reads one role (RoleController).</summary>
            public const string GetRoleById = nameof(GetRoleById);

            /// <summary>Adds a role (RoleController).</summary>
            public const string SaveRole = nameof(SaveRole);

            /// <summary>Renames a role (RoleController).</summary>
            public const string UpdateRole = nameof(UpdateRole);

            /// <summary>Deletes a role (RoleController).</summary>
            public const string DeleteRole = nameof(DeleteRole);

            /// <summary>Lists the roles of the User Rights tree (UserRightsController).</summary>
            public const string GetRightsRoles = nameof(GetRightsRoles);

            /// <summary>Reads the admin portal's menu and its rights, the User Rights tree (UserRightsController).</summary>
            public const string GetMenuRights = nameof(GetMenuRights);

            /// <summary>Lists the menu rights a role holds (UserRightsController).</summary>
            public const string GetRightsByRole = nameof(GetRightsByRole);

            /// <summary>Replaces the menu rights a role holds (UserRightsController).</summary>
            public const string SaveRightsByRole = nameof(SaveRightsByRole);

            /// <summary>Reads the signed-in user's profile (ProfileController).</summary>
            public const string GetMyProfile = nameof(GetMyProfile);

            /// <summary>Updates the signed-in user's profile (ProfileController).</summary>
            public const string UpdateMyProfile = nameof(UpdateMyProfile);
        }

        /// <summary>
        /// Action names of the Masters service.
        /// </summary>
        public static class Masters
        {
        }

        /// <summary>
        /// Action names of the Finance service.
        /// </summary>
        public static class Finance
        {
        }

        /// <summary>
        /// Action names of the Investments service.
        /// </summary>
        public static class Investments
        {
        }

        /// <summary>
        /// Action names of the Budget service.
        /// </summary>
        public static class Budget
        {
        }

        /// <summary>
        /// Action names of the Assets service.
        /// </summary>
        public static class Assets
        {
        }

        /// <summary>
        /// Action names of the Payroll service.
        /// </summary>
        public static class Payroll
        {
        }

        /// <summary>
        /// Action names of the Reports service.
        /// </summary>
        public static class Reports
        {
        }

        /// <summary>
        /// Action names of the Utilities service.
        /// </summary>
        public static class Utilities
        {
        }

        /// <summary>
        /// Action names of the Office service.
        /// </summary>
        public static class Office
        {
        }

        /// <summary>
        /// Action names of the Migration service.
        /// </summary>
        public static class Migration
        {
        }

        /// <summary>
        /// Action names of the Tools service.
        /// </summary>
        public static class Tools
        {
        }

        /// <summary>
        /// Action names of the Tickets service.
        /// </summary>
        public static class Tickets
        {
        }

        /// <summary>
        /// Action names of the Administration service (phase Admin 07, Reply Ticket).
        /// </summary>
        public static class Administration
        {
            /// <summary>Lists one page of tickets with their replies (TicketController).</summary>
            public const string GetTickets = nameof(GetTickets);

            /// <summary>Lists the head offices that have posted a ticket (TicketController).</summary>
            public const string GetTicketHeadOffices = nameof(GetTicketHeadOffices);

            /// <summary>Reads one ticket with its replies (TicketController).</summary>
            public const string GetTicketById = nameof(GetTicketById);

            /// <summary>Saves a reply to a ticket (TicketController).</summary>
            public const string SaveReply = nameof(SaveReply);

            /// <summary>Changes the status of a ticket (TicketController).</summary>
            public const string UpdateTicketStatus = nameof(UpdateTicketStatus);

            /// <summary>Edits a ticket or reply the signed-in user posted (TicketController).</summary>
            public const string UpdateTicket = nameof(UpdateTicket);

            /// <summary>Deletes a ticket or reply the signed-in user posted (TicketController).</summary>
            public const string DeleteTicket = nameof(DeleteTicket);
        }

        /// <summary>
        /// Action names of the Common service.
        /// </summary>
        public static class Common
        {
        }

        /// <summary>
        /// Action names of the Mapping service.
        /// </summary>
        public static class Mapping
        {
        }
    }
}
