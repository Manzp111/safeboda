using Microsoft.AspNetCore.Identity;
using SafeBoda.Core;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeBoda.Infrastructure
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AuthService(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

 

        public async Task<(bool success, string message, User? user)> RegisterUserAsync(User newUser, string password)
        {
       

            var result = await _userManager.CreateAsync(newUser, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Registration failed: {errors}", null);
            }

           
            // await _userManager.AddToRoleAsync(user, model.Role); 
            return (true, "User registered successfully", newUser);
        }



        //  Login metod User
     


        //  Get list of users users
        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = _userManager.Users.ToList();

 

            return await Task.FromResult(users);
        }
    }
}
