using DummyAPITestAssessment.Helpers;
using Microsoft.Playwright;
using Reqnroll;
using System.Text.Json;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class CartStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        [When("I add five products to a cart {string}")]
        public async Task WhenIAddFiveProductsToACart(string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
    
            var response = await apiHelper.PostAsync(path, new
            {
                userId = 1,
                products = new[]
            {
                new { id = 1, quantity = 1 },
                new { id = 2, quantity = 1 },
                new { id = 3, quantity = 1 },
                new { id = 4, quantity = 1 },
                new { id = 5, quantity = 1 }
            }
            }); 
                
               // Capture the response
            _scenarioContext.Set(response, "LoginResponse");          // Store it in the context
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LoginResponseBody");
        }

        [Then("the response status should be {int}")]
        public void ThenTheResponseStatusShouldBe(int statusCode)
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

        [Then("the response array {string} should contain {int} items")]
        public async Task ThenTheResponseArrayShouldContainItems(string arrayPath, int expectedCount)
        {
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);

            Assert.That(json.TryGetProperty(arrayPath, out JsonElement array), $"'{arrayPath}' not found in response");

            Assert.That(array.GetArrayLength(), Is.EqualTo(expectedCount),
                $"Expected {expectedCount} items in '{arrayPath}' but found {array.GetArrayLength()}");
        }

        [When("I send a DELETE request to {string}")]
        public async Task WhenISendADELETERequestTo(string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
            var response = await apiHelper.DeleteAsync(path);

            _scenarioContext.Set(response, "LastResponse");
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LastResponseBody");
        }


    }
}
