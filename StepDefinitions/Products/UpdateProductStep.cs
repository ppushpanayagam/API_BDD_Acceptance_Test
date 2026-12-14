using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Products;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Products;

[Binding]
public class UpdateProductStep
{
    private readonly ScenarioData _scenarioData;
    private readonly ProductService _productService;
    private UpdateProductRequest? _updateProductRequest;
    
    public UpdateProductStep(ScenarioData scenarioData,  ProductService productService)
    {
        _scenarioData = scenarioData;
        _productService = productService;
    }

    [Given(@"the update product request set with valid details")]
    public void GivenTheProductRequestSetWithValidDetails()
    {
        _updateProductRequest = new UpdateProductRequest
        {
            Title = "FlipPhone",
        };
    }

    [When(@"the update product request is called with id (.*)")]
    public async Task WhenTheUpdateProductRequestIsCalledWithId(int id)
    {
        _scenarioData.Response = await _productService.UpdateProduct(id, _updateProductRequest ?? throw new InvalidOperationException("Update product request was not Initiated"));
        _scenarioData.UpdateProductResponse = await ResponseHelper.DeserializeResponse<UpdateProductResponse>(_scenarioData.Response);
    }

    [Then(@"the response should have updated title of the product")]
    public void ThenTheResponseShouldHaveUpdatedTitleOfTheProduct()
    {
        _scenarioData.UpdateProductResponse!.Title.Should().Be(_updateProductRequest!.Title);
    }
}