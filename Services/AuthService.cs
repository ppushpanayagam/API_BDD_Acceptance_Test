using API_BDD_Acceptance_Test.Core.Constants;

namespace DefaultNamespace
{
    public class AuthService
    {
        private readonly IApiClient _apiClient;

        public AuthService()
        {
            var httpClient = new System.Net.Http.HttpClient
            {
                BaseAddress = new Uri("https://dummyjson.com")
            };
            _apiClient = new HttpApiClient(httpClient);
        }

        public async Task<HttpResponseMessage> Login(LoginRequest request)
        {
            return await _apiClient.PostAsync(

                AuthEndpoints.Login,
                request
            );
        }
    }
}