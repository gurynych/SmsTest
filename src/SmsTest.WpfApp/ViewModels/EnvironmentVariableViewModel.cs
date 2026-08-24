using SmsTest.WpfApp.Services;

namespace SmsTest.WpfApp.ViewModels
{
    /// <summary>
    /// Строка таблицы: имя переменной, ее значение и комментарий пользователя.
    /// </summary>
    public sealed class EnvironmentVariableViewModel : ObservableObject
    {
        private readonly EnvironmentVariableStore variableStore;
        private readonly CommentStore commentStore;

        private string value;
        private string comment;

        public string Name { get; }

        public string Value
        {
            get => value;
            set
            {
                if (SetProperty(ref this.value, value ?? string.Empty))
                {
                    variableStore.Write(Name, this.value);
                }
            }
        }

        public string Comment
        {
            get => comment;
            set
            {
                if (SetProperty(ref comment, value ?? string.Empty))
                {
                    commentStore.Write(Name, comment);
                }
            }
        }

        public EnvironmentVariableViewModel(string name, EnvironmentVariableStore variableStore, CommentStore commentStore)
        {
            this.variableStore = variableStore;
            this.commentStore = commentStore;

            Name = name;
            value = variableStore.Read(name);
            comment = commentStore.Read(name);
        }
    }
}
