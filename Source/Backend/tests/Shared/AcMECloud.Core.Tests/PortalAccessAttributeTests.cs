namespace AcMECloud.Core.Tests
{
    /// <summary>
    /// Tests for <see cref="PortalAccessAttribute"/> (ADR-021): a token of another portal gets 403, a token without a known Portal claim gets 401,
    /// a token of a served portal passes, and anonymous or unauthenticated requests are left to [AllowAnonymous] / [Authorize]. An action-level
    /// declaration replaces the controller's.
    /// </summary>
    public sealed class PortalAccessAttributeTests
    {
        /// <summary>
        /// Builds an authorization context for a user with the given portal claim (null for none) and the endpoint metadata given.
        /// </summary>
        private static AuthorizationFilterContext CreateContext(string? portal, bool authenticated, params object[] metadata)
        {
            var claims = new List<Claim> { new(SessionField.UserId, "1") };
            if (portal is not null)
            {
                claims.Add(new Claim(SessionField.Portal, portal));
            }

            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(authenticated ? new ClaimsIdentity(claims, "Test") : new ClaimsIdentity()),
                RequestServices = new ServiceCollection().AddLogging().BuildServiceProvider()
            };
            var actionDescriptor = new ActionDescriptor { EndpointMetadata = [.. metadata] };
            return new AuthorizationFilterContext(new ActionContext(httpContext, new RouteData(), actionDescriptor), []);
        }

        [Theory]
        [InlineData("Admin")]
        [InlineData("HeadOffice")]
        public void OnAuthorization_ServedPortal_Passes(string portal)
        {
            var filter = new PortalAccessAttribute(PortalName.Admin, PortalName.HeadOffice);
            var context = CreateContext(portal, true, filter);

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_HeadOfficeTokenOnAnAdminEndpoint_Returns403()
        {
            var filter = new PortalAccessAttribute(PortalName.Admin);
            var context = CreateContext(PortalName.HeadOffice, true, filter);

            filter.OnAuthorization(context);

            var result = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
            var body = Assert.IsType<ResultArgs>(result.Value);
            Assert.Equal(ErrorCodes.Forbidden, body.StatusCode);
            Assert.Equal(ErrorMessages.Forbidden, body.StatusMessage);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("SuperAdmin")]
        public void OnAuthorization_NoKnownPortalClaim_Returns401(string? portal)
        {
            var filter = new PortalAccessAttribute(PortalName.Admin);
            var context = CreateContext(portal, true, filter);

            filter.OnAuthorization(context);

            var result = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status401Unauthorized, result.StatusCode);
            Assert.Equal(ErrorMessages.UnAuthorized, Assert.IsType<ResultArgs>(result.Value).StatusMessage);
        }

        [Fact]
        public void OnAuthorization_AnonymousEndpoint_IsNotChecked()
        {
            var filter = new PortalAccessAttribute(PortalName.Admin);
            var context = CreateContext(PortalName.HeadOffice, true, filter, new AllowAnonymousAttribute());

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_Unauthenticated_IsLeftToAuthorize()
        {
            var filter = new PortalAccessAttribute(PortalName.Admin);
            var context = CreateContext(null, false, filter);

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void OnAuthorization_ActionDeclaration_ReplacesTheControllers()
        {
            var controllerLevel = new PortalAccessAttribute(PortalName.Admin);
            var actionLevel = new PortalAccessAttribute(PortalName.Admin, PortalName.HeadOffice);
            var context = CreateContext(PortalName.HeadOffice, true, controllerLevel, actionLevel);

            controllerLevel.OnAuthorization(context);
            actionLevel.OnAuthorization(context);

            Assert.Null(context.Result);
        }
    }
}
