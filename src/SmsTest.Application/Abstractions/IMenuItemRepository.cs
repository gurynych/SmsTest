using SmsTest.Domain.Menu;

namespace SmsTest.Application.Abstractions
{
    public interface IMenuItemRepository
    {
        /// <summary>
        /// Замещает сохраненное меню полученным.
        /// </summary>
        Task ReplaceAllAsync(IReadOnlyCollection<MenuItem> menuItems, CancellationToken cancellationToken);
    }
}
