using Grpc.Net.Client;
using SmsTest.Client;
using SmsTest.Client.Grpc;
using SmsTest.Client.Http;
using SmsTest.ConsoleApp.Options;
using SmsTestService = Sms.Test.SmsTestService;

namespace SmsTest.ConsoleApp
{
    /// <summary>
    /// Выбирает реализацию <see cref="ISmsApiClient"/> по конфигурации и владеет транспортным ресурсом.
    /// </summary>
    internal sealed class SmsApiClientScope : IDisposable
    {
        private readonly IDisposable transport;

        public ISmsApiClient Client { get; }

        private SmsApiClientScope(ISmsApiClient client, IDisposable transport)
        {
            Client = client;
            this.transport = transport;
        }

        /// <exception cref="InvalidOperationException">Не заданы обязательные параметры выбранного транспорта.</exception>
        public static SmsApiClientScope Create(SmsApiOptions options)
        {
            return options.Transport == SmsApiTransport.Http
                ? CreateHttp(options.Http)
                : CreateGrpc(options.Grpc);
        }

        public void Dispose()
        {
            transport.Dispose();
        }

        private static SmsApiClientScope CreateHttp(HttpTransportOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.BaseAddress))
            {
                throw new InvalidOperationException($"Не задан {SmsApiOptions.SectionName}:Http:BaseAddress.");
            }

            HttpClient httpClient = new HttpClient { BaseAddress = new Uri(options.BaseAddress) };
            HttpSmsApiClient client = new HttpSmsApiClient(httpClient, options.Endpoint, options.Username, options.Password);

            return new SmsApiClientScope(client, httpClient);
        }

        private static SmsApiClientScope CreateGrpc(GrpcTransportOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.Address))
            {
                throw new InvalidOperationException($"Не задан {SmsApiOptions.SectionName}:Grpc:Address.");
            }

            GrpcChannel channel = GrpcChannel.ForAddress(options.Address);
            GrpcSmsApiClient client = new GrpcSmsApiClient(new SmsTestService.SmsTestServiceClient(channel));

            return new SmsApiClientScope(client, channel);
        }
    }
}
