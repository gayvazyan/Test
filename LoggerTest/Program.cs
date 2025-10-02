using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LoggerTest
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Set up Dependency Injection
            var serviceProvider = new ServiceCollection()
                .AddLogging(config =>
                {
                    // Configure logging to the console
                    config.AddConsole();
                    config.SetMinimumLevel(LogLevel.Information); // Set the minimum logging level
                })
                .AddTransient<ILoggerClient>() // Register ILoggerClient as a service
                .BuildServiceProvider();

            // Resolve ILoggerClient
            var loggerClient = serviceProvider.GetRequiredService<ILoggerClient>();

            // Call the TestLogger method
            loggerClient.TestLogger();
        }
    }
}
