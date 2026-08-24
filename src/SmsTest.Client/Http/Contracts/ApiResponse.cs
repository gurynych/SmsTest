namespace SmsTest.Client.Http.Contracts
{
    internal record ApiResponse
    {
        public bool Success { get; init; }

        public string? ErrorMessage { get; init; }
    }
}
