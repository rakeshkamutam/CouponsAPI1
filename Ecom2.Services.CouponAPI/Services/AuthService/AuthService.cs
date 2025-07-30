using Ecom2.Services.CouponAPI.Data;
using Ecom2.Services.CouponAPI.Helpers;
using Ecom2.Services.CouponAPI.Models.AuthModel.AuthModelDto;
using Ecom2.Services.CouponAPI.Models.AuthModel;
using Microsoft.EntityFrameworkCore;

namespace Ecom2.Services.CouponAPI.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly AuthDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AuthDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return null;

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                Gender = dto.Gender,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = JwtTokenHelper.GenerateToken(user, _config),
                Email = user.Email,
                UserName = user.UserName
            };
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return new AuthResponseDto
            {
                UserId = user.Id,
                Token = JwtTokenHelper.GenerateToken(user, _config),
                Email = user.Email,
                UserName = user.UserName
            };
        }

        public async Task<User?> FindByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
    }

}
