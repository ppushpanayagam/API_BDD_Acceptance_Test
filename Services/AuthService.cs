using API_BDD_Acceptance_Test.Core.ApiClient;
using API_BDD_Acceptance_Test.Models.Auth.Core.Constants;
using API_BDD_Acceptance_Test.Models.Auth.Services;

namespace API_BDD_Acceptance_Test.Services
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
        
        public async Task<HttpResponseMessage> GetCurrentUser(string authToken)
        {
            return await _apiClient.GetAsync(
                AuthEndpoints.CurrentUser,
                authToken
            );
        }
    }
}