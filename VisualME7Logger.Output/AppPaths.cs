using System;
using System.IO;

namespace VisualME7Logger.Output
{
    public static class AppPaths
    {
        public const string AppName = "VisualME7Logger";
        public const string SettingsFileName = "VisualME7Logger.cfg.xml";

        public static string InstallDir { get; private set; }
        public static string LoggerHome { get; set; }
        public static string SettingsDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName); } }
        public static string SettingsFile { get { return Path.Combine(SettingsDir, SettingsFileName); } }
        public static string DocumentsDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), AppName); } }
        public static string LogsDir { get { return Path.Combine(DocumentsDir, "logs"); } }
        public static string EcusDir { get { return Path.Combine(DocumentsDir, "ecus"); } }
        public static string ImagesDir { get { return Path.Combine(DocumentsDir, "images"); } }
        public static string DefsDir { get { return Path.Combine(DocumentsDir, "defs"); } }
        public static string SuggestedLoggerHome { get { return Path.Combine(DocumentsDir, "me7-logger"); } }
        public static string LocalDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppName); } }
        public static string OutputDumpFile { get { return Path.Combine(LocalDir, "VisualME7LoggerOutput.txt"); } }
        public static string SeedDir { get { return Path.Combine(InstallDir ?? string.Empty, "seed"); } }
        public static string ChecksumTool { get { return Path.Combine(InstallDir ?? string.Empty, "ME7Check.exe"); } }
        public static string EEPromTool { get { return Path.Combine(InstallDir ?? string.Empty, "me7_95040.exe"); } }

        public static void Initialize(string[] args)
        {
            InstallDir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Directory.CreateDirectory(SettingsDir);
            Directory.CreateDirectory(LocalDir);
            Directory.CreateDirectory(LogsDir);
            Directory.CreateDirectory(EcusDir);
            Directory.CreateDirectory(ImagesDir);
            Directory.CreateDirectory(DefsDir);
            MigrateLegacySettings();
            SeedIfEmpty(DefsDir, "defs");
            SeedIfEmpty(EcusDir, "ecus");
            SeedIfEmpty(ImagesDir, "images");
            SeedIfEmpty(LogsDir, "logs");
            if (args != null && args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            {
                LoggerHome = Path.GetFullPath(args[0]);
            }
        }

        public static void EnsureDefaultLoggerHome()
        {
            if (!string.IsNullOrWhiteSpace(LoggerHome))
            {
                return;
            }
            LoggerHome = FindDefaultLoggerHome();
        }

        static string FindDefaultLoggerHome()
        {
            if (LoggerTools.Resolve(SuggestedLoggerHome).IsReady)
            {
                return SuggestedLoggerHome;
            }
            string dir = InstallDir;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(dir); i++)
            {
                string sibling = Path.GetFullPath(Path.Combine(dir, "..", "me7-logger", "build"));
                if (LoggerTools.Resolve(sibling).IsReady)
                {
                    return sibling;
                }
                dir = Path.GetDirectoryName(dir);
            }
            return null;
        }

        static void MigrateLegacySettings()
        {
            if (File.Exists(SettingsFile))
            {
                return;
            }
            string legacy = Path.Combine(InstallDir, SettingsFileName);
            if (File.Exists(legacy))
            {
                File.Copy(legacy, SettingsFile, false);
            }
        }

        static void SeedIfEmpty(string dest, string name)
        {
            string source = Path.Combine(SeedDir, name);
            if (!Directory.Exists(source))
            {
                return;
            }
            if (Directory.Exists(dest) && Directory.GetFileSystemEntries(dest).Length > 0)
            {
                return;
            }
            Directory.CreateDirectory(dest);
            foreach (string file in Directory.GetFiles(source))
            {
                File.Copy(file, Path.Combine(dest, Path.GetFileName(file)), false);
            }
        }
    }
}
