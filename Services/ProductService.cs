using System.Net;
using API_BDD_Acceptance_Test.Core.ApiClient;
using API_BDD_Acceptance_Test.Core.Constants;
using API_BDD_Acceptance_Test.Models.Products;

namespace API_BDD_Acceptance_Test.Services;

public class ProductService
{
    private readonly IApiClient _apiClient;

    public ProductService()
    {
        _apiClient = ApiClientFactory.Create();
    }
    
    public async Task<HttpResponseMessage> UpdateProduct(int productId, UpdateProductRequest request)
    {
        return await _apiClient.PutAsync(ProductEndpoints.UpdateProductTitle(productId),  request);
    }

    public async Task<HttpResponseMessage> GetProductByName(string productName)
    {
        var encodedProductName = Uri.EscapeDataString(productName);
        return await _apiClient.GetAsync($"{ProductEndpoints.SearchProducts}?q={encodedProductName}");
    }

    public async Task<HttpResponseMessage> GetProductByPosition(int position)
    {
        var skip = position - 1;
        return await _apiClient.GetAsync(
            $"{ProductEndpoints.Products}?limit=1&skip={skip}"
            );
    }
}