using API_BDD_Acceptance_Test.Core.ApiClient;
using API_BDD_Acceptance_Test.Core.Constants;
using API_BDD_Acceptance_Test.Models.Users;

namespace API_BDD_Acceptance_Test.Services;

public class UserService
{
    private readonly IApiClient _apiClient;
    
    public UserService()
    {
        _apiClient = ApiClientFactory.Create();
    }

    public async Task<HttpResponseMessage> GetUsers(
        string endpoint = UserEndpoints.Users)
    {
        return await _apiClient.GetAsync(endpoint);
    }
    
    public async Task<HttpResponseMessage> AddNewUser(AddUserRequest request, string endPoint =  UserEndpoints.AddUser)
    {
        return await _apiClient.PostAsync(endPoint, request);
    }
}