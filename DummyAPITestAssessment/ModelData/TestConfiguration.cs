using DummyAPITestAssessment.Helpers;

namespace DummyAPITestAssessment.ModelData
{
    internal static class TestConfiguration
    {
        public static string BaseUrl { get; set; } = string.Empty;
        public static string AccessToken { get; set; } = string.Empty;
        public static string RefreshToken { get; set; } = string.Empty;

        static TestConfiguration()
        {
            var api = ConfigReader.GetSection<ApiSettings>("ApiSettings");
            BaseUrl = api.BaseUrl;
        }
    }
}
