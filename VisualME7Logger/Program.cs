using System;
using System.Windows.Forms;
using VisualME7Logger.Output;

namespace VisualME7Logger
{
    static class Program
    {
        public static bool DebugOutput;

        [STAThread]
        static void Main(string[] args)
        {
            AppPaths.Initialize(args);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SettingsForm());
        }
    }
}
