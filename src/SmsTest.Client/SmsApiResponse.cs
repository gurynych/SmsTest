namespace SmsTest.Client
{
    internal static class SmsApiResponse
    {
        public static void EnsureSuccess(bool success, string? errorMessage)
        {
            if (success)
            {
                return;
            }

            throw new SmsApiException(string.IsNullOrWhiteSpace(errorMessage)
                ? "SMS API вернул ошибку без описания."
                : errorMessage);
        }
    }
}
