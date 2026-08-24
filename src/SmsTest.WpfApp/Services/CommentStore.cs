using System.IO;
using System.Text.Json;
using Serilog;

namespace SmsTest.WpfApp.Services
{
    /// <summary>
    /// Комментарии к переменным. Хранятся отдельным JSON-файлом в профиле пользователя, а не в среде.
    /// </summary>
    public sealed class CommentStore
    {
        private const string FileName = "comments.json";

        private readonly string filePath;
        private readonly Dictionary<string, string> comments;
        private readonly ILogger logger;

        public CommentStore(ILogger logger)
        {
            this.logger = logger;

            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmsTest.WpfApp");
            Directory.CreateDirectory(directory);

            filePath = Path.Combine(directory, FileName);
            comments = Load();
        }

        public string Read(string name)
        {
            return comments.TryGetValue(name, out string? comment) ? comment : string.Empty;
        }

        public void Write(string name, string comment)
        {
            comments[name] = comment;

            try
            {
                File.WriteAllText(filePath, JsonSerializer.Serialize(comments));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.Error(ex, "Не удалось сохранить комментарий к переменной {Name} в {FilePath}.", name, filePath);
            }
        }

        private Dictionary<string, string> Load()
        {
            if (!File.Exists(filePath))
            {
                return new Dictionary<string, string>();
            }

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(filePath))
                       ?? new Dictionary<string, string>();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                logger.Error(ex, "Не удалось прочитать комментарии из {FilePath}.", filePath);
                return new Dictionary<string, string>();
            }
        }
    }
}
