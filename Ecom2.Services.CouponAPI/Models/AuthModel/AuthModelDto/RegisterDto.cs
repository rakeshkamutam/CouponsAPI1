namespace Ecom2.Services.CouponAPI.Models.AuthModel.AuthModelDto
{
    public class RegisterDto
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public bool IsGoogleAccount { get; set; }
    }

}
