namespace SafeBoda.Blazor.Models
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public LoginData Data { get; set; }
    }

    public class LoginData
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}