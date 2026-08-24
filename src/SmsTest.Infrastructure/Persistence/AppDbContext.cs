using Microsoft.EntityFrameworkCore;
using SmsTest.Domain.Menu;

namespace SmsTest.Infrastructure.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
