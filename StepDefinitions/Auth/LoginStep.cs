using System.Net;
using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Auth;
using API_BDD_Acceptance_Test.Services;
using API_BDD_Acceptance_Test.Utils;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Auth
{
    [Binding]
    public class LoginStep
    {
        private readonly ScenarioData _scenarioData;
        
        private readonly AuthService _authService;
        
        private LoginRequest? _loginRequest;

        public LoginStep(ScenarioData scenarioData, AuthService authService)
        {
            _scenarioData = scenarioData;
            _authService = authService;
        }

        [Given(@"the user set with valid credentials")]
        public void GivenTheUserSuccessfullyLoginWithValidCredentials()
        {
            _loginRequest = new LoginRequest
            {
                Username = "emilys",
                Password = "emilyspass",
            };
        }

        [When(@"the login POST request is called")]
        public async Task WhenILogin()
        {
            _scenarioData.Response = await _authService.Login(_loginRequest ?? throw new InvalidOperationException("Login Request was not Initiated"));
            _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
            if (_scenarioData.Response.IsSuccessStatusCode)
            {
                _scenarioData.LoginResponse = await ResponseHelper.DeserializeResponse<LoginResponse>(
                    _scenarioData.Response);
            }
        }

        [Then(@"the user logged in successfully")]
        public void ThenTheLoginRequestIsValid()
        {
            _scenarioData.Response!.StatusCode.Should().Be(HttpStatusCode.OK);
            _scenarioData.LoginResponse.Should().NotBeNull();
            _scenarioData.LoginResponse!.AccessToken.Should().NotBeNullOrEmpty();
            _scenarioData.LoginResponse!.FirstName.Should().Be("Emily");
            _scenarioData.LoginResponse!.LastName.Should().Be("Johnson");
        }
        
        [Given(@"the user set with invalid username")]
        public void GivenTheUserFailedToLoginWithInvalidUsername()
        {
            _loginRequest = new LoginRequest
            {
                Username = "username",
                Password = "emilyspass",
            };
        }
        
        [Given(@"the user set with invalid password")]
        public void GivenTheUserFailedToLoginWithInvalidPassword()
        {
            _loginRequest = new LoginRequest
            {
                Username = "emilys",
                Password = "password",
            };
        }
        
        [Then(@"the login should fail with ""(.*)""")]
        public void ThenTheLoginShouldFailWith(string expectedMessage)
        {
            _scenarioData.Response!.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            _scenarioData.ResponseContent.Should().Contain(expectedMessage);
        }
        
        [Given(@"the user set with empty credentials")]
        public void GivenTheUserSetWithEmptyCredentials()
        {
            _loginRequest = new LoginRequest
            {
                Username = "emilys",
                Password = string.Empty,
            };
        }

        [Given(@"the user is authenticated")]
        public async Task GivenTheUserIsAuthenticated()
        {
            _loginRequest = new LoginRequest
            {
                Username = "emilys",
                Password = "emilyspass",
            };
            
            _scenarioData.Response = await _authService.Login(_loginRequest);
            _scenarioData.LoginResponse = await ResponseHelper.DeserializeResponse<LoginResponse>(_scenarioData.Response);
            _scenarioData.AccessToken =  _scenarioData.LoginResponse?.AccessToken;
        }
    }
}