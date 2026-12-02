namespace AcMECloud.Core
{
    /// <summary>
    /// Checks that every action of an API assembly either is reachable before sign-in ([AllowAnonymous]) or declares the portals it serves
    /// (<see cref="PortalAccessAttribute"/> on the action or its controller), ADR-021. Each service's API test project runs it, so an action added
    /// without a portal declaration fails <c>dotnet test</c> instead of serving every portal.
    /// </summary>
    public static class PortalAccessInspector
    {
        /// <summary>
        /// Finds every concrete controller of an assembly and lists the actions that declare no portal.
        /// </summary>
        /// <param name="apiAssembly">The API project assembly.</param>
        /// <returns>One text per action without a declaration; empty when every action is covered.</returns>
        public static IReadOnlyList<string> FindUndeclaredActions(Assembly apiAssembly)
        {
            ArgumentNullException.ThrowIfNull(apiAssembly);

            return FindUndeclaredActions(apiAssembly.GetTypes().Where(type => type.IsClass && !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type)));
        }

        /// <summary>
        /// Lists the actions of the given controllers that are neither anonymous nor declare a portal.
        /// </summary>
        /// <param name="controllerTypes">The controller types to check.</param>
        /// <returns>One text per action without a declaration; empty when every action is covered.</returns>
        public static IReadOnlyList<string> FindUndeclaredActions(IEnumerable<Type> controllerTypes)
        {
            ArgumentNullException.ThrowIfNull(controllerTypes);

            var problems = new List<string>();
            foreach (var controller in controllerTypes.OrderBy(type => type.FullName, StringComparer.Ordinal))
            {
                bool controllerAnonymous = controller.GetCustomAttribute<AllowAnonymousAttribute>() is not null;
                bool controllerDeclared = controller.GetCustomAttribute<PortalAccessAttribute>() is { Portals.Count: > 0 };
                var actions = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Where(method => method.DeclaringType?.Assembly == controller.Assembly && !method.IsSpecialName && method.GetCustomAttribute<NonActionAttribute>() is null)
                    .OrderBy(method => method.Name, StringComparer.Ordinal);
                foreach (var action in actions)
                {
                    bool anonymous = controllerAnonymous || action.GetCustomAttribute<AllowAnonymousAttribute>() is not null;
                    bool declared = controllerDeclared || action.GetCustomAttribute<PortalAccessAttribute>() is { Portals.Count: > 0 };
                    if (!anonymous && !declared)
                    {
                        problems.Add($"{controller.Name}.{action.Name}: {PortalAccessMessages.MissingPortalDeclaration}");
                    }
                }
            }

            return problems;
        }
    }
}
