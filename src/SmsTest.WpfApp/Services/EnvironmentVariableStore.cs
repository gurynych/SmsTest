using Serilog;

namespace SmsTest.WpfApp.Services
{
    /// <summary>
    /// Чтение и запись переменных среды пользователя.
    /// Уровень User выбран потому, что такие переменные видны другим процессам и
    /// переживают перезапуск ОС, но не требуют прав администратора.
    /// </summary>
    public sealed class EnvironmentVariableStore
    {
        private const EnvironmentVariableTarget Target = EnvironmentVariableTarget.User;
        private const string DefaultValue = "";

        private readonly ILogger logger;

        public EnvironmentVariableStore(ILogger logger)
        {
            this.logger = logger;
        }

        public string Read(string name)
        {
            string? value = Environment.GetEnvironmentVariable(name, Target);
            if (value is not null)
            {
                return value;
            }

            logger.Information("Переменная {Name} не найдена, подставлено значение по умолчанию.", name);
            return DefaultValue;
        }

        public void Write(string name, string value)
        {
            string? previous = Environment.GetEnvironmentVariable(name, Target);
            Environment.SetEnvironmentVariable(name, value, Target);

            logger.Information(
                "Переменная {Name} изменена: {Previous} -> {Value}",
                name,
                previous ?? "<отсутствовала>",
                value);
        }
    }
}
