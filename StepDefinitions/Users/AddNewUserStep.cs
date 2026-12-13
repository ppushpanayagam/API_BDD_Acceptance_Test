using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Constants;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Users;
using API_BDD_Acceptance_Test.Services;
using FluentAssertions;
using Reqnroll;
using Reqnroll.Formatters.PayloadProcessing.Cucumber;

namespace API_BDD_Acceptance_Test.StepDefinitions.Users;

[Binding]
public class AddNewUserStep
{
    private AddUserRequest _addUserRequest;
    private readonly ScenarioData _scenarioData;
    private readonly UserService _userService;

    public AddNewUserStep(ScenarioData scenarioData, UserService userService)
    {
        _scenarioData = scenarioData;
        _userService = new UserService();
    }

    [Given(@"the add new user request set with valid details")]
    public void GivenTheAddNewUserRequestSetWithValidDetails()
    {
        _addUserRequest = UseTestDataFactory.CreateUser();
    }

    [When(@"the add new user request is called")]
    public async Task WhenTheAddNewUserRequestIsCalled()
    {
        _scenarioData.Response = await _userService.AddNewUser(
            _addUserRequest);
        _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
        _scenarioData.AddNewUserResponse = JsonSerializer.Deserialize<AddNewUserResponse>(
            _scenarioData.ResponseContent,
            new JsonSerializerOptions{PropertyNameCaseInsensitive = true});
    }
    
    [When(@"the add new user request is called with invalid endpoint")]
    public async Task WhenTheAddNewUserRequestIsCalledWithInvalidEndpoint()
    {
        _scenarioData.Response = await _userService.AddNewUser(
            _addUserRequest, UserEndpoints.InvalidAddUser);
    }

    [Then(@"the response should have id for created user")]
    public void ThenTheResponseShouldHaveIdForCreatedUser()
    {
        _scenarioData.Response.HasId();
    }

    [Then(@"the response should have created user details")]
    public void ThenTheResponseShouldHaveCreatedUserDetails()
    {
        _scenarioData.AddNewUserResponse!.FirstName.Should().Be(_addUserRequest.FirstName);
        _scenarioData.AddNewUserResponse!.LastName.Should().Be(_addUserRequest.LastName);
    }
}