using SmsTest.WpfApp.Services;

namespace SmsTest.WpfApp.ViewModels
{
    public sealed class MainViewModel
    {
        public IReadOnlyCollection<EnvironmentVariableViewModel> Variables { get; }

        public MainViewModel(IReadOnlyCollection<string> names, EnvironmentVariableStore variableStore, CommentStore commentStore)
        {
            Variables = names
                .Select(name => new EnvironmentVariableViewModel(name, variableStore, commentStore))
                .ToArray();
        }
    }
}
