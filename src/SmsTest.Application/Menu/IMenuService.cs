using SmsTest.Domain.Menu;

namespace SmsTest.Application.Menu
{
    public interface IMenuService
    {
        /// <summary>
        /// Получает меню и сохраняет его в БД.
        /// </summary>
        Task<IReadOnlyCollection<MenuItem>> RefreshAsync(CancellationToken cancellationToken);
    }
}
