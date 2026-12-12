using DummyAPITestAssessment.Helpers;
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
        public void WhenISendANewUserPOSTTo(string payload, string path)
        {
            
        }

    }
}