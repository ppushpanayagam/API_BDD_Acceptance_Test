using System.Net;
using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Constants;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Users;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Users;

[Binding]
public class GetUsersStep
{
    private readonly ScenarioData _scenarioData;
    private readonly UserService _userService;

    public GetUsersStep(ScenarioData scenarioData, UserService userService)
    {
        _scenarioData = scenarioData;
        _userService = new UserService();
    }
    
    [When(@"the get users request is called")]
    public async Task WhenTheGetUsersRequestIsCalled()
    {
        _scenarioData.Response = await _userService.GetUsers();
        _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
        _scenarioData.GetUsersResponse = JsonSerializer.Deserialize<GetUsersResponse>(_scenarioData.ResponseContent!, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    
    [When(@"the get users request is called with invalid endpoint")]
    public async Task WhenTheGetUsersRequestIsCalledWithInvalidEndpoint()
    {
        _scenarioData.Response = await _userService.GetUsers(UserEndpoints.InvalidUsers);
    }

    [Then(@"there should be (.*) users with ""(.*)"" hair")]
    public void ThenVerifyHowManyUsersHaveRedHair(int expectedCount, string hairColor)
    {
        var actualCount = UserHelper.GetUserCountByHairColor(_scenarioData.GetUsersResponse!, hairColor);
        actualCount.Should().Be(expectedCount);
    }

    [Then(@"the response status code should be (.*)")]
    public void ThenResponseStatusCodeShouldBe(int expectedCount)
    {
        AssertionHelper.VerifyStatusCode(
            _scenarioData.Response!, (HttpStatusCode)expectedCount);
    }
}