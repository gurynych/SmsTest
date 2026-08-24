namespace SmsTest.Client.Http.Contracts
{
    internal sealed record SendOrderParameters(string OrderId, IReadOnlyCollection<OrderItemPayload> MenuItems);
}
