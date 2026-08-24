using SmsTest.Application.Common;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;

namespace SmsTest.Application.Orders
{
    public interface IOrderService
    {
        /// <summary>
        /// Разбирает строку вида "Код1:Количество1;Код2:Количество2", сверяет коды с меню
        /// и собирает заказ. При некорректном вводе возвращает все найденные ошибки разом.
        /// </summary>
        Result<Order> CreateOrder(string input, IReadOnlyCollection<MenuItem> menuItems);

        Task SendAsync(Order order, CancellationToken cancellationToken);
    }
}
