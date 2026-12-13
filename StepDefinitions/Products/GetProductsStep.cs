using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Products;
using API_BDD_Acceptance_Test.Services;
using FluentAssertions;
using Reqnroll;
using Reqnroll.Formatters.PayloadProcessing.Cucumber;

namespace API_BDD_Acceptance_Test.StepDefinitions.Products;

[Binding]
public class GetProductsStep
{
    private readonly ScenarioData _scenarioData;
    private readonly ProductService _productService;

    public GetProductsStep(ScenarioData scenarioData, ProductService productService)
    {
        _scenarioData = scenarioData;
        _productService = new ProductService();
    }

    [When(@"the get product request is called with valid parameter ""(.*)""")]
    public async Task WhenTheGetProductRequestIsCalledWithValidParameter(string phoneTitle)
    {
        _scenarioData.Response = await _productService.GetProductByName(phoneTitle);
        _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
        _scenarioData.SearchProductResponse = JsonSerializer.Deserialize<SearchProductResponse>(
            _scenarioData.ResponseContent,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }

    [Then(@"the product ""(.*)"" price should be (.*)")]
    public void ThenTheProductPriceShouldBe(string title, decimal expectedPrice)
    {
        var product = _scenarioData.SearchProductResponse!.Products?.FirstOrDefault(p => p.Title == title);
        product!.Price.Should().Be(expectedPrice);
    }

    [When(@"the get product request is called with valid position (.*) of the product")]
    public async Task WhenTheGetProductRequestIsCalledWithValidPosition(int position)
    {
        _scenarioData.Response = await _productService.GetProductByPosition(position);
        _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
        _scenarioData.SearchProductResponse = JsonSerializer.Deserialize<SearchProductResponse>(
            _scenarioData.ResponseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }

    [Then(@"the 15th product Id should be (.*)")]
    public void ThenThe15thProductIdShouldBe(int productId)
    {
        var product = _scenarioData.SearchProductResponse!.Products?.Single();
        product!.Id.Should().Be(productId);
    }
}