
using Microsoft.Extensions.Configuration;

namespace API_BDD_Acceptance_Test.Core.Configuration
{
    public static class ConfigurationManager
    {
        public static AppSettings GetSettings()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("Config/appSettings.json")
                .Build();
            
            return configuration.GetSection("AppSettings")
                .Get<AppSettings>()!;
        }
            
    }
}