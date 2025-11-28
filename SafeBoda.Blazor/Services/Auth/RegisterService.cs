using System.Net.Http.Json;
using SafeBoda.Blazor.Models;
using System.Text.Json;
using ApiServices;

public class RegisterService : IRegisterService
{
    private readonly HttpClient _http;

    public RegisterService(HttpClient http)
    {
        _http = http;
    }

    public async Task<(bool Success, Dictionary<string,string[]> Errors)> Register(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/Auth/register", request);

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        // Read validation errors from JSON
        var content = await response.Content.ReadAsStringAsync();
        var errorResponse = JsonSerializer.Deserialize<ValidationErrorResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return (false, errorResponse?.Errors);
    }
}

public class ValidationErrorResponse
{
    public Dictionary<string, string[]> Errors { get; set; }
}