using System.Collections.Generic;
using System.Threading.Tasks;
using SafeBoda.Core;

public interface IAuthService
{
    // Task<bool> RegisterUserAsync(RegisterDto model);
    // Task<(bool success, string message)> RegisterUserAsync(RegisterDto model);
    Task<(bool success, string message, User? user)> RegisterUserAsync(User newUser, string password);
    // Task<User?> LoginUserAsync();
    Task<List<User>> GetAllUsersAsync();
}