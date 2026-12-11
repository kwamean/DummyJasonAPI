using DummyAPITestAssessment.Helper;
using Reqnroll;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class AuthenticationStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;

        [Given("Given Dummy API is running")]
        public void GivenGivenDummyAPIIsRunning()
        {
            Assert.That(_scenarioContext.TryGetValue<APIHelper>("APIHelper", out _), Is.True, "The API request helper was not created by the scenario hook.");

            _scenarioContext.Set(true, "IsDummyAPIRunning");
        }

    }
}
