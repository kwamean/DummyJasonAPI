using DummyAPITestAssessment.Helpers;
using Microsoft.Playwright;
using Reqnroll;
using System.Text.Json;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class AuthenticationStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;

        [Given("Dummy API URL is valid and available")]
        public void GivenDummyAPIURLIsValidAndAvailable()
        {
            Assert.That(_scenarioContext.TryGetValue<APIHelper>("APIHelper", out _), Is.True, "The API request helper was not created by the scenario hook.");
            _scenarioContext.Set(true, "IsDummyAPIRunning");
        }

        [When("I send a POST request to {string} with valid credentials")]
        public async Task WhenISendAPOSTRequestToWithValidCredentials(string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
            var payload = ConfigReader.GetSection<LoginPayload>("LoginPayload");

            await apiHelper.PostAsync(path, payload);
        }

        [Then("I should receive a {int} OK response")]
        public void ThenIShouldReceiveAOKResponse(int statusCode)
        {
            var response = _scenarioContext.Get<IAPIResponse>("LoginResponse");
            Assert.That(response.Status, Is.EqualTo(statusCode));
        }

        [When("I store the access token from the login response")]
        public void WhenIStoreTheAccessTokenFromTheLoginResponse()
        {
            throw new PendingStepException();
        }

        [When("I send a GET request to {string} with the access token")]
        public void WhenISendAGETRequestToWithTheAccessToken(string p0)
        {
            throw new PendingStepException();
        }

        [Then("the response status code should be {int}")]
        public void ThenTheResponseStatusCodeShouldBe(int p0)
        {
            throw new PendingStepException();
        }

        [Then("the user id should match the expected id")]
        public void ThenTheUserIdShouldMatchTheExpectedId()
        {
            throw new PendingStepException();
        }

        [Then("the user first name should match the expected first name")]
        public void ThenTheUserFirstNameShouldMatchTheExpectedFirstName()
        {
            throw new PendingStepException();
        }

        [Then("the user last name should match the expected last name")]
        public void ThenTheUserLastNameShouldMatchTheExpectedLastName()
        {
            throw new PendingStepException();
        }


    }
}
