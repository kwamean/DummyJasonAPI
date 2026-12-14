using DummyAPITestAssessment.Helpers;
using Microsoft.Playwright;
using Reqnroll;
using System.Text.Json;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class ProductsStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        [When("I send a GET request to product endpoint {string}")]
        public async Task WhenISendAGETRequestToProductEndpoint(string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
            var response = await apiHelper.GetAsync(path);

            _scenarioContext.Set(response, "LastResponse");
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LastResponseBody");
        }


        [Then("the response should contain a product titled {string}")]
        public async Task ThenTheResponseShouldContainAProductTitled(string mobilePhone)
        {   
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);

            Assert.That(json.TryGetProperty("products", out JsonElement products),
                "'products' property missing in response");
            Assert.That(products.GetArrayLength(), Is.GreaterThan(0),
                $"No products returned for '{mobilePhone}'");

            var titles = products.EnumerateArray()
                .Select(p => p.GetProperty("title").GetString())
                .ToList();

            Assert.That(titles.Any(t => t != null && t.Contains(mobilePhone, StringComparison.OrdinalIgnoreCase)),
                $"Product '{mobilePhone}' not found. Titles returned: {string.Join(", ", titles)}");
        }

        [Then("the price of {string} should be {double}")]
        public void ThenThePriceOfShouldBe(string mobilePhone, double phonePrice)
        {
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);

            var productResponse = json.GetProperty("products")[0];
            var actualPrice = productResponse.GetProperty("price").GetDouble();

            Assert.That(actualPrice, Is.EqualTo(phonePrice).Within(0.01),
                $"Price of '{mobilePhone}' expected {phonePrice} but was {actualPrice}");
            // Additional assertion to ensure the price is greater than 0
            Assert.That(actualPrice, Is.GreaterThan(0),
                $"Price of '{mobilePhone}' should be positive");// This assertion ensures that the price is a positive value
        }

        [Then("the response should have skip {int} and limit {int}")]
        public void ThenTheResponseShouldHaveSkipAndLimit(int expectedSkip, int expectedLimit)
        {
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);

            Assert.That(json.GetProperty("skip").GetInt32(), Is.EqualTo(expectedSkip), "Unexpected 'skip' value");
            Assert.That(json.GetProperty("limit").GetInt32(), Is.EqualTo(expectedLimit), "Unexpected 'limit' value");
        }

        [Then("the product at position {int} should have id {int}, title {string} and price {double}")]
        public void ThenTheProductAtPositionShouldHaveIdTitleAndPriceExpectedPrice(int position, int expectedId, string expectedTitle, double expectedPrice)
        {
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);

            var product = json.GetProperty("products")[position - 1];

            Assert.Multiple(() =>
            {
                Assert.That(product.GetProperty("id").GetInt32(), Is.EqualTo(expectedId), "Product id does not match");
                Assert.That(product.GetProperty("title").GetString(), Is.EqualTo(expectedTitle), "Product title does not match");
                Assert.That(product.GetProperty("price").GetDouble(), Is.EqualTo(expectedPrice).Within(0.01), "Product price does not match");
            });
        }

        [When("I send a PUT request to {string} with title {string}")]
        public async Task WhenISendAPUTRequestWithTitle(string path, string newTitle)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
            var response = await apiHelper.PutAsync(path, new { title = newTitle });

            _scenarioContext.Set(response, "LastResponse");
            _scenarioContext.Set(await response.TextAsync(), "LastResponseBody");
        }

        [Then("the response should have id {int} and title {string}")]
        public void ThenTheResponseShouldHaveIdAndTitle(int expectedId, string expectedTitle)
        {
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");
            var json = JsonSerializer.Deserialize<JsonElement>(responseBody, JsonOptions);

            Assert.Multiple(() =>
            {
                Assert.That(json.GetProperty("id").GetInt32(), Is.EqualTo(expectedId), "Product id does not match");
                Assert.That(json.GetProperty("title").GetString(), Is.EqualTo(expectedTitle), "Title was not updated");
            });
        }
    }
}
