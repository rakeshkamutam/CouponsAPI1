using Ecom2.Services.CouponAPI.Data;
using Ecom2.Services.CouponAPI.Models.ChatModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecom2.Services.CouponAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public ChatController(ChatDbContext context)
        {
            _context = context;
        }

        // ✅ GET: Get all messages between two users
        [HttpGet("history")]
        public async Task<IActionResult> GetChatHistory(int fromUserId, int toUserId)
        {
            var messages = await _context.ChatMessages
                .Where(m =>
                    (m.FromUserId == fromUserId && m.ToUserId == toUserId) ||
                    (m.FromUserId == toUserId && m.ToUserId == fromUserId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            return Ok(messages);
        }

        // 🟡 (Optional) POST: Send message via REST (if not using SignalR fully)
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessage message)
        {
            message.SentAt = DateTime.UtcNow;
            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(message);
        }
    }

}
