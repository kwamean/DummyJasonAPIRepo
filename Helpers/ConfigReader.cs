using Microsoft.Extensions.Configuration;

namespace DummyAPITestAssessment.Helpers
{
    public static class ConfigReader
    {
        private static readonly IConfiguration _config = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile("TestData/UserLogin.json", optional: false, reloadOnChange: true)
        .Build();

        public static T GetSection<T>(string sectionName)
        {
            return _config.GetSection(sectionName).Get<T>()
                ?? throw new InvalidOperationException($"Configuration section '{sectionName}' is missing or could not be bound to {typeof(T).Name}.");
        }
    }
}