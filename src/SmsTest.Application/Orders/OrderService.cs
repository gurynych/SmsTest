using System.Globalization;
using SmsTest.Application.Common;
using SmsTest.Client;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;

namespace SmsTest.Application.Orders
{
    public sealed class OrderService : IOrderService
    {
        private const char PositionSeparator = ';';
        private const char CodeQuantitySeparator = ':';

        private readonly ISmsApiClient apiClient;

        public OrderService(ISmsApiClient apiClient)
        {
            this.apiClient = apiClient;
        }

        public Result<Order> CreateOrder(string input, IReadOnlyCollection<MenuItem> menuItems)
        {
            Result<IReadOnlyCollection<OrderPosition>> positions = ParsePositions(input, menuItems);
            if (positions.IsFailure)
            {
                return Result<Order>.Failure(positions.Errors);
            }

            Order order = Order.Create();
            foreach (OrderPosition position in positions.Value)
            {
                order.AddItem(position.MenuItemId, new Quantity(position.Quantity));
            }

            return order;
        }

        /// <exception cref="SmsApiException">Сервер вернул ошибку либо обмен не состоялся.</exception>
        public Task SendAsync(Order order, CancellationToken cancellationToken)
        {
            return apiClient.SendOrderAsync(order, cancellationToken);
        }

        private static Result<IReadOnlyCollection<OrderPosition>> ParsePositions(string input, IReadOnlyCollection<MenuItem> menuItems)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return Result<IReadOnlyCollection<OrderPosition>>.Failure("Введите хотя бы одну позицию в формате Код:Количество.");
            }

            string[] entries = input.Split(PositionSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            List<string> errors = new List<string>();
            List<OrderPosition> positions = new List<OrderPosition>();

            foreach (string entry in entries)
            {
                string[] parts = entry.Split(CodeQuantitySeparator, StringSplitOptions.TrimEntries);
                if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
                {
                    errors.Add($"Позиция \"{entry}\" не разобрана: ожидается формат Код:Количество.");
                    continue;
                }

                string article = parts[0];
                MenuItem? menuItem = menuItems.FirstOrDefault(item => string.Equals(item.Article, article, StringComparison.OrdinalIgnoreCase));

                if (menuItem is null)
                {
                    errors.Add($"Код {article} отсутствует в меню.");
                    continue;
                }

                if (positions.Any(position => position.MenuItemId == menuItem.Id))
                {
                    errors.Add($"Код {article} указан в заказе несколько раз.");
                    continue;
                }

                if (!TryParseQuantity(parts[1], out decimal quantity))
                {
                    errors.Add($"Количество \"{parts[1]}\" для кода {article} не является числом.");
                    continue;
                }

                if (quantity <= 0)
                {
                    errors.Add($"Количество для кода {article} должно быть больше нуля.");
                    continue;
                }

                positions.Add(new OrderPosition(menuItem.Id, quantity));
            }

            return errors.Count > 0
                ? Result<IReadOnlyCollection<OrderPosition>>.Failure(errors)
                : Result<IReadOnlyCollection<OrderPosition>>.Success(positions);
        }

        private static bool TryParseQuantity(string text, out decimal quantity)
        {
            return decimal.TryParse(
                text.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out quantity);
        }

        private sealed record OrderPosition(string MenuItemId, decimal Quantity);
    }
}
