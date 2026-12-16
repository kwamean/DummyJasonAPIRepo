using Microsoft.Playwright;
using Reqnroll;

namespace DummyAPITestAssessment.StepDefinitions
{
    [Binding]
    public class CommonStepDefinitions(ScenarioContext scenarioContext)
    {
        private readonly ScenarioContext _scenarioContext = scenarioContext;

        [Then("the response status code should be {int}")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.That(_scenarioContext.ContainsKey("LastResponse"),
        "No response stored. Send a request before checking the status.");

            var response = _scenarioContext.Get<IAPIResponse>("LastResponse");

            Assert.That(response.Status, Is.EqualTo(statusCode),
                $"Expected status {statusCode} but was {response.Status}");
        }
    }
}