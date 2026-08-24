using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;
using GrpcGetMenuResponse = Sms.Test.GetMenuResponse;
using GrpcMenuItem = Sms.Test.MenuItem;
using GrpcOrder = Sms.Test.Order;
using GrpcOrderItem = Sms.Test.OrderItem;
using GrpcSendOrderResponse = Sms.Test.SendOrderResponse;
using SmsTestService = Sms.Test.SmsTestService;

namespace SmsTest.Client.Grpc
{
    /// <summary>
    /// Обмен с SMS API по gRPC (без авторизации). Контракт — Protos/smstest.proto.
    /// </summary>
    public sealed class GrpcSmsApiClient : ISmsApiClient
    {
        private readonly SmsTestService.SmsTestServiceClient client;

        public GrpcSmsApiClient(SmsTestService.SmsTestServiceClient client)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
        }

        /// <inheritdoc />
        /// <exception cref="SmsApiException">Сервер вернул ошибку либо обмен не состоялся.</exception>
        public async Task<IReadOnlyCollection<MenuItem>> GetMenuAsync(bool withPrice, CancellationToken cancellationToken)
        {
            GrpcGetMenuResponse response = await CallAsync(
                () => client.GetMenuAsync(new BoolValue { Value = withPrice }, cancellationToken: cancellationToken))
                .ConfigureAwait(false);

            SmsApiResponse.EnsureSuccess(response.Success, response.ErrorMessage);

            return response.MenuItems.Select(ToDomain).ToArray();
        }

        /// <inheritdoc />
        /// <exception cref="SmsApiException">Сервер вернул ошибку либо обмен не состоялся.</exception>
        public async Task SendOrderAsync(Order order, CancellationToken cancellationToken)
        {
            GrpcSendOrderResponse response = await CallAsync(
                () => client.SendOrderAsync(ToGrpc(order), cancellationToken: cancellationToken))
                .ConfigureAwait(false);

            SmsApiResponse.EnsureSuccess(response.Success, response.ErrorMessage);
        }

        private static async Task<TResponse> CallAsync<TResponse>(Func<AsyncUnaryCall<TResponse>> call)
        {
            try
            {
                using AsyncUnaryCall<TResponse> unaryCall = call();
                return await unaryCall.ResponseAsync.ConfigureAwait(false);
            }
            catch (RpcException ex)
            {
                throw new SmsApiException("Не удалось выполнить gRPC-вызов к SMS API.", ex);
            }
        }

        private static MenuItem ToDomain(GrpcMenuItem menuItem)
        {
            return new MenuItem(
                menuItem.Id,
                menuItem.Article,
                menuItem.Name,
                (decimal)menuItem.Price,
                menuItem.IsWeighted,
                menuItem.FullPath,
                menuItem.Barcodes);
        }

        private static GrpcOrder ToGrpc(Order order)
        {
            GrpcOrder grpcOrder = new GrpcOrder { Id = order.Id.ToString("D").ToUpperInvariant() };

            grpcOrder.OrderItems.AddRange(order.Items.Select(item => new GrpcOrderItem
            {
                Id = item.MenuItemId,
                Quantity = (double)item.Quantity.Value
            }));

            return grpcOrder;
        }
    }
}
