using NLog;
using NLog.Config;
using NLog.Targets;

namespace eCommerceTDD_Approach
{
    public class NLogConfig
    {
        public static void ConfigureNLog()
        {
            // Create and configure NLog configuration object
            LoggingConfiguration config = new LoggingConfiguration();

            // Create and configure log targets
            FileTarget fileTarget = new FileTarget()
            {
                FileName = "E:/Udemy-Courses/Selenium C#/Assignment/eCommerceTDD_Approach/Logs/log.txt", // Specify the log file name and path
                Layout = "${longdate} ${level} ${message} ${exception:format=ToString}" // Specify the log output format
            };

            // Add log targets to the configuration
            config.AddTarget("file", fileTarget);

            // Create and configure logging rules
            LoggingRule rule = new LoggingRule("*", LogLevel.Debug, fileTarget); // Specify log level and log target for the rule

            // Add logging rules to the configuration
            config.LoggingRules.Add(rule);

            // Activate the NLog configuration
            LogManager.Configuration = config;
        }
    }
}
