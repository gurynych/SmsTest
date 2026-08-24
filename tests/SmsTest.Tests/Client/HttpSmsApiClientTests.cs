using SmsTest.Client;
using SmsTest.Client.Http;
using SmsTest.Domain.Menu;
using SmsTest.Tests.Fakes;

namespace SmsTest.Tests.Client
{
    [TestClass]
    public class HttpSmsApiClientTests
    {
        private const string MenuResponse = """
                                            {
                                              "Command": "GetMenu",
                                              "Success": true,
                                              "ErrorMessage": "",
                                              "Data": {
                                                "MenuItems": [
                                                  {
                                                    "Id": "5979224",
                                                    "Article": "A1004292",
                                                    "Name": "Каша гречневая",
                                                    "Price": 50,
                                                    "IsWeighted": false,
                                                    "FullPath": "ПРОИЗВОДСТВО\\Гарниры",
                                                    "Barcodes": [
                                                      "57890975627974236429"
                                                    ]
                                                  },
                                                  {
                                                    "Id": "9084246",
                                                    "Article": "A1004293",
                                                    "Name": "Конфеты Коровка",
                                                    "Price": 300,
                                                    "IsWeighted": true,
                                                    "FullPath": "ДЕСЕРТЫ\\Развес",
                                                    "Barcodes": []
                                                  }
                                                ]
                                              }
                                            }
                                            """;

        private const string ErrorResponse = """
                                             {
                                               "Command": "GetMenu",
                                               "Success": false,
                                               "ErrorMessage": "Меню недоступно."
                                             }
                                             """;

        private const string SendOrderResponse = """
                                                 {
                                                   "Command": "SendOrder",
                                                   "Success": true,
                                                   "ErrorMessage": ""
                                                 }
                                                 """;

        [TestMethod]
        public async Task GetMenuAsync_ParseMenu()
        {
            StubHttpMessageHandler handler = new StubHttpMessageHandler(MenuResponse);

            IReadOnlyCollection<MenuItem> menuItems = await CreateClient(handler).GetMenuAsync(true, CancellationToken.None);

            Assert.AreEqual(2, menuItems.Count);

            MenuItem first = menuItems.First();
            Assert.AreEqual("5979224", first.Id);
            Assert.AreEqual("A1004292", first.Article);
            Assert.AreEqual("Каша гречневая", first.Name);
            Assert.AreEqual(50m, first.Price);
            Assert.IsFalse(first.IsWeighted);
            Assert.AreEqual("ПРОИЗВОДСТВО\\Гарниры", first.FullPath);
            Assert.AreEqual("57890975627974236429", first.Barcodes.Single());

            Assert.AreEqual(0, menuItems.Last().Barcodes.Length);
        }

        [TestMethod]
        public async Task GetMenuAsync_SendRequestInSpecifiedFormat()
        {
            StubHttpMessageHandler handler = new StubHttpMessageHandler(MenuResponse);

            await CreateClient(handler).GetMenuAsync(true, CancellationToken.None);

            Assert.AreEqual("""{"Command":"GetMenu","CommandParameters":{"WithPrice":true}}""", handler.RequestBody);
            Assert.AreEqual("Basic dXNlcjpwYXNz", handler.AuthorizationHeader);
        }

        [TestMethod]
        public async Task GetMenuAsync_Throw_ServerReturnedError()
        {
            StubHttpMessageHandler handler = new StubHttpMessageHandler(ErrorResponse);

            SmsApiException exception = await Assert.ThrowsAsync<SmsApiException>(
                () => CreateClient(handler).GetMenuAsync(true, CancellationToken.None));

            Assert.AreEqual("Меню недоступно.", exception.Message);
        }

        [TestMethod]
        public async Task GetMenuAsync_Throw_RequestTimedOut()
        {
            HttpClient httpClient = new HttpClient(new TimeoutHttpMessageHandler())
            {
                BaseAddress = new Uri("https://sms.com/api/")
            };
            HttpSmsApiClient client = new HttpSmsApiClient(httpClient, "api/command", "user", "pass");

            SmsApiException exception = await Assert.ThrowsAsync<SmsApiException>(
                () => client.GetMenuAsync(true, CancellationToken.None));

            Assert.IsInstanceOfType(exception.InnerException, typeof(TaskCanceledException));
        }

        private sealed class TimeoutHttpMessageHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                throw new TaskCanceledException(string.Empty, new TimeoutException());
            }
        }

        private static HttpSmsApiClient CreateClient(StubHttpMessageHandler handler)
        {
            HttpClient httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://sms.com/api/")
            };

            return new HttpSmsApiClient(httpClient, "api/command", "user", "pass");
        }
    }
}
