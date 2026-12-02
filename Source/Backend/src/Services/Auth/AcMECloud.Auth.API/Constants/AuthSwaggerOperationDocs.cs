namespace AcMECloud.Auth.API.Constants
{
    /// <summary>
    /// Swagger text of the Auth microservice. The controller description is used in
    /// <c>[SwaggerTag(AuthSwaggerOperationDocs.UserControllerDescription)]</c> on the controller; the operation summary and description are used in
    /// <c>[SwaggerOperation(Summary = AuthSwaggerOperationDocs.GetXxxSummary, Description = AuthSwaggerOperationDocs.GetXxxDescription)]</c> on every action.
    /// Operation constants come in pairs per endpoint, named after the action: <c>{Action}Summary</c> (a few words) and <c>{Action}Description</c>
    /// (one sentence). When the service grows beyond one feature, group them in nested classes per feature.
    /// </summary>
    public static class AuthSwaggerOperationDocs
    {
        /// <summary>Text shown under the Authentication controller name on the Swagger and Scalar pages.</summary>
        public const string AuthenticationControllerDescription = "Sign-in of AcMECloud on the existing portal users: the SSO Login app signs a user in with the head-office code, user name and password and hands over to the user's portal with a one-time code, which the portal exchanges for its session; with Change Password and the four-step Forgot Password of the existing portal.";

        /// <summary>Summary of Authentication/SignIn.</summary>
        public const string SignInSummary = "Sign in";

        /// <summary>Description of Authentication/SignIn.</summary>
        public const string SignInDescription = "Checks the head-office code (portal for the admin portal), user name and password as the existing portal does and answers with the portal and a one-time code valid for two minutes.";

        /// <summary>Summary of Authentication/ExchangeSsoCode.</summary>
        public const string ExchangeSsoCodeSummary = "Exchange the one-time sign-in code";

        /// <summary>Description of Authentication/ExchangeSsoCode.</summary>
        public const string ExchangeSsoCodeDescription = "Exchanges a one-time code, once and only for the portal it was issued for, for the portal's session: token, user, role, rights and whether the password must be changed first.";

        /// <summary>Summary of Authentication/ForgotPassword.</summary>
        public const string ForgotPasswordSummary = "Forgot password: check the user name";

        /// <summary>Description of Authentication/ForgotPassword.</summary>
        public const string ForgotPasswordDescription = "Step 1 of Forgot Password: checks that an active user has this user name.";

        /// <summary>Summary of Authentication/SendResetCode.</summary>
        public const string SendResetCodeSummary = "Forgot password: send the confirmation code";

        /// <summary>Description of Authentication/SendResetCode.</summary>
        public const string SendResetCodeDescription = "Step 2 of Forgot Password: sends a new 4-digit confirmation code to the user's e-mail address or mobile number.";

        /// <summary>Summary of Authentication/VerifyResetCode.</summary>
        public const string VerifyResetCodeSummary = "Forgot password: verify the confirmation code";

        /// <summary>Description of Authentication/VerifyResetCode.</summary>
        public const string VerifyResetCodeDescription = "Step 3 of Forgot Password: checks the confirmation code that was sent.";

        /// <summary>Summary of Authentication/ResetPassword.</summary>
        public const string ResetPasswordSummary = "Forgot password: set the new password";

        /// <summary>Description of Authentication/ResetPassword.</summary>
        public const string ResetPasswordDescription = "Step 4 of Forgot Password: sets the new password once the confirmation code was verified.";

        /// <summary>Summary of Authentication/ChangePassword.</summary>
        public const string ChangePasswordSummary = "Change password";

        /// <summary>Description of Authentication/ChangePassword.</summary>
        public const string ChangePasswordDescription = "Changes the signed-in user's password after checking the current one; also the forced change after the first sign-in.";

        /// <summary>Summary of Authentication/SwitchRole.</summary>
        public const string SwitchRoleSummary = "Switch role";

        /// <summary>Description of Authentication/SwitchRole.</summary>
        public const string SwitchRoleDescription = "Issues a new session for another role that the signed-in user holds; a role the user does not hold is refused.";

        /// <summary>Summary of Authentication/GetMyAccess.</summary>
        public const string GetMyAccessSummary = "My current menu and rights";

        /// <summary>Description of Authentication/GetMyAccess.</summary>
        public const string GetMyAccessDescription = "Reads the signed-in user's current menu and rights again from the database, so a change of the role's rights applies without a new sign-in.";

        /// <summary>Text shown under the User controller name on the Swagger and Scalar pages.</summary>
        public const string UserControllerDescription = "Portal users of the admin portal: list, read, user name check, role options, add, edit, activate or deactivate, reset password and delete; each action needs its own right of the User page (View, Add, Edit, Status, ResetPassword, Delete).";

        /// <summary>Summary of User/GetUsers.</summary>
        public const string GetUsersSummary = "List portal users";

        /// <summary>Description of User/GetUsers.</summary>
        public const string GetUsersDescription = "Lists the portal users created by the signed-in user, ordered by user name.";

        /// <summary>Summary of User/GetUserById.</summary>
        public const string GetUserByIdSummary = "Get a portal user";

        /// <summary>Description of User/GetUserById.</summary>
        public const string GetUserByIdDescription = "Reads one portal user for the user form; the password is never returned.";

        /// <summary>Summary of User/CheckUserName.</summary>
        public const string CheckUserNameSummary = "Check a user name";

        /// <summary>Description of User/CheckUserName.</summary>
        public const string CheckUserNameDescription = "Tells whether a user name is free (200) or already used (409).";

        /// <summary>Summary of User/GetRoleOptions.</summary>
        public const string GetRoleOptionsSummary = "Role options";

        /// <summary>Description of User/GetRoleOptions.</summary>
        public const string GetRoleOptionsDescription = "Lists the roles the user form offers: the portal roles except the signed-in user's own.";

        /// <summary>Summary of User/SaveUser.</summary>
        public const string SaveUserSummary = "Add a portal user";

        /// <summary>Description of User/SaveUser.</summary>
        public const string SaveUserDescription = "Adds an active portal user with a password, who must change it at the first sign-in.";

        /// <summary>Summary of User/UpdateUser.</summary>
        public const string UpdateUserSummary = "Edit a portal user";

        /// <summary>Description of User/UpdateUser.</summary>
        public const string UpdateUserDescription = "Updates a portal user without the user name and the password; the Admin user keeps its role.";

        /// <summary>Summary of User/UpdateUserStatus.</summary>
        public const string UpdateUserStatusSummary = "Activate or deactivate a portal user";

        /// <summary>Description of User/UpdateUserStatus.</summary>
        public const string UpdateUserStatusDescription = "Sets a portal user active or inactive.";

        /// <summary>Summary of User/ResetUserPassword.</summary>
        public const string ResetUserPasswordSummary = "Reset a portal user's password";

        /// <summary>Description of User/ResetUserPassword.</summary>
        public const string ResetUserPasswordDescription = "Sets a random password that must be changed at the next sign-in and mails it to the user, as the existing portal does.";

        /// <summary>Summary of User/DeleteUser.</summary>
        public const string DeleteUserSummary = "Delete a portal user";

        /// <summary>Description of User/DeleteUser.</summary>
        public const string DeleteUserDescription = "Deletes an inactive portal user; the Admin user and active users are refused.";

        /// <summary>Text shown under the Role controller name on the Swagger and Scalar pages.</summary>
        public const string RoleControllerDescription = "Roles of the admin portal: list, read, add, rename and delete; the Admin and Branch Admin roles are locked; each action needs its own right of the User Role page (View, Add, Edit, Delete).";

        /// <summary>Summary of Role/GetRoles.</summary>
        public const string GetRolesSummary = "List roles";

        /// <summary>Description of Role/GetRoles.</summary>
        public const string GetRolesDescription = "Lists the portal roles ordered by name, with whether each is locked.";

        /// <summary>Summary of Role/GetRoleById.</summary>
        public const string GetRoleByIdSummary = "Get a role";

        /// <summary>Description of Role/GetRoleById.</summary>
        public const string GetRoleByIdDescription = "Reads one role for the role form.";

        /// <summary>Summary of Role/SaveRole.</summary>
        public const string SaveRoleSummary = "Add a role";

        /// <summary>Description of Role/SaveRole.</summary>
        public const string SaveRoleDescription = "Adds a portal role; a name already used is refused.";

        /// <summary>Summary of Role/UpdateRole.</summary>
        public const string UpdateRoleSummary = "Rename a role";

        /// <summary>Description of Role/UpdateRole.</summary>
        public const string UpdateRoleDescription = "Renames a role that is not locked; a name already used is refused.";

        /// <summary>Summary of Role/DeleteRole.</summary>
        public const string DeleteRoleSummary = "Delete a role";

        /// <summary>Description of Role/DeleteRole.</summary>
        public const string DeleteRoleDescription = "Deletes a role that is not locked and not used by users or rights.";

        /// <summary>Text shown under the UserRights controller name on the Swagger and Scalar pages.</summary>
        public const string UserRightsControllerDescription = "Rights per role on the admin portal's dynamic menu: the roles, the menu with the access rights of each page, the rights a role holds, and the save; reading needs the User Rights View right, saving its Save right.";

        /// <summary>Summary of UserRights/GetRightsRoles.</summary>
        public const string GetRightsRolesSummary = "Roles of the rights tree";

        /// <summary>Description of UserRights/GetRightsRoles.</summary>
        public const string GetRightsRolesDescription = "Lists the roles whose rights can be set (the Admin role holds every right and is not listed).";

        /// <summary>Summary of UserRights/GetMenuRights.</summary>
        public const string GetMenuRightsSummary = "Menu and rights tree";

        /// <summary>Description of UserRights/GetMenuRights.</summary>
        public const string GetMenuRightsDescription = "Lists the active menu entries of the admin portal (modules and their pages, with the route that tells a page from a module) and the activities of each page, in their order.";

        /// <summary>Summary of UserRights/GetRightsByRole.</summary>
        public const string GetRightsByRoleSummary = "Rights of a role";

        /// <summary>Description of UserRights/GetRightsByRole.</summary>
        public const string GetRightsByRoleDescription = "Reads the access level the role has on each module and page (0 Deny, 1 Read Only, 2 Read/Write; a menu left out is Deny) and the activities it is allowed.";

        /// <summary>Summary of UserRights/SaveRightsByRole.</summary>
        public const string SaveRightsByRoleSummary = "Save the rights of a role";

        /// <summary>Description of UserRights/SaveRightsByRole.</summary>
        public const string SaveRightsByRoleDescription = "Replaces the access levels and the allowed activities of the role in one transaction (a module is Read/Write or Deny; an activity needs its page at Read/Write); users of the role get the new menu at their next sign-in.";

        /// <summary>Text shown under the Profile controller name on the Swagger and Scalar pages.</summary>
        public const string ProfileControllerDescription = "The signed-in user's own profile (My Account): read and update the personal details.";

        /// <summary>Summary of Profile/GetMyProfile.</summary>
        public const string GetMyProfileSummary = "Get my profile";

        /// <summary>Description of Profile/GetMyProfile.</summary>
        public const string GetMyProfileDescription = "Reads the signed-in user's personal details, role and status.";

        /// <summary>Summary of Profile/UpdateMyProfile.</summary>
        public const string UpdateMyProfileSummary = "Update my profile";

        /// <summary>Description of Profile/UpdateMyProfile.</summary>
        public const string UpdateMyProfileDescription = "Updates the signed-in user's personal details.";
    }
}
