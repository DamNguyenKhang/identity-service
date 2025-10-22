using Microsoft.EntityFrameworkCore;

namespace identity_service.Entities
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
        public DbSet<User> Users { get; set; }

    }
}
