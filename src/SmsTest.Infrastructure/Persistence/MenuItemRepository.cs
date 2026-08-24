using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SmsTest.Application.Abstractions;
using SmsTest.Domain.Menu;

namespace SmsTest.Infrastructure.Persistence
{
    public sealed class MenuItemRepository : IMenuItemRepository
    {
        private readonly AppDbContext context;

        public MenuItemRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task ReplaceAllAsync(IReadOnlyCollection<MenuItem> menuItems, CancellationToken cancellationToken)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            await context.MenuItems.ExecuteDeleteAsync(cancellationToken);
            context.MenuItems.AddRange(menuItems);
            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
    }
}
