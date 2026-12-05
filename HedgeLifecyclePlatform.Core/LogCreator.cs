using log4net;
using log4net.Layout;
using log4net.Appender;
using log4net.Repository.Hierarchy;

namespace HedgeLifecyclePlatform.Core
{
    public static class LogCreator
    {
        public static ILog GetLogger(Type type)
        {
            var logger = LogManager.GetLogger(type);
            var filePathSetting = $"logs/HedgeLifecyclePlatform{DateTime.Today.ToString("yyyyMMdd")}.log";
            var maxFileSizeMbParsed = 10;
            var maxRollBackups = 5;
            var minimumLevel = "INFO";

            var filePath = Path.IsPathRooted(filePathSetting)
                ? filePathSetting 
                : Path.Combine(AppContext.BaseDirectory, filePathSetting);
            
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory)) 
            {
                Directory.CreateDirectory(directory);
            }

            var layout = new PatternLayout("%date %-5level %logger - %message%newline");
            layout.ActivateOptions();

            var appender = new RollingFileAppender
            {
                File = filePath,
                AppendToFile = true,
                RollingStyle = RollingFileAppender.RollingMode.Size,
                MaximumFileSize = $"{maxFileSizeMbParsed}MB",
                MaxSizeRollBackups = maxRollBackups,
                StaticLogFileName = true,
                Layout = layout,
                LockingModel = new FileAppender.MinimalLock()
            };
            appender.ActivateOptions();

            var consoleAppender = new ConsoleAppender
            {
                Layout = layout,
            };
            consoleAppender.ActivateOptions();

            var hierarchy = (Hierarchy)LogManager.GetRepository();
            hierarchy.Root.RemoveAllAppenders();
            hierarchy.Root.AddAppender(appender);
            hierarchy.Root.AddAppender(consoleAppender);
            hierarchy.Root.Level = hierarchy.LevelMap[minimumLevel] ?? log4net.Core.Level.Info;
            hierarchy.Configured = true;

            return logger;
        }
    }
}
