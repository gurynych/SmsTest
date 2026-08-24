namespace SmsTest.ConsoleApp.Options
{
    public sealed class SmsApiOptions
    {
        public const string SectionName = "SmsApi";

        public SmsApiTransport Transport { get; set; }

        public HttpTransportOptions Http { get; set; } = new HttpTransportOptions();

        public GrpcTransportOptions Grpc { get; set; } = new GrpcTransportOptions();
    }
}
