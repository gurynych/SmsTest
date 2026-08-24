namespace SmsTest.Domain.Orders
{
    /// <summary>
    /// Позиция заказа. Создается только через <see cref="Order.AddItem"/>.
    /// </summary>
    public sealed class OrderItem
    {
        public string MenuItemId { get; }

        public Quantity Quantity { get; }

        internal OrderItem(string menuItemId, Quantity quantity)
        {
            MenuItemId = menuItemId;
            Quantity = quantity;
        }
    }
}
