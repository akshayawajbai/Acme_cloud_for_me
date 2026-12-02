namespace AcMECloud.Gateway.Tests
{
    /// <summary>
    /// Tests of the committed gateway settings files (appsettings.{Development,Pilot,Staging,Live}.json of the gateway project): every environment routes the sixteen services,
    /// and each service is reached at /{key} on its own port, from 5205 (auth) to 5220 (mapping): over https in Development (ADR-015), over http elsewhere.
    /// </summary>
    public class GatewaySettingsFilesTests
    {
        private static readonly string[] _environmentNames = ["Development", "Pilot", "Staging", "Live"];

        /// <summary>Gets the four environments whose settings file is committed.</summary>
        public static TheoryData<string> Environments { get; } = new(_environmentNames);

        /// <summary>Gets the service key, label and port of every service, in port order.</summary>
        public static TheoryData<string, string, int> Services { get; } = new()
        {
            { "auth", "Auth", 5205 },
            { "masters", "Masters", 5206 },
            { "finance", "Finance", 5207 },
            { "investments", "Investments", 5208 },
            { "budget", "Budget", 5209 },
            { "assets", "Assets", 5210 },
            { "payroll", "Payroll", 5211 },
            { "reports", "Reports", 5212 },
            { "utilities", "Utilities", 5213 },
            { "office", "Office", 5214 },
            { "migration", "Migration", 5215 },
            { "tools", "Tools", 5216 },
            { "tickets", "Tickets", 5217 },
            { "administration", "Administration", 5218 },
            { "common", "Common", 5219 },
            { "mapping", "Mapping", 5220 }
        };

        private static IConfiguration Load(string environment)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            string? gateway = null;
            while (directory is not null && gateway is null)
            {
                string candidate = Path.Combine(directory.FullName, "src", "Gateway", "AcMECloud.Gateway");
                gateway = Directory.Exists(candidate) ? candidate : null;
                directory = directory.Parent;
            }

            Assert.NotNull(gateway);
            return new ConfigurationBuilder().AddJsonFile(Path.Combine(gateway, "appsettings." + environment + ".json"), optional: false).Build();
        }

        [Theory]
        [MemberData(nameof(Environments))]
        public void EveryEnvironment_RoutesTheSixteenServices(string environment)
        {
            var services = GatewayServiceCatalog.Load(Load(environment));

            Assert.Equal(
                ["administration", "assets", "auth", "budget", "common", "finance", "investments", "mapping", "masters", "migration", "office", "payroll", "reports", "tickets", "tools", "utilities"],
                services.Select(service => service.Name).Order(StringComparer.Ordinal));
        }

        [Theory]
        [MemberData(nameof(Services))]
        public void EveryEnvironment_RoutesTheServiceToItsPort(string name, string label, int port)
        {
            foreach (string environment in _environmentNames)
            {
                var service = Assert.Single(GatewayServiceCatalog.Load(Load(environment)), candidate => candidate.Name == name);

                Assert.Equal("/" + name, service.PathPrefix);
                Assert.Equal(label, service.Label);
                // Development runs the services on https (owner decision 2026-11-27, ADR-015); the other environments reach them on http behind TLS termination.
                string scheme = environment == "Development" ? "https" : "http";
                Assert.Equal(scheme + "://localhost:" + port.ToString(CultureInfo.InvariantCulture), service.UpstreamOrigin);
            }
        }
    }
}
