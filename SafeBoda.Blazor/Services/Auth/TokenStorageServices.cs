using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace ApiServices
{
  
    public class TokenStorageService : ITokenStorageService
    {
        private readonly IJSRuntime _js;

        public TokenStorageService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SaveTokens(string accessToken, string refreshToken)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", "accessToken", accessToken);
            await _js.InvokeVoidAsync("localStorage.setItem", "refreshToken", refreshToken);
        }

        public async Task<string> GetAccessToken()
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", "accessToken");
        }

        public async Task<string> GetRefreshToken()
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", "refreshToken");
        }

        public async Task ClearTokens()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "accessToken");
            await _js.InvokeVoidAsync("localStorage.removeItem", "refreshToken");
        }
    }
}