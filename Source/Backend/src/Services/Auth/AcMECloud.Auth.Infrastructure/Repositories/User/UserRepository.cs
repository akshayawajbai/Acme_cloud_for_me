namespace AcMECloud.Auth.Infrastructure.Repositories.User
{
    /// <summary>
    /// The portal users of admin_portal (user_info), through the existing system's user queries (QueryText.cs) and
    /// Dapper. Phase Admin 02 (Doc/Migration/Admin/02-Users-Roles-Rights). No password is ever returned: the queries that select PASSWORD are
    /// mapped to results without a property for it.
    /// </summary>
    /// <param name="dapperHandler">Dapper on ConnectionStrings:ConnString (admin_portal).</param>
    /// <param name="userContext">The signed-in user (the list scope and CREATEDBY).</param>
    public class UserRepository(IDapperHandler dapperHandler, UserContextData userContext): IUserRepository
    {
        #region GET Methods

        /// <summary>
        /// Lists the portal users the signed-in user created.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy UserView.aspx grid for a portal user.
        /// Repository Interaction: QueryText.UserFetchAll (legacy User.FetchAll) with CREATEDBY = the signed-in user (UserContextData.UserId) and
        /// BRANCH_CODE = "" (the empty branch code of a portal user, as the legacy passes it). The legacy query does not page and the phase
        /// document has not allowed paging in the repository, so the whole list is returned (reported to the owner; user_info holds 2 rows).
        /// Business Logic: The column "Contact No" has a space, so each row is read by its column names (UserListColumns); the legacy USER_ID
        /// column "id,status" is split with ConversionHelper.FirstListValue / RemainingListValues.
        /// Response Details: The users ordered by user name.
        /// </remarks>
        /// <returns>The users.</returns>
        public async Task<List<UserListResult>> GetUsersAsync()
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.User.CreatedBy, userContext.UserId, DbType.Int32);
            parameters.Add(Params.User.BranchCode, string.Empty, DbType.String, size: SsoColumnLengths.BranchCode);
            var rows = await dapperHandler.QueryAsync<object>(QueryText.UserFetchAll, parameters);
            return [.. rows.OfType<IDictionary<string, object>>().Select(row => new UserListResult { UserId = ConversionHelper.ToInt32(ConversionHelper.FirstListValue(ConversionHelper.ToText(row[UserListColumns.UserIdAndStatus]), UserListColumns.ListSeparator)), Name = ConversionHelper.ToText(row[UserListColumns.Name]), UserName = ConversionHelper.ToText(row[UserListColumns.UserName]), Role = ConversionHelper.ToText(row[UserListColumns.Role]), ContactNo = ConversionHelper.ToText(row[UserListColumns.ContactNo]), Email = ConversionHelper.ToText(row[UserListColumns.Email]), Status = ConversionHelper.ToText(row[UserListColumns.Status]), IsActive = ConversionHelper.ToInt32(ConversionHelper.RemainingListValues(ConversionHelper.ToText(row[UserListColumns.UserIdAndStatus]), UserListColumns.ListSeparator)) == (int)DefaultNumber.One })];
        }

        /// <summary>
        /// Reads one user.
        /// </summary>
        /// <remarks>
        /// Purpose: The user form (edit), the status, reset and delete rules, and the own profile.
        /// Repository Interaction: QueryText.UserFetch (legacy User.Fetch) with USER_ID. PASSWORD is selected by the legacy query but never mapped.
        /// Response Details: The user, or null.
        /// </remarks>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>The user, or null.</returns>
        public async Task<UserDetailResult?> GetUserByIdAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.QueryFirstOrDefaultAsync<UserDetailResult>(QueryText.UserFetch, parameters);
        }

        /// <summary>
        /// Tells whether a user name is already used.
        /// </summary>
        /// <remarks>
        /// Purpose: The legacy user name check of UserAdd.aspx (txtUserName_TextChanged), also run before a save.
        /// Repository Interaction: QueryText.UserFetchUserByHeadOffice (legacy User.FetchUserByHeadOffice) with USER_NAME (varchar 50); the
        /// comparison follows the column collation (utf8mb3_general_ci: case-insensitive), as the unique key UNI_USERNAME does.
        /// Response Details: True when a row is found.
        /// </remarks>
        /// <param name="userName">The user name.</param>
        /// <returns>True when a user has it.</returns>
        public async Task<bool> UserNameExistsAsync(string userName)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserName, userName, DbType.String, size: SsoColumnLengths.UserName);
            var row = await dapperHandler.QueryFirstOrDefaultAsync<ProfileResult>(QueryText.UserFetchUserByHeadOffice, parameters);
            return row is not null;
        }

        /// <summary>
        /// Lists the roles the user form offers to a caller.
        /// </summary>
        /// <remarks>
        /// Purpose: The Role box of the legacy UserAdd.aspx (BindRole for a portal user, who is not a head-office admin).
        /// Repository Interaction: QueryText.UserRoleFetchRole (legacy UserRole.FetchRole) with USERROLE_ID = the caller's role and ACCESSIBILITY 0
        /// (DefaultNumber.Zero, legacy Accessibility.Both for a portal user).
        /// Response Details: The roles.
        /// </remarks>
        /// <param name="callerRoleId">The signed-in user's role, read afresh.</param>
        /// <returns>The roles.</returns>
        public async Task<List<RoleResult>> GetRoleOptionsAsync(int callerRoleId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserRoleId, callerRoleId, DbType.Int32);
            parameters.Add(Params.Common.Accessibility, (int)DefaultNumber.Zero, DbType.Int32);
            var rows = await dapperHandler.QueryAsync<UserRoleRowResult>(QueryText.UserRoleFetchRole, parameters);
            return [.. rows.Select(row => new RoleResult { RoleId = row.UserRoleId, RoleName = row.UserRole ?? string.Empty })];
        }

        #endregion GET Methods

        #region POST Methods

        /// <summary>
        /// Adds a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy UserAdd.aspx for a new user, as a portal user saves it.
        /// Repository Interaction: QueryText.UserAdd (legacy User.Add) with the form fields, PASSWORD (encrypted), CREATEDBY = the signed-in user
        /// (UserContextData), STATUS 1 (DefaultNumber.One, active), USER_TYPE 0 (DefaultNumber.Zero, as the legacy writes it), HEAD_OFFICE_CODE and
        /// BRANCH_CODE "" (a portal user), PLACE and CITY NULL (the legacy boxes are commented out). PASSWORD_STATUS is not written, so the column
        /// default 0 makes the user change the password at the first sign-in, as in the legacy.
        /// Response Details: The number of rows added.
        /// </remarks>
        /// <param name="input">The user form.</param>
        /// <param name="encryptedPassword">The encrypted password.</param>
        /// <returns>The number of rows added.</returns>
        public async Task<int> AddUserAsync(UserAddDTO input, string encryptedPassword)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.FirstName, input.FirstName, DbType.String, size: SsoColumnLengths.FirstName);
            parameters.Add(Params.Common.LastName, input.LastName ?? string.Empty, DbType.String, size: SsoColumnLengths.LastName);
            parameters.Add(Params.User.CreatedBy, userContext.UserId, DbType.Int32);
            parameters.Add(Params.Common.UserName, input.UserName, DbType.String, size: SsoColumnLengths.UserName);
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.Address, input.Address ?? string.Empty, DbType.String, size: SsoColumnLengths.Address);
            parameters.Add(Params.Common.ContactNo, input.ContactNo, DbType.String, size: SsoColumnLengths.ContactNo);
            parameters.Add(Params.Common.EmailId, input.EmailId, DbType.String, size: SsoColumnLengths.EmailId);
            parameters.Add(Params.Common.RoleId, input.RoleId, DbType.Int32);
            parameters.Add(Params.Common.Notes, input.Notes ?? string.Empty, DbType.String, size: SsoColumnLengths.Notes);
            parameters.Add(Params.Common.Status, (int)DefaultNumber.One, DbType.Int32);
            parameters.Add(Params.Common.Place, null, DbType.String, size: SsoColumnLengths.Place);
            parameters.Add(Params.Common.City, null, DbType.String, size: SsoColumnLengths.City);
            parameters.Add(Params.User.UserType, (int)DefaultNumber.Zero, DbType.Int32);
            parameters.Add(Params.User.BranchCode, string.Empty, DbType.String, size: SsoColumnLengths.BranchCode);
            parameters.Add(Params.Common.HeadOfficeCode, string.Empty, DbType.String, size: SsoColumnLengths.UserHeadOfficeCode);
            parameters.Add(Params.Common.CountryCode, input.CountryCode ?? string.Empty, DbType.String, size: SsoColumnLengths.CountryCode);
            return await dapperHandler.ExecuteAsync(QueryText.UserAdd, parameters);
        }

        #endregion POST Methods

        #region PUT Methods

        /// <summary>
        /// Updates a portal user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy UserAdd.aspx for an existing user.
        /// Repository Interaction: QueryText.UserUpdate (legacy User.Update) with the form fields, USER_NAME unchanged (the legacy edit hides the
        /// box and posts the stored value back), CREATEDBY = the signed-in user (UserContextData; the legacy query writes it on every edit), and
        /// PLACE and CITY NULL, as the legacy writes them.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="input">The user form with the role to write.</param>
        /// <param name="userName">The stored user name.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> UpdateUserAsync(UserUpdateDTO input, string userName)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.FirstName, input.FirstName, DbType.String, size: SsoColumnLengths.FirstName);
            parameters.Add(Params.Common.LastName, input.LastName ?? string.Empty, DbType.String, size: SsoColumnLengths.LastName);
            parameters.Add(Params.User.CreatedBy, userContext.UserId, DbType.Int32);
            parameters.Add(Params.Common.UserName, userName, DbType.String, size: SsoColumnLengths.UserName);
            parameters.Add(Params.Common.Address, input.Address ?? string.Empty, DbType.String, size: SsoColumnLengths.Address);
            parameters.Add(Params.Common.ContactNo, input.ContactNo, DbType.String, size: SsoColumnLengths.ContactNo);
            parameters.Add(Params.Common.EmailId, input.EmailId, DbType.String, size: SsoColumnLengths.EmailId);
            parameters.Add(Params.Common.RoleId, input.RoleId, DbType.Int32);
            parameters.Add(Params.Common.Notes, input.Notes ?? string.Empty, DbType.String, size: SsoColumnLengths.Notes);
            parameters.Add(Params.Common.Place, null, DbType.String, size: SsoColumnLengths.Place);
            parameters.Add(Params.Common.City, null, DbType.String, size: SsoColumnLengths.City);
            parameters.Add(Params.Common.CountryCode, input.CountryCode ?? string.Empty, DbType.String, size: SsoColumnLengths.CountryCode);
            parameters.Add(Params.Common.UserId, input.UserId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserUpdate, parameters);
        }

        /// <summary>
        /// Activates or deactivates a user.
        /// </summary>
        /// <remarks>
        /// Purpose: The status toggle of the legacy UserView.aspx.
        /// Repository Interaction: QueryText.UserUpdateUserStatus (legacy User.UpdateUserStatus) with STATUS and USER_ID.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="userId">The identifier of the user.</param>
        /// <param name="status">1 active, 0 inactive.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> UpdateUserStatusAsync(int userId, int status)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Status, status, DbType.Int32);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserUpdateUserStatus, parameters);
        }

        /// <summary>
        /// Sets a new password that the user must change at the next sign-in.
        /// </summary>
        /// <remarks>
        /// Purpose: The Reset button of the legacy UserView.aspx.
        /// Repository Interaction: QueryText.UserResetPassword (legacy User.ResetPassword) with PASSWORD, PASSWORD_STATUS 0 (DefaultNumber.Zero,
        /// legacy ResetPassword.AutomaticPassword) and USER_ID.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="userId">The identifier of the user.</param>
        /// <param name="encryptedPassword">The new password, encrypted.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> ResetPasswordAsync(int userId, string encryptedPassword)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.Password, encryptedPassword, DbType.String, size: SsoColumnLengths.Password);
            parameters.Add(Params.Common.PasswordStatus, (int)DefaultNumber.Zero, DbType.Int32);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserResetPassword, parameters);
        }

        /// <summary>
        /// Updates the personal fields of a user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Save button of the legacy UserProfile.aspx.
        /// Repository Interaction: QueryText.UserProfile (legacy User.Profile) with the profile fields, PLACE and CITY NULL (as the legacy writes
        /// them) and USER_ID.
        /// Response Details: The number of rows changed.
        /// </remarks>
        /// <param name="userId">The identifier of the signed-in user.</param>
        /// <param name="input">The profile fields.</param>
        /// <returns>The number of rows changed.</returns>
        public async Task<int> UpdateProfileAsync(int userId, ProfileDTO input)
        {
            ArgumentNullException.ThrowIfNull(input);
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.FirstName, input.FirstName, DbType.String, size: SsoColumnLengths.FirstName);
            parameters.Add(Params.Common.LastName, input.LastName ?? string.Empty, DbType.String, size: SsoColumnLengths.LastName);
            parameters.Add(Params.Common.Address, input.Address ?? string.Empty, DbType.String, size: SsoColumnLengths.Address);
            parameters.Add(Params.Common.ContactNo, input.ContactNo, DbType.String, size: SsoColumnLengths.ContactNo);
            parameters.Add(Params.Common.EmailId, input.EmailId, DbType.String, size: SsoColumnLengths.EmailId);
            parameters.Add(Params.Common.Notes, input.Notes ?? string.Empty, DbType.String, size: SsoColumnLengths.Notes);
            parameters.Add(Params.Common.Place, null, DbType.String, size: SsoColumnLengths.Place);
            parameters.Add(Params.Common.CountryCode, input.CountryCode ?? string.Empty, DbType.String, size: SsoColumnLengths.CountryCode);
            parameters.Add(Params.Common.City, null, DbType.String, size: SsoColumnLengths.City);
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserProfile, parameters);
        }

        #endregion PUT Methods

        #region DELETE Methods

        /// <summary>
        /// Deletes a user.
        /// </summary>
        /// <remarks>
        /// Purpose: The Delete button of the legacy UserView.aspx (the service refuses USER_ID 1 and active users first).
        /// Repository Interaction: QueryText.UserDelete (legacy User.Delete) with USER_ID.
        /// Response Details: The number of rows deleted.
        /// </remarks>
        /// <param name="userId">The identifier of the user.</param>
        /// <returns>The number of rows deleted.</returns>
        public async Task<int> DeleteUserAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add(Params.Common.UserId, userId, DbType.Int32);
            return await dapperHandler.ExecuteAsync(QueryText.UserDelete, parameters);
        }

        #endregion DELETE Methods
    }
}
