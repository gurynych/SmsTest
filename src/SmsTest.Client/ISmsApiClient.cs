using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;

namespace SmsTest.Client
{
    public interface ISmsApiClient
    {
        /// <summary>
        /// Запрашивает меню и возвращает список блюд.
        /// </summary>
        /// <param name="withPrice">Запрашивать ли цены.</param>
        Task<IReadOnlyCollection<MenuItem>> GetMenuAsync(bool withPrice, CancellationToken cancellationToken);

        /// <summary>
        /// Отправляет заказ.
        /// </summary>
        Task SendOrderAsync(Order order, CancellationToken cancellationToken);
    }
}
