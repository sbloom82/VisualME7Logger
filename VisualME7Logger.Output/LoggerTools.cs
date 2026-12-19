using System.IO;

namespace VisualME7Logger.Output
{
    public enum LoggerKind
    {
        Missing,
        Classic,
        Modern
    }

    public sealed class LoggerTools
    {
        public LoggerKind Kind { get; private set; }
        public string Home { get; private set; }
        public string LoggerExe { get; private set; }
        public string InfoExe { get; private set; }
        public string WorkingDirectory { get; private set; }
        public string Error { get; private set; }

        public bool IsReady { get { return Kind != LoggerKind.Missing; } }

        public static LoggerTools Resolve(string home)
        {
            LoggerTools tools = new LoggerTools { Home = home, Kind = LoggerKind.Missing };
            if (string.IsNullOrWhiteSpace(home) || !Directory.Exists(home))
            {
                tools.Error = "Set the logger folder to the unpacked me7-logger directory.";
                return tools;
            }

            string classicLogger = Existing(Path.Combine(home, "bin", "ME7Logger.exe"));
            string classicInfo = Existing(Path.Combine(home, "bin", "ME7Info.exe"));
            string dropInLogger = FirstExisting(
                Path.Combine(home, "bin", "me7logger.exe"),
                Path.Combine(home, "bin", "ME7Logger.exe"));
            string modernLogger = FirstExisting(
                Path.Combine(home, "me7logger.exe"),
                Path.Combine(home, "build", "me7logger.exe"));
            string modernInfo = FirstExisting(
                Path.Combine(home, "me7info.exe"),
                Path.Combine(home, "build", "me7info.exe"),
                Path.Combine(home, "bin", "me7info.exe"));

            bool classicLayout = Directory.Exists(Path.Combine(home, "defs")) || classicInfo != null;
            if (classicLogger != null && classicLayout)
            {
                tools.Kind = LoggerKind.Classic;
                tools.LoggerExe = classicLogger;
                tools.InfoExe = classicInfo;
                tools.WorkingDirectory = home;
                return tools;
            }

            string logger = FirstExisting(modernLogger, dropInLogger);
            if (logger != null)
            {
                tools.Kind = LoggerKind.Modern;
                tools.LoggerExe = logger;
                tools.InfoExe = FirstExisting(modernInfo, classicInfo);
                tools.WorkingDirectory = AppPaths.DocumentsDir;
                return tools;
            }

            tools.Error = "No me7logger.exe or ME7Logger.exe found under " + home;
            return tools;
        }

        static string Existing(string path)
        {
            return File.Exists(path) ? path : null;
        }

        static string FirstExisting(params string[] paths)
        {
            foreach (string path in paths)
            {
                string found = Existing(path);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }
    }
}
