using DummyAPITestAssessment.Helpers;
using DummyAPITestAssessment.ModelData;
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

        [When("I add the products from {string} using {string}")]
        public async Task WhenIAddTheProductsFromUsing(string payloadFile, string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
            var payloads = LoadPayloads(payloadFile);

            var addedProducts = new List<JsonElement>();
            IAPIResponse? response = null;
            string? responseBody = null;

            foreach (var payload in payloads)
            {
                response = await apiHelper.PostAsync(path, payload);
                responseBody = await response.TextAsync();
                addedProducts.Add(JsonSerializer.Deserialize<JsonElement>(responseBody));
            }

            _scenarioContext.Set(response, "LastResponse");
            _scenarioContext.Set(responseBody, "LastResponseBody");
            _scenarioContext.Set(addedProducts, "AddedProducts");   // the line the Then steps need
        }

        [Then("a total of {int} products should have been added")]
        public void ThenATotalOfProductsShouldHaveBeenAdded(int expectedCount)
        {
            Assert.That(_scenarioContext.ContainsKey("AddedProducts"),
       "No added products stored. Use the step 'I add the products from \"<file>\" using \"<path>\"' first.");

            var addedProducts = _scenarioContext.Get<List<JsonElement>>("AddedProducts");

            Assert.That(addedProducts.Count, Is.EqualTo(expectedCount),
                $"Expected {expectedCount} products to be added but {addedProducts.Count} were added"); ;
        }

        [Then("the total discount percentage should match the payload file {string}")]
        public void ThenTheTotalDiscountPercentageShouldMatchThePayloadFile(string payload)
        {
            var payloads = LoadPayloads(payload);
            var expectedTotal = payloads.Sum(p => p.GetProperty("discountPercentage").GetDouble());

            var added = _scenarioContext.Get<List<JsonElement>>("AddedProducts");
            var actualTotal = added.Sum(p => p.GetProperty("discountPercentage").GetDouble());

            Assert.That(actualTotal, Is.EqualTo(expectedTotal).Within(0.01),
                $"Total discount percentage expected {expectedTotal} but was {actualTotal}");
            Console.WriteLine($"Total discount percentage expected {expectedTotal} and was {actualTotal}");
        }
        private static List<JsonElement> LoadPayloads(string fileName, string arrayProperty = "products")
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
            var root = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(filePath));

            if (root.ValueKind == JsonValueKind.Array)
                return root.EnumerateArray().ToList();

            if (root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty(arrayProperty, out var array) &&
                array.ValueKind == JsonValueKind.Array)
                return array.EnumerateArray().ToList();

            throw new InvalidOperationException(
                $"'{fileName}' must be a JSON array or an object with a '{arrayProperty}' array.");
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