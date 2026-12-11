using Microsoft.Extensions.Configuration;

namespace DefaultNamespace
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