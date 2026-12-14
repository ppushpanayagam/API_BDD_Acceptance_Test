using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Carts;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Carts;

[Binding]
public class AddCartStep
{
    private readonly ScenarioData _scenarioData;
    private readonly CartService _cartService;
    private AddCartRequest? _addCartRequest;

    public AddCartStep(ScenarioData scenarioData, CartService cartService)
    {
        _scenarioData = scenarioData;
        _cartService = cartService;
    }

    [Given(@"the add to cart request set with valid details")]
    public void GivenTheAddToCartRequestSetWithValidDetails()
    {
        _addCartRequest = new AddCartRequest
        {
            UserId = 1,
            Products = new List<CartItems>()
            {
                new()
                {
                    Id = 104,
                    Quantity = 2
                },
                new()
                {
                    Id = 105,
                    Quantity = 2
                },
                new()
                {
                    Id = 108,
                    Quantity = 4
                },
                new()
                {
                    Id = 110,   
                    Quantity = 1
                },
                new()
                {
                    Id = 123,
                    Quantity = 4
                }
            }
        };
    }

    [When(@"the Add to cart request is called")]
    public async Task WhenTheAddToCartRequestIsCalled()
    {
        _scenarioData.Response = await _cartService.AddItemToCart(_addCartRequest ?? throw new InvalidOperationException("AddCart Request was not Initiated"));
        _scenarioData.CartResponse = await ResponseHelper.DeserializeResponse<CartResponse>(_scenarioData.Response);
    }

    [Then(@"verify the total discounted percentage")]
    public void ThenVerifyTheTotalDiscountedPercentage()
    {
        var total = _scenarioData.CartResponse!.Total;
        var discountedTotal = _scenarioData.CartResponse!.DiscountedTotal;

        total.Should().BeGreaterThan(0);
        discountedTotal.Should().BeGreaterThan(0);
        discountedTotal.Should().BeLessThanOrEqualTo(total!.Value);
        var discountPercentage = ((total - discountedTotal) / total) * 100;
        
        discountPercentage.Should().BeApproximately(9.90m, 0.01m);
    }
}