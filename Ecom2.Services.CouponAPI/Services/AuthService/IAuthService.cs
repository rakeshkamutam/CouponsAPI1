using Ecom2.Services.CouponAPI.Models.AuthModel;
using Ecom2.Services.CouponAPI.Models.AuthModel.AuthModelDto;

namespace Ecom2.Services.CouponAPI.Services.AuthService
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<User?> FindByEmailAsync(string email);
    }

}
