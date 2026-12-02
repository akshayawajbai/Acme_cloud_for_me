namespace AcMECloud.Core.Tests
{
    /// <summary>
    /// Tests for <see cref="PortalAccessInspector"/> (ADR-021): an action is covered when it is anonymous or declares its portals on itself or its
    /// controller; any other action is listed.
    /// </summary>
    public sealed class PortalAccessInspectorTests
    {
        [Fact]
        public void FindUndeclaredActions_DeclaredOrAnonymousActions_AreCovered()
        {
            var problems = PortalAccessInspector.FindUndeclaredActions([typeof(PortalDeclaredController), typeof(PortalMixedController)]);

            Assert.Empty(problems);
        }

        [Fact]
        public void FindUndeclaredActions_ActionWithoutDeclaration_IsListed()
        {
            var problems = PortalAccessInspector.FindUndeclaredActions([typeof(PortalUndeclaredController)]);

            Assert.Equal($"{nameof(PortalUndeclaredController)}.{nameof(PortalUndeclaredController.Open)}: {PortalAccessMessages.MissingPortalDeclaration}", Assert.Single(problems));
        }
    }

    /// <summary>A controller that declares its portals once, for every action.</summary>
    [PortalAccess(PortalName.Admin)]
    public sealed class PortalDeclaredController: ControllerBase
    {
        /// <summary>An action covered by the controller's declaration.</summary>
        /// <returns>200.</returns>
        public IActionResult Get()
        {
            return Ok();
        }
    }

    /// <summary>A controller whose actions are anonymous or declare their own portals.</summary>
    public sealed class PortalMixedController: ControllerBase
    {
        /// <summary>An anonymous action.</summary>
        /// <returns>200.</returns>
        [AllowAnonymous]
        public IActionResult SignIn()
        {
            return Ok();
        }

        /// <summary>An action that declares its portals.</summary>
        /// <returns>200.</returns>
        [PortalAccess(PortalName.Admin, PortalName.HeadOffice)]
        public IActionResult Access()
        {
            return Ok();
        }
    }

    /// <summary>A controller with an action that declares nothing.</summary>
    public sealed class PortalUndeclaredController: ControllerBase
    {
        /// <summary>An action without a portal declaration.</summary>
        /// <returns>200.</returns>
        public IActionResult Open()
        {
            return Ok();
        }
    }
}
