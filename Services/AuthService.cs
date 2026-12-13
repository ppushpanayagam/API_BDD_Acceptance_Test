using API_BDD_Acceptance_Test.Core.ApiClient;
using API_BDD_Acceptance_Test.Core.Constants;
using API_BDD_Acceptance_Test.Models.Auth;

namespace API_BDD_Acceptance_Test.Services
{
    public class AuthService
    {
        private readonly IApiClient _apiClient;

        public AuthService()
        {
            _apiClient = ApiClientFactory.Create();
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