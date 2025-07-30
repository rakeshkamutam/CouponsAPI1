using Ecom2.Services.CouponAPI.Helpers;
using Ecom2.Services.CouponAPI.Models.AuthModel;
using Ecom2.Services.CouponAPI.Models.AuthModel.AuthModelDto;
using Ecom2.Services.CouponAPI.Services.AuthService;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecom2.Services.CouponAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (result == null)
                return BadRequest("User with this email already exists.");
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result == null)
                return Unauthorized("Invalid email or password.");
            return Ok(result);
        }

        [HttpPost("login/google")]
        public async Task<IActionResult> LoginWithGoogle([FromBody] string idToken)
        {
            try
            {
                // Validate Google ID token
                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken);

                // Check if the user already exists
                var existingUser = await _authService.FindByEmailAsync(payload.Email);
                if (existingUser == null)
                {
                    // Register new Google user
                    var registerDto = new RegisterDto
                    {
                        Email = payload.Email,
                        UserName = payload.Email,
                        Gender = "NotSet",
                        Password = Guid.NewGuid().ToString(), // Random password since Google handles auth
                        IsGoogleAccount = true // Optional: add flag in your DB model
                    };

                    var newUser = await _authService.RegisterAsync(registerDto);
                    if (newUser == null)
                        return BadRequest("Unable to register Google user.");

                    return Ok(newUser);
                }

                // Generate JWT for the existing user
                var token = JwtTokenHelper.GenerateToken(existingUser, _configuration);
                var response = new AuthResponseDto
                {
                    Token = token,
                    Email = existingUser.Email,
                    UserName = existingUser.UserName
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Unauthorized($"Google token validation failed: {ex.Message}");
            }
        }

    }

}
