using SmsTest.Domain.Common;

namespace SmsTest.Domain.Orders
{
    public sealed class Order
    {
        private readonly List<OrderItem> items = new List<OrderItem>();

        public Guid Id { get; }

        public IReadOnlyCollection<OrderItem> Items { get; init; }

        private Order(Guid id)
        {
            Id = id;
            Items = items.AsReadOnly();
        }

        public static Order Create()
        {
            return new Order(Guid.NewGuid());
        }

        /// <exception cref="DomainException">Код пустой или позиция с таким кодом уже добавлена.</exception>
        public void AddItem(string menuItemId, Quantity quantity)
        {
            if (string.IsNullOrWhiteSpace(menuItemId))
            {
                throw new DomainException("Код блюда обязателен.");
            }

            if (items.Any(item => item.MenuItemId == menuItemId))
            {
                throw new DomainException($"Позиция с кодом {menuItemId} уже добавлена в заказ.");
            }

            items.Add(new OrderItem(menuItemId, quantity));
        }
    }
}
