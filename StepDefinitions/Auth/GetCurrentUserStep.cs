using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Auth;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Auth;

public class GetCurrentUserStep
{
    private readonly ScenarioData _scenarioData;
    private readonly AuthService _authService;

    public GetCurrentUserStep(ScenarioData scenarioData, AuthService authService)
    {
        _scenarioData = scenarioData;
        _authService = new AuthService();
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
        _scenarioData.GetCurrentUserResponse = JsonSerializer.Deserialize<GetCurrentUserResponse>(_scenarioData.ResponseContent);
    }

    [Then(@"the response status code should be (.*)")]
    public void ThenTheResponseStatusCodeShouldBe(int statusCode)
    {
        _scenarioData.GetCurrentUserResponse!.Id.Should().Be(1);
        _scenarioData.GetCurrentUserResponse!.FirstName.Should().Be("Emily");
        _scenarioData.GetCurrentUserResponse!.LastName.Should().Be("Johnson");
    }
}