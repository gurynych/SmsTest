using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using SmsTest.Client.Http.Contracts;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;

namespace SmsTest.Client.Http
{
    /// <summary>
    /// Обмен с SMS API по HTTP: один общий endpoint, Basic-аутентификация, команда передается в теле запроса.
    /// </summary>
    public sealed class HttpSmsApiClient : ISmsApiClient
    {
        private const string GetMenuCommand = "GetMenu";
        private const string SendOrderCommand = "SendOrder";
        private const string MediaType = "application/json";

        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient httpClient;
        private readonly string endpoint;
        private readonly AuthenticationHeaderValue authentication;

        /// <param name="httpClient">Клиент с заданным BaseAddress; временем его жизни управляет вызывающая сторона.</param>
        /// <param name="endpoint">Общий endpoint API относительно BaseAddress.</param>
        public HttpSmsApiClient(HttpClient httpClient, string endpoint, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                throw new ArgumentException("Endpoint не может быть пустым.", nameof(endpoint));
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Имя пользователя не может быть пустым.", nameof(username));
            }

            this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            this.endpoint = endpoint;
            authentication = new AuthenticationHeaderValue(
                "Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
        }

        /// <inheritdoc />
        /// <exception cref="SmsApiException">Сервер вернул ошибку либо обмен не состоялся.</exception>
        public async Task<IReadOnlyCollection<MenuItem>> GetMenuAsync(bool withPrice, CancellationToken cancellationToken)
        {
            ApiRequest<GetMenuParameters> request = new ApiRequest<GetMenuParameters>(GetMenuCommand, new GetMenuParameters(withPrice));

            GetMenuResponse response = await SendAsync<GetMenuResponse>(request, cancellationToken).ConfigureAwait(false);
            SmsApiResponse.EnsureSuccess(response.Success, response.ErrorMessage);

            MenuItemPayload[] payloads = response.Data?.MenuItems ?? Array.Empty<MenuItemPayload>();
            return payloads.Select(ToDomain).ToArray();
        }

        /// <inheritdoc />
        /// <exception cref="SmsApiException">Сервер вернул ошибку либо обмен не состоялся.</exception>
        public async Task SendOrderAsync(Order order, CancellationToken cancellationToken)
        {
            ApiRequest<SendOrderParameters> request =
                new ApiRequest<SendOrderParameters>(SendOrderCommand, ToParameters(order));

            ApiResponse response = await SendAsync<ApiResponse>(request, cancellationToken).ConfigureAwait(false);
            SmsApiResponse.EnsureSuccess(response.Success, response.ErrorMessage);
        }

        private async Task<TResponse> SendAsync<TResponse>(object request, CancellationToken cancellationToken)
        {
            try
            {
                string json = JsonSerializer.Serialize(request, request.GetType(), SerializerOptions);

                using HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(json, Encoding.UTF8, MediaType)
                };
                httpRequest.Headers.Authorization = authentication;

                using HttpResponseMessage httpResponse = await httpClient
                    .SendAsync(httpRequest, cancellationToken)
                    .ConfigureAwait(false);
                httpResponse.EnsureSuccessStatusCode();

                string body = await httpResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                return JsonSerializer.Deserialize<TResponse>(body, SerializerOptions)
                       ?? throw new SmsApiException("Сервер вернул пустое тело ответа.");
            }
            catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new SmsApiException("SMS API не ответил за отведенное время.", ex);
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                throw new SmsApiException("Не удалось выполнить запрос к SMS API.", ex);
            }
        }

        private static MenuItem ToDomain(MenuItemPayload payload)
        {
            return new MenuItem(
                payload.Id,
                payload.Article,
                payload.Name,
                payload.Price,
                payload.IsWeighted,
                payload.FullPath,
                payload.Barcodes);
        }

        private static SendOrderParameters ToParameters(Order order)
        {
            OrderItemPayload[] items = order.Items
                .Select(item => new OrderItemPayload(
                    item.MenuItemId,
                    item.Quantity.Value.ToString(CultureInfo.InvariantCulture)))
                .ToArray();

            return new SendOrderParameters(order.Id.ToString("D").ToUpperInvariant(), items);
        }
    }
}
