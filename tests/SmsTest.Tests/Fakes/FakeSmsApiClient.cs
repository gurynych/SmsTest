using SmsTest.Client;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;

namespace SmsTest.Tests.Fakes
{
    internal sealed class FakeSmsApiClient : ISmsApiClient
    {
        public Task<IReadOnlyCollection<MenuItem>> GetMenuAsync(bool withPrice, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<MenuItem>>(Array.Empty<MenuItem>());
        }

        public Task SendOrderAsync(Order order, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
