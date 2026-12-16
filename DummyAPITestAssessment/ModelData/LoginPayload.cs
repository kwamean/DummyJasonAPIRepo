namespace DummyAPITestAssessment.ModelData
{
    public class LoginPayload
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required int ExpiresInMins { get; set; }
    }
}
