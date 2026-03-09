using NLog;
using NLog.Config;
using NLog.Targets;

namespace SharedKernel.Logging;

public static class NLogFactory
{

    public static Logger CreateLogger(string serviceName)
    {
        var config = new LoggingConfiguration();

        var consoleTarget = new ColoredConsoleTarget("console")
        {
            Layout = "${longdate} | ${level:uppercase=true:padding=-5} | ${logger} | ${message} ${exception:format=tostring}"
        };

        var fileTarget = new FileTarget("file")
        {
            FileName = $"logs/{serviceName}/${{shortdate}}.log",
            Layout = "${longdate} | ${level:uppercase=true:padding=-5} | ${logger} | ${message} ${exception:format=tostring}",
            ArchiveEvery = FileArchivePeriod.Day,
            MaxArchiveFiles = 30,
            ConcurrentWrites = true
        };

        config.AddTarget(consoleTarget);
        config.AddTarget(fileTarget);

        config.AddRule(LogLevel.Debug, LogLevel.Fatal, consoleTarget);
        config.AddRule(LogLevel.Info, LogLevel.Fatal, fileTarget);

        LogManager.Configuration = config;

        return LogManager.GetLogger(serviceName);
    }
}
