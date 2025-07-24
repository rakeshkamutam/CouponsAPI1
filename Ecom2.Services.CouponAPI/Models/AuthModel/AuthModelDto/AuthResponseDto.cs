namespace Ecom2.Services.CouponAPI.Models.AuthModel.AuthModelDto
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string UserName { get; set; } = null!;
    }

}
