using Ecom2.Services.CouponAPI.Models.ChatModel;

namespace Ecom2.Services.CouponAPI.Models.AuthModel
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
