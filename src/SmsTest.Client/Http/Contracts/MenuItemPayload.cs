namespace SmsTest.Client.Http.Contracts
{
    internal sealed record MenuItemPayload(
        string Id,
        string Article,
        string Name,
        decimal Price,
        bool IsWeighted,
        string FullPath,
        string[]? Barcodes);
}
