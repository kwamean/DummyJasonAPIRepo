# DummyJasonAPI
- An API Test Assignment
- API test automation for DummyJSON using C#, Playwright for .NET* (API testing), NUnit and Gherkin/BDD feature files.
- url: https://dummyjson.com

The tests cover the following features:
- Authentication
- Products
- Carts
- User

## Prerequiste
- Visual Studio 2022 or latest
- Regnroll
- .Net SDK
- Playwright
- NUnit

## Installation
Playwright pwsh bin/Debug/net8.0/playwright.ps1 install

## Execution/ Test Runs
### bash
- dotnet test

### From an IDE
- Visual Studio: Test, then Test Explorer, then Run All Tests (or right-click a test)

## Development decisions and directions
- The project uses Playwright for .NET for API testing, which is a modern and efficient approach.
- The project uses NUnit as the testing framework, which is widely used and well-supported.
- BDD-style feature files are used for test scenarios, which improves readability and collaboration.
- The project uses a configuration file (`appsettings.json`) to manage API settings, which allows for easy updates and environment management.
- Hook methods are used to set up and tear down test contexts, which ensures a clean state for each test.
- ScenarioContext is used to share data between steps, which allows for better test organization and reusability.
- TestData/UserLogin.json is used to store test data, which allows for easy updates and management of test data.
- Parsing JSON responses is done using System.Text.Json, which is a modern and efficient approach.
- Price calculations and assertions are done using decimal types, which ensures accuracy and avoids floating-point errors.
- The project uses a modular approach, with separate classes for API helpers, configuration readers, and step definitions, which improves maintainability and scalability.


## Next steps for development:
- Schema validation for API responses to ensure they meet expected formats and structures.
- Mask sensitive data in logs and reports to protect sensitive information.
- Specific error handling for different HTTP status codes to provide more informative feedback.
- Data seeding for test scenarios to ensure consistent and reliable test data.
- Test coverage for edge cases and negative scenarios to ensure robustness of the API.
- Test Data Management: Implement a strategy for managing test data, including creation, cleanup, and isolation of test data to avoid conflicts and ensure test reliability.
- Locally save sensitive data in MS APPDATA or other secure storage to avoid exposing sensitive information in code or configuration files.
- CI/CD Integration: Integrate the test suite into a CI/CD pipeline to automate test execution and reporting, ensuring that tests are run consistently and reliably as part of the development process.
- Test Reporting and Analytics: Implement a reporting and analytics solution to provide insights into test execution, including pass/fail rates, test coverage, and trends over time. This can help identify areas for improvement and optimize the testing process.

## Notes
- The DummyJSON API is a public mock service. Responses and data can change.
- Please be aware that DummyJSON is a stateless mock API. Write operations, including POST, PUT, PATCH and DELETE requests, are simulated and are not permanently saved to a database.
- Do not commit real credentials. Keep real secrets out of `appsettings.json` and `TestData/UserLogin.json`.
- Postman or other API testing tools can be used to verify the API endpoints and responses before running the automated tests.
- Responsible use of AI for Debugging errors and code generation. Please review and validate any AI-generated code or suggestions for accuracy and security.