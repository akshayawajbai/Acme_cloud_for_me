namespace AcMECloud.Unified.Services
{
    /// <summary>
    /// Issues the access tokens of AcMECloud. Only the Auth service issues tokens (ADR-002); every service validates them with the shared
    /// JWTSetting and rebuilds <see cref="UserContextData"/> from their claims (the names of <c>Constant.SessionField</c>). The implementation
    /// is <c>JwtTokenGenerator</c> in AcMECloud.Core, registered by the Auth API host; the sign-in source of the user (the existing admin_portal portal users,
    /// phase Admin 01) does not change how a token is made.
    /// </summary>
    public interface IAccessTokenGenerator
    {
        /// <summary>
        /// Creates a signed access token for a user who has been signed in.
        /// </summary>
        /// <param name="user">The signed-in user: identifier, login name, e-mail, first and last name and the role the session is for.</param>
        /// <returns>The token and the UTC time it expires.</returns>
        AccessToken CreateAccessToken(UserDetails user);
    }
}
