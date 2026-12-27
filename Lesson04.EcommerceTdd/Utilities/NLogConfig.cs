using NLog;
using NLog.Config;
using NLog.Targets;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

/// <summary>
/// Shows how to configure NLog in code instead of nlog.config.
/// The tests use nlog.config (NLog loads it automatically from the output folder);
/// this class is kept as a learning example of the code-first alternative.
/// </summary>
public static class NLogConfig
{
    public static void ConfigureNLog()
    {
        var config = new LoggingConfiguration();

        var fileTarget = new FileTarget("file")
        {
            // ${basedir} is the test output folder, so this works on any machine.
            FileName = "${basedir}/Logs/log.txt",
            Layout = "${longdate} ${level} ${message} ${exception:format=ToString}",
        };

        config.AddRule(LogLevel.Debug, LogLevel.Fatal, fileTarget);
        LogManager.Configuration = config;
    }
}
