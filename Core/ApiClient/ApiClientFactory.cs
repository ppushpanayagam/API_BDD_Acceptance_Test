namespace API_BDD_Acceptance_Test.Core.ApiClient;

public static class ApiClientFactory
{
    private static readonly IApiClient ApiClient;

    static ApiClientFactory()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://dummyjson.com")
        };
        
        ApiClient = new HttpApiClient(httpClient);
    }
    
    public static IApiClient Create()
    {
        return ApiClient;
    }
}