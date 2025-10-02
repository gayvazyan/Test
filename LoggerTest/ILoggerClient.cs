using Microsoft.Extensions.Logging;

namespace LoggerTest
{
    public class ILoggerClient
    {
        private readonly ILogger<ILoggerClient> _logger;

        public ILoggerClient(ILogger<ILoggerClient> logger)
        {
            ArgumentNullException.ThrowIfNull(logger);

            _logger = logger;
        }

        public void TestLogger()
        {
            for (int i = 0; i < 169200; i++)
            {
                _logger.Log(i % 2 == 0 ? LogLevel.Information : LogLevel.Error, "{@logModel}", i);
            }
        }

    }
}
