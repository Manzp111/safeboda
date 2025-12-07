using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SafeBoda.Core;
using SafeBoda.Authenticationkey;

namespace SafeBoda.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly JwtGenerator _jwtGenerator;
        private readonly SignInManager<User> _signInManager;

        public AuthController(
            IAuthService authService,
            JwtGenerator jwtGenerator,
            IConfiguration configuration,
            UserManager<User> userManager,
            SignInManager<User> signInManager
            )
        {
            _authService = authService;
            _jwtGenerator = jwtGenerator;
            _configuration = configuration;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var newUser = new User
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FirstName = model.FirstName,
                LastName = model.LastName
            };
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message, user) = await _authService.RegisterUserAsync(newUser, model.Password);

            if (!success)
                return BadRequest(new { success = false, message });

            // Assign default role
            // await _userManager.AddToRoleAsync(user);

         
            return Ok(new
            {
                success = true,
                message = "User registered successfully",
               
                
            });
        }

        // POST: api/auth/login
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user == null)
                return BadRequest(new { success = false, message = "Email doesn't exist" });

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if(!result.Succeeded)
                return BadRequest(new { success = false, message = "Incorrect password" });

            // Map User to UserResponseDto
            var userDto = new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName!,
                LastName = user.LastName!
            };

            // Generate tokens
            var (accessToken, refreshToken) = await _jwtGenerator.GenerateTokensAsync(userDto, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "");

            return Ok(new
            {
                success = true,
                message="login success",
                data = new
                {
                    accessToken,
                    refreshToken = refreshToken.Token
                }
            });
        }


        // GET: api/auth/users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _authService.GetAllUsersAsync();
            return Ok(new
            {
                success = true,
                message = "All users retrieved successfully",
                data = new
                {
                    numberOfUsers = users.Count,
                    users = users
                }
            });
        }
    }
}
