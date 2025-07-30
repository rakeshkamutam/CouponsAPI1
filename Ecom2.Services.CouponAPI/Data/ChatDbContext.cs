using Ecom2.Services.CouponAPI.Models.AuthModel;
using Ecom2.Services.CouponAPI.Models.ChatModel;
using Microsoft.EntityFrameworkCore;

namespace Ecom2.Services.CouponAPI.Data
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options)
            : base(options) { }

        public DbSet<ChatMessage> ChatMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Message).IsRequired();
                entity.Property(e => e.SentAt).IsRequired();
            });
        }
    }


}
