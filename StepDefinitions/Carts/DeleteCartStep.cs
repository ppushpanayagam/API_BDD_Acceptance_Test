using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Carts;
using API_BDD_Acceptance_Test.Services;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Carts;

[Binding]
public class DeleteCartStep
{
    private readonly ScenarioData _scenarioData;
    private readonly CartService _cartService;

    public DeleteCartStep(ScenarioData scenarioData, CartService cartService)
    {
        _scenarioData = scenarioData;
        _cartService = new CartService();
    }

    [When(@"the delete cart request is called with valid (.*)")]
    public async Task WhenTheDeleteCartRequestIsCalledWithValid(int cartId)
    {
        _scenarioData.Response = await _cartService.DeleteCart(cartId);
        _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
        _scenarioData.CartResponse = JsonSerializer.Deserialize<CartResponse>(
            _scenarioData.ResponseContent,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }

    [Then(@"I delete a cart")]
    public void WhenIDeleteACart()
    {
        
    }
}
