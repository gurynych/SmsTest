using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace SmsTest.Infrastructure.Persistence
{
    public static class AppDbContextFactory
    {
        public const string DefaultConnectionName = "DefaultConnection";

        /// <exception cref="InvalidOperationException">Строка подключения не задана.</exception>
        public static AppDbContext Create(IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString(DefaultConnectionName);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException($"Не задана строка подключения ConnectionStrings:{DefaultConnectionName}.");
            }

            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            return new AppDbContext(options);
        }
    }
}
