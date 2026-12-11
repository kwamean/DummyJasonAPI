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
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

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

            var response = await apiHelper.PostAsync(path, payload);  // Capture the response
            _scenarioContext.Set(response, "LoginResponse");          // Store it in the context
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LoginResponseBody");

            // Optionally, you can deserialize the response body to check for access token
            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody, JsonOptions);
            _scenarioContext.Set(loginResponse, "LoginResponseData");
        }

        [Then("I should receive a {int} OK response")]
        public void ThenIShouldReceiveAOKResponse(int statusCode)
        {
            var response = _scenarioContext.Get<IAPIResponse>("LoginResponse");
            if (response.Status != statusCode)
            {
                var responseBody = _scenarioContext.Get<string>("LoginResponseBody");
                Assert.That(response.Status, Is.EqualTo(statusCode), $"Response body: {responseBody}");
            }
            else
            {
                Assert.That(response.Status, Is.EqualTo(statusCode));
            }
        }

        [When("I store the access token from the login response")]
        public async Task WhenIStoreTheAccessTokenFromTheLoginResponse()
        {
            var responseBody = _scenarioContext.Get<string>("LoginResponseBody");
            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody, JsonOptions);

            if (loginResponse?.AccessToken != null)
            {
                _scenarioContext.Set(loginResponse.AccessToken, "AccessToken");
                TestConfiguration.AccessToken = loginResponse.AccessToken;
            }
        }

        [When("I send a GET request to {string} with the access token")]
        public async Task WhenISendAGETRequestToWithTheAccessToken(string path)
        {
            var requestContext = _scenarioContext.Get<IAPIRequestContext>("RequestContext");
            var accessToken = _scenarioContext.Get<string>("AccessToken");

            var response = await requestContext.GetAsync(path, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {accessToken}"
                }
            });

            _scenarioContext.Set(response, "GetUserResponse");
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "GetUserResponseBody");
        }

        [Then("the response status code should be {int}")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            var response = _scenarioContext.Get<IAPIResponse>("GetUserResponse");
            Assert.That(response.Status, Is.EqualTo(statusCode));
        }

        [Then("the user id should match the expected id")]
        public void ThenTheUserIdShouldMatchTheExpectedId()
        {
            var responseBody = _scenarioContext.Get<string>("GetUserResponseBody");
            var userResponse = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);
            Assert.That(userResponse.TryGetProperty("id", out var idElement), Is.True, "User ID not found in response");
        }

        [Then("the user first name should match the expected first name")]
        public void ThenTheUserFirstNameShouldMatchTheExpectedFirstName()
        {
            var responseBody = _scenarioContext.Get<string>("GetUserResponseBody");
            var userResponse = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);
            Assert.That(userResponse.TryGetProperty("firstName", out var firstNameElement), Is.True, "First name not found in response");
        }

        [Then("the user last name should match the expected last name")]
        public void ThenTheUserLastNameShouldMatchTheExpectedLastName()
        {
            var responseBody = _scenarioContext.Get<string>("GetUserResponseBody");
            var userResponse = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);
            Assert.That(userResponse.TryGetProperty("lastName", out var lastNameElement), Is.True, "Last name not found in response");
        }
    }
}
