using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Configuration;
using Serilog;
using SmsTest.WpfApp.Services;
using SmsTest.WpfApp.ViewModels;

namespace SmsTest.WpfApp
{
    public partial class App : Application
    {
        private const string LogFileName = "test-sms-wpf-app-.log";
        private const string VariablesSectionName = "EnvironmentVariables";

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Log.Logger = CreateLogger();
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string[] names = configuration.GetSection(VariablesSectionName).Get<string[]>() ?? Array.Empty<string>();
            if (names.Length == 0)
            {
                string message = $"В appsettings.json не задан ни один элемент секции {VariablesSectionName}.";
                Log.Error("{Message}", message);
                ShowError(message);
                Shutdown(1);
                return;
            }

            EnvironmentVariableStore variableStore = new EnvironmentVariableStore(Log.Logger);
            CommentStore commentStore = new CommentStore(Log.Logger);

            MainWindow window = new MainWindow
            {
                DataContext = new MainViewModel(names, variableStore, commentStore)
            };
            window.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.CloseAndFlush();
            base.OnExit(e);
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Error(e.Exception, "Необработанная ошибка интерфейса.");
            ShowError(e.Exception.Message);
            e.Handled = true;
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private static ILogger CreateLogger()
        {
            return new LoggerConfiguration()
                .WriteTo.File(
                    Path.Combine(AppContext.BaseDirectory, "logs", LogFileName),
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }
    }
}
