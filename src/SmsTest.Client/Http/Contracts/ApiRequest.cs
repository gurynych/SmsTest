namespace SmsTest.Client.Http.Contracts
{
    internal sealed record ApiRequest<TParameters>(string Command, TParameters CommandParameters);
}
