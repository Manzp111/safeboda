
namespace ApiServices;
using SafeBoda.Blazor.Models;

public interface IRegisterService
{
    Task<(bool Success, Dictionary<string,string[]> Errors)> Register(RegisterRequest request);
}
