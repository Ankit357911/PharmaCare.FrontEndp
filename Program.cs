using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmaCare
{
    internal static class Program
    {
        private static bool _errorShown;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
            {
                LogUnhandledException("UI", e.Exception);
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                LogUnhandledException("APP", ex ?? new Exception("Unknown unhandled exception"));
            };
            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                LogUnhandledException("TASK", e.Exception);
                e.SetObserved();
            };
            Application.Run(new loader());
        }

        private static void LogUnhandledException(string source, Exception ex)
        {
            try
            {
                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "unhandled.log");
                File.AppendAllText(logPath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{source}] {ex}{Environment.NewLine}{Environment.NewLine}");

                if (_errorShown)
                    return;

                _errorShown = true;
                MessageBox.Show(
                    $"An unexpected error occurred. Details were written to:\n{logPath}",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch
            {
            }
        }
    }
}
