using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Carts;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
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
        _scenarioData.CartResponse = await ResponseHelper.DeserializeResponse<CartResponse>(_scenarioData.Response);
    }

    [Then(@"the deleted cart id (.*) should be in the response")]
    public void ThenTheDeletedCartIdShouldBeInTheResponse(int cartId)
    {
        _scenarioData.CartResponse!.Id.Should().Be(cartId);
    }
}
