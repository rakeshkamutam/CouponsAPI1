using Ecom2.Services.CouponAPI.Models.AuthModel;

namespace Ecom2.Services.CouponAPI.Models.ChatModel
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int FromUserId { get; set; }
        public int ToUserId { get; set; }

        public string Message { get; set; }
        public DateTime SentAt { get; set; }
    }

}

