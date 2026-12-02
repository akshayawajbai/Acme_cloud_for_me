namespace AcMECloud.Core
{
    /// <summary>
    /// Declares the portals (Constant.PortalName) an endpoint serves and refuses every other portal before the action runs (ADR-021).
    /// </summary>
    /// <remarks>
    /// Purpose: User and role identifiers are unique only within one database (role 1 is "Admin" in admin_portal and in every head-office
    /// database), so a token must never reach an endpoint of another portal. Every action that needs a token declares its portals with this
    /// attribute, on the controller or on the action; <see cref="PortalAccessInspector"/> makes a test fail for an action that declares none.
    /// Business Logic: An endpoint marked [AllowAnonymous] is not checked, and an unauthenticated request is left to [Authorize] (401). A token
    /// without a known Portal claim (issued before ADR-021, or forged) answers 401 UnAuthorized, so the user signs in again; a token of a portal
    /// the endpoint does not serve answers 403 Forbidden. Both run before any role, right or database check. When the controller and the action
    /// both carry the attribute, the action's declaration is the one that applies (the controller's is skipped).
    /// Response Details: 401 / 403 with a ResultArgs body (StatusCode and the shared ErrorMessages text), as every other API answer.
    /// </remarks>
    /// <param name="portals">The portals the endpoint serves (Constant.PortalName members).</param>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class PortalAccessAttribute(params string[] portals): Attribute, IAuthorizationFilter
    {
        /// <summary>
        /// Gets the portals the endpoint serves.
        /// </summary>
        public IReadOnlyList<string> Portals { get; } = portals ?? [];

        /// <summary>
        /// Refuses a request whose token is of no known portal (401) or of a portal the endpoint does not serve (403).
        /// </summary>
        /// <remarks>
        /// Purpose: The portal check of ADR-021, run as an authorization filter (after authentication, before model binding and the action).
        /// Business Logic: Skipped for [AllowAnonymous] endpoints, for unauthenticated requests (left to [Authorize]) and when a later (action
        /// level) PortalAccessAttribute of the same endpoint applies instead. The portal is read from the validated token's Portal claim only.
        /// Response Details: sets the result to 401 or 403 with a ResultArgs body; leaves it unset when the portal is allowed.
        /// </remarks>
        /// <param name="context">The authorization filter context of the request.</param>
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            var metadata = context.ActionDescriptor.EndpointMetadata;
            if (metadata.OfType<IAllowAnonymous>().Any() || !ReferenceEquals(metadata.OfType<PortalAccessAttribute>().LastOrDefault() ?? this, this))
            {
                return;
            }

            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true)
            {
                return;
            }

            string portal = user.FindFirst(SessionField.Portal)?.Value ?? string.Empty;
            string userId = user.FindFirst(SessionField.UserId)?.Value ?? string.Empty;
            var logger = context.HttpContext.RequestServices.GetService<ILoggerFactory>()?.CreateLogger<PortalAccessAttribute>();
            if (!PortalName.All.Contains(portal, StringComparer.Ordinal))
            {
                if (logger is not null)
                {
                    AppLogger.LogWarning(logger, null, PortalAccessMessages.PortalClaimMissing, userId);
                }

                context.Result = new ObjectResult(new ResultArgs { StatusCode = ErrorCodes.UnAuthorized, StatusMessage = ErrorMessages.UnAuthorized }) { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            if (!Portals.Contains(portal, StringComparer.Ordinal))
            {
                if (logger is not null)
                {
                    AppLogger.LogWarning(logger, null, PortalAccessMessages.PortalRefused, userId, portal, context.HttpContext.Request.Path.Value ?? string.Empty, string.Join(',', Portals));
                }

                context.Result = new ObjectResult(new ResultArgs { StatusCode = ErrorCodes.Forbidden, StatusMessage = ErrorMessages.Forbidden }) { StatusCode = StatusCodes.Status403Forbidden };
            }
        }
    }
}
