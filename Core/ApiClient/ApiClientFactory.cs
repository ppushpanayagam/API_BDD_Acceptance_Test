using API_BDD_Acceptance_Test.Core.Configuration;

namespace API_BDD_Acceptance_Test.Core.ApiClient;

public static class ApiClientFactory
{
    private static readonly IApiClient ApiClient;

    static ApiClientFactory()
    {
        var settings = ConfigurationManager.GetSettings();

        if (string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            throw new InvalidOperationException("Base URL was not configured");
        }
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri(settings.BaseUrl),
            Timeout = TimeSpan.FromSeconds(settings.Timeout)
        };
        
        ApiClient = new HttpApiClient(httpClient);
    }
    
    public static IApiClient Create()
    {
        return ApiClient;
    }
}