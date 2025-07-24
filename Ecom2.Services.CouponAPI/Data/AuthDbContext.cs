using Ecom2.Services.CouponAPI.Models.AuthModel;
using Microsoft.EntityFrameworkCore;

namespace Ecom2.Services.CouponAPI.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

    }
}
