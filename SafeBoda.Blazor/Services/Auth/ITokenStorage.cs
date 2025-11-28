namespace ApiServices;
public interface ITokenStorageService
{
    Task SaveTokens(string accessToken, string refreshToken);
    Task<string> GetAccessToken();
    Task<string> GetRefreshToken();
    Task ClearTokens();
}