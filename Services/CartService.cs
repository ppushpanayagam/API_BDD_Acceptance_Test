using API_BDD_Acceptance_Test.Core.ApiClient;
using API_BDD_Acceptance_Test.Core.Constants;

namespace API_BDD_Acceptance_Test.Services;

public class CartService
{
    private readonly IApiClient _apiClient;
    
    public CartService()
    {
        _apiClient = ApiClientFactory.Create();
    }
    
    public async Task<HttpResponseMessage> DeleteCart(int id)
    {
        return await _apiClient.DeleteAsync($"{CartEndpoints.DeleteCart}/{id}");
    }

    public async Task<HttpResponseMessage> AddItemToCart(AddCartRequest request)
    {
        return await _apiClient.PostAsync(CartEndpoints.AddCart, request);
    }
}