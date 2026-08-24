namespace SmsTest.Client
{
    /// <summary>
    /// Ошибка обращения к SMS API: сервер вернул Success = false либо обмен не состоялся
    /// (сеть, таймаут, HTTP-код, некорректное тело ответа).
    /// Причина сбоя обмена — в <see cref="Exception.InnerException"/>.
    /// </summary>
    public class SmsApiException : Exception
    {
        public SmsApiException(string message) : base(message)
        {
        }

        public SmsApiException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
