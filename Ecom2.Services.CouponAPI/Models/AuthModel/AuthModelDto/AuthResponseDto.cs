namespace Ecom2.Services.CouponAPI.Models.AuthModel.AuthModelDto
{
    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public string Token { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string UserName { get; set; } = null!;
    }

}
