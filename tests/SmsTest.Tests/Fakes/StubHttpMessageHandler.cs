using System.Net;
using System.Text;

namespace SmsTest.Tests.Fakes
{
    internal sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly string responseBody;

        public string? RequestBody { get; private set; }

        public string? AuthorizationHeader { get; private set; }

        public StubHttpMessageHandler(string responseBody)
        {
            this.responseBody = responseBody;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            AuthorizationHeader = request.Headers.Authorization?.ToString();
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            };
        }
    }
}
