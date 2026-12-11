using Microsoft.Playwright;
using Reqnroll;

namespace DummyAPITestAssessment.Hooks
{
    [Binding]
    public sealed class APIHooks
    {
        private readonly ScenarioContext _scenarioContext;

        public APIHooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }


        [BeforeScenario("@tag1")]
        public async Task BeforeScenarioWithTag()
        {
            var playwright = await Playwright.CreateAsync();
            var requestContext = await playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = TestConfiguration.BaseUrl,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    ["Accept"] = "application/json"
                }
            });

            _scenarioContext.Set(playwright, "Playwright");
            _scenarioContext.Set(requestContext, "RequestContext");
            _scenarioContext.Set(new APIHelper(requestContext), "APIHelper");
        }

        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            // Example of ordering the execution of hooks
            // See https://go.reqnroll.net/doc-hooks#hook-execution-order

            //TODO: implement logic that has to run before executing each scenario
        }

        [AfterScenario]
        public async Task AfterScenario()
        {

            if (_scenarioContext.TryGetValue<IAPIRequestContext>("RequestContext", out var requestContext))
            {
                await requestContext.DisposeAsync();
            }

            if (_scenarioContext.TryGetValue<IPlaywright>("Playwright", out var playwright))
            {
                playwright.Dispose();
            }
            //TODO: implement logic that has to run after executing each scenario
        }
    }
}