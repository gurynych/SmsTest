using System.Globalization;
using Serilog;
using SmsTest.Application.Common;
using SmsTest.Application.Menu;
using SmsTest.Application.Orders;
using SmsTest.Client;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;

namespace SmsTest.ConsoleApp
{
    public sealed class ConsoleWorkflow
    {
        private const int Success = 0;
        private const int Failure = 1;

        private readonly IMenuService menuService;
        private readonly IOrderService orderService;
        private readonly ILogger logger;

        public ConsoleWorkflow(IMenuService menuService, IOrderService orderService, ILogger logger)
        {
            this.menuService = menuService;
            this.orderService = orderService;
            this.logger = logger;
        }

        /// <returns>Код возврата процесса: 0 — заказ принят сервером, 1 — сценарий прерван.</returns>
        public async Task<int> RunAsync(CancellationToken cancellationToken)
        {
            IReadOnlyCollection<MenuItem> menuItems;
            try
            {
                menuItems = await menuService.RefreshAsync(cancellationToken);
            }
            catch (SmsApiException ex)
            {
                logger.Error("{Message}", ex.Message);
                return Failure;
            }

            if (menuItems.Count == 0)
            {
                logger.Warning("Сервер вернул пустое меню, оформить заказ невозможно.");
                return Failure;
            }

            PrintMenu(menuItems);

            Order? order = ReadOrder(menuItems);
            if (order is null)
            {
                logger.Warning("Ввод прерван, заказ не отправлен.");
                return Failure;
            }

            try
            {
                await orderService.SendAsync(order, cancellationToken);
            }
            catch (SmsApiException ex)
            {
                logger.Error("{Message}", ex.Message);
                return Failure;
            }

            logger.Information("УСПЕХ");
            return Success;
        }

        private void PrintMenu(IReadOnlyCollection<MenuItem> menuItems)
        {
            logger.Information("Меню ({Count} поз.):", menuItems.Count);

            foreach (MenuItem menuItem in menuItems)
            {
                logger.Information(
                    "{Name} – {Article} – {Price}",
                    menuItem.Name,
                    menuItem.Article,
                    menuItem.Price.ToString("0.00", CultureInfo.CurrentCulture));
            }
        }

        private Order? ReadOrder(IReadOnlyCollection<MenuItem> menuItems)
        {
            while (true)
            {
                logger.Information("Введите позиции заказа в формате Код1:Количество1;Код2:Количество2");

                string? input = Console.ReadLine();
                if (input is null)
                {
                    return null;
                }

                logger.Debug("Ввод пользователя: {Input}", input);

                Result<Order> result = orderService.CreateOrder(input, menuItems);
                if (result.IsSuccess)
                {
                    return result.Value;
                }

                foreach (string error in result.Errors)
                {
                    logger.Warning("{Error}", error);
                }
            }
        }
    }
}
