using System.Net.Http.Json;
using SafeBoda.Blazor.Models;

namespace ApiServices
{
    public interface ILoginService
    {
        Task<LoginResponse> Login(LoginRequest request);
    }

    public class LoginService : ILoginService
    {
        private readonly HttpClient _http;

        public LoginService(HttpClient http)
        {
            _http = http;
        }

        public async Task<LoginResponse> Login(LoginRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/login", request);
            return await response.Content.ReadFromJsonAsync<LoginResponse>();
        }
    }
}