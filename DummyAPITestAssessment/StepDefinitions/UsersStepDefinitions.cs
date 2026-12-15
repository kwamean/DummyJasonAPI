using DummyAPITestAssessment.Helpers;
using DummyAPITestAssessment.ModelData;
using Reqnroll;
using System.Text.Json;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class UsersStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;
       
        [When("I send a GET request to {string}")]
        public async Task WhenISendAGETRequestTo(string path)
        {
            var apiHelper = _scenarioContext.Get<APIHelper>("APIHelper");
            var response = await apiHelper.GetAsync(path);

            _scenarioContext.Set(response, "LastResponse");
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LastResponseBody");
        }
     
        [Then("the response should contain total number of users with {string} hair Colour")]
        public async Task ThenTheResponseShouldContainTotalNumberOfUsersWithHairColour(string hairColor)
        {
            var responseBody = _scenarioContext.Get<string>("LastResponseBody");

            var response = JsonSerializer.Deserialize<UsersResponse>(responseBody);
            var users = response.Users ?? new List<User>();

            var matchingUsers = users
                .Where(u => string.Equals(u.Hair?.Color, hairColor, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine($"Users with {hairColor} hair: {matchingUsers.Count}");
        }

        [When("I send a new user POST {string} to {string}")]
        public async Task WhenISendANewUserPOSTTo(string payload, string path)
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
                var newUser = JsonSerializer.Deserialize<User>(jsonPayload);
                if (newUser == null)
                {
                    throw new InvalidOperationException($"Payload file '{payload}' is empty or invalid.");
                }
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Payload file '{payload}' contains invalid JSON: {ex.Message}", ex);
            }

            Console.WriteLine("Posting new user with the following payload:");
            Console.WriteLine(jsonPayload);
            Console.WriteLine();

            var response = await apiHelper.PostAsync(path, jsonPayload);

            _scenarioContext.Set(response, "LastResponse");

    
            var responseBody = await response.TextAsync();
            _scenarioContext.Set(responseBody, "LastResponseBody");
        }
    }
}