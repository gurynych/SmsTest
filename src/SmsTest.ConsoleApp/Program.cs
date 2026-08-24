using System.Text;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using SmsTest.Application.Menu;
using SmsTest.Application.Orders;
using SmsTest.ConsoleApp.Options;
using SmsTest.Infrastructure.Persistence;

namespace SmsTest.ConsoleApp
{
    public static class Program
    {
        private const string LogFileName = "test-sms-console-app-.log";

        public static async Task<int> Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            Log.Logger = CreateLogger();

            using CancellationTokenSource cancellation = new CancellationTokenSource();
            Console.CancelKeyPress += (_, eventArgs) =>
            {
                eventArgs.Cancel = true;
                cancellation.Cancel();
            };

            try
            {
                return await RunAsync(configuration, cancellation.Token);
            }
            catch (OperationCanceledException)
            {
                Log.Warning("Работа прервана пользователем.");
                return 1;
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Приложение завершилось с необработанной ошибкой.");
                return 1;
            }
            finally
            {
                await Log.CloseAndFlushAsync();
            }
        }

        private static async Task<int> RunAsync(IConfiguration configuration, CancellationToken cancellationToken)
        {
            SmsApiOptions options = configuration.GetSection(SmsApiOptions.SectionName).Get<SmsApiOptions>()
                                    ?? throw new InvalidOperationException($"Не задана секция конфигурации {SmsApiOptions.SectionName}.");

            await using AppDbContext context = AppDbContextFactory.Create(configuration);
            await context.Database.EnsureCreatedAsync(cancellationToken);
            Log.Information("БД и таблица меню готовы к работе.");

            using SmsApiClientScope scope = SmsApiClientScope.Create(options);

            MenuService menuService = new MenuService(scope.Client, new MenuItemRepository(context));
            OrderService orderService = new OrderService(scope.Client);
            ConsoleWorkflow workflow = new ConsoleWorkflow(menuService, orderService, Log.Logger);

            return await workflow.RunAsync(cancellationToken);
        }

        private static ILogger CreateLogger()
        {
            return new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    outputTemplate: "{Message:lj}{NewLine}{Exception}")
                .WriteTo.File(
                    Path.Combine(AppContext.BaseDirectory, "logs", LogFileName),
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }
    }
}
