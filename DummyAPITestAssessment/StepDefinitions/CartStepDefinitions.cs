using DummyAPITestAssessment.Helpers;
using DummyAPITestAssessment.ModelData;
using Reqnroll;
using System.Text.Json;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class CartStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        [When("I add the products from {string} using {string}")]
        public async Task WhenIAddTheProductsFromUsing(string payload, string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");

            // Resolve the payload file from the test output folder
            var payloadPath = Path.Combine(AppContext.BaseDirectory, "TestData", payload);

            if (!File.Exists(payloadPath))
            {
                throw new FileNotFoundException($"Payload file not found: {payloadPath}");
            }

            var jsonPayload = await File.ReadAllTextAsync(payloadPath);

            // Optional: validate that the file is well-formed JSON and matches the User shape
            try
            {
                var newProduct = JsonSerializer.Deserialize<Products>(jsonPayload);
                if (newProduct == null)
                {
                    throw new InvalidOperationException($"Payload file '{payload}' is empty or invalid.");
                }
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Payload file '{payload}' contains invalid JSON: {ex.Message}", ex);
            }

            Console.WriteLine("Posting new product with the following payload:");
            Console.WriteLine(jsonPayload);
            Console.WriteLine();

            var response = await apiHelper.PostAsync(path, jsonPayload);

            //Store the response and response body in the scenario context for later assertions
            _scenarioContext.Set(response, "LastResponse");
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LastResponseBody");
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
