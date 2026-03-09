using NLog;

namespace SharedKernel.Logging;


public class NLogAppLogger : IAppLogger
{
    private readonly Logger _logger;

    public NLogAppLogger(string serviceName)
    {
        _logger = NLogFactory.CreateLogger(serviceName);
    }

    public void Info(string message)    => _logger.Info(message);
    public void Warning(string message) => _logger.Warn(message);
    public void Debug(string message)   => _logger.Debug(message);

    public void Error(string message, Exception? ex = null)
    {
        if (ex is null)
            _logger.Error(message);
        else
            _logger.Error(ex, message);
    }
}
