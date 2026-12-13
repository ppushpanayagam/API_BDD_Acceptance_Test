using System.Net;
using System.Text.Json;
using API_BDD_Acceptance_Test.Core.Context;
using API_BDD_Acceptance_Test.Models.Auth;
using API_BDD_Acceptance_Test.Models.Auth.Services;
using API_BDD_Acceptance_Test.Services;
using FluentAssertions;
using Reqnroll;

namespace API_BDD_Acceptance_Test.StepDefinitions.Auth
{
    [Binding]
    public class LoginStep
    {
        private readonly ScenarioData _scenarioData;
        
        private readonly AuthService _authService;
        
        private LoginRequest _loginRequest;

        public LoginStep(ScenarioData scenarioData, AuthService authService)
        {
            _scenarioData = scenarioData;
            _authService = new AuthService();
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
            _scenarioData.Response = await _authService.Login(_loginRequest);
        }

        [Then(@"the user logged in successfully")]
        public void ThenTheLoginRequestIsValid()
        {
            _scenarioData.Response!.StatusCode.Should().Be(HttpStatusCode.OK);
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
        
        [Then(@"the user failed to log in")]
        public void ThenTheUserFailedToLogIn()
        {
            _scenarioData.Response!.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
        
        [Given(@"the user set with empty credentials")]
        public void GivenTheUserSetWithEmptyCredentials()
        {
            _loginRequest = new LoginRequest
            {
                Username = "emilys",
                Password = "password",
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
            _scenarioData.ResponseContent = await _scenarioData.Response.Content.ReadAsStringAsync();
            _scenarioData.LoginResponse = JsonSerializer.Deserialize<LoginResponse>(_scenarioData.ResponseContent);
            _scenarioData.AccessToken =  _scenarioData.LoginResponse?.AccessToken;
        }
    }
}