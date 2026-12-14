using DummyAPITestAssessment.Helpers;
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
        public void ThenTheResponseShouldHaveSkipAndLimit(int p0, int p1)
        {
            throw new PendingStepException();
        }

        [Then("the product at position {int} should have id {int}, title {string} and price <expected price>")]
        public void ThenTheProductAtPositionShouldHaveIdTitleAndPriceExpectedPrice(int p0, int p1, string p2)
        {
            throw new PendingStepException();
        }


    }
}
