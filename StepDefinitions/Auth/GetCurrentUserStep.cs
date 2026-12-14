using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Auth;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Auth;

[Binding]
public class GetCurrentUserStep
{
    private readonly ScenarioData _scenarioData;
    private readonly AuthService _authService;

    public GetCurrentUserStep(ScenarioData scenarioData, AuthService authService)
    {
        _scenarioData = scenarioData;
        _authService = authService;
    }
    
    [Given(@"the get current user request set with (.*) token")]
    public void GivenTheGetCurrentUserRequestSetWithInvalidAuthToken(string token)
    {
        _scenarioData.AccessToken = AuthHelper.GetToken(token);
    }

    [When(@"the get current user request is called")]
    public async Task WhenTheGetCurrentUserRequestIsCalled()
    {
        _scenarioData.Response = await _authService.GetCurrentUser(_scenarioData.AccessToken!);
        _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
        _scenarioData.GetCurrentUserResponse = await ResponseHelper.DeserializeResponse<GetCurrentUserResponse>(_scenarioData.Response);
    }

    [Then(@"the user details should be in the response")]
    public void ThenTheUserDetailsShouldBeInTheResponse()
    {
        _scenarioData.GetCurrentUserResponse!.Id.Should().Be(1);
        _scenarioData.GetCurrentUserResponse!.FirstName.Should().Be("Emily");
        _scenarioData.GetCurrentUserResponse!.LastName.Should().Be("Johnson");
    }

    [Then(@"the response message should be (.*)")]
    public void ThenTheResponseMessageShouldBe(string expectedMessage)
    {
        _scenarioData.ResponseContent.Should().Contain(expectedMessage);
    }
}