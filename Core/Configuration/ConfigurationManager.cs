using Microsoft.Extensions.Configuration;

namespace API_BDD_Acceptance_Test.Models.Auth.Services
{
    public class ConfigurationManager
    {
        private static IConfigurationRoot? _configuration;

        public static IConfigurationRoot Configuration =>
            _configuration ??= new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Config/appsettings.json")
                .Build();
    }
}