using SmsTest.Application.Abstractions;
using SmsTest.Client;
using SmsTest.Domain.Menu;

namespace SmsTest.Application.Menu
{
    public sealed class MenuService : IMenuService
    {
        private const bool WithPrice = true;

        private readonly ISmsApiClient apiClient;
        private readonly IMenuItemRepository repository;

        public MenuService(ISmsApiClient apiClient, IMenuItemRepository repository)
        {
            this.apiClient = apiClient;
            this.repository = repository;
        }

        /// <inheritdoc/>
        /// <exception cref="SmsApiException">Сервер вернул ошибку либо обмен не состоялся.</exception>
        public async Task<IReadOnlyCollection<MenuItem>> RefreshAsync(CancellationToken cancellationToken)
        {
            IReadOnlyCollection<MenuItem> menuItems = await apiClient.GetMenuAsync(WithPrice, cancellationToken);
            await repository.ReplaceAllAsync(menuItems, cancellationToken);

            return menuItems;
        }
    }
}
