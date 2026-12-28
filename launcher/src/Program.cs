using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Threading;

#if ADMIN_EDITION
[assembly: AssemblyTitle("Watermelonia Launcher (Admin)")]
[assembly: AssemblyDescription("Watermelonia SMP Admin Launcher with Pack Authoring Tools")]
[assembly: AssemblyProduct("Watermelonia Launcher (Admin)")]
[assembly: AssemblyInformationalVersion("1.2.0-admin")]
#else
[assembly: AssemblyTitle("Watermelonia Launcher")]
[assembly: AssemblyDescription("Watermelonia SMP Player Launcher")]
[assembly: AssemblyProduct("Watermelonia Launcher")]
[assembly: AssemblyInformationalVersion("1.2.0")]
#endif
[assembly: AssemblyVersion("1.2.0.0")]
[assembly: AssemblyFileVersion("1.2.0.0")]

namespace WatermeloniaLauncher
{
    public static class Program
    {
        private static readonly object LogLock = new object();

        [STAThread]
        public static void Main()
        {
            // Enforce TLS 1.2 + TLS 1.3 for Modrinth / pack manifest HTTPS calls on .NET Framework 4.x.
            ModrinthClient.EnsureTls12();

            AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

            Application app = new Application();
            app.DispatcherUnhandledException += OnDispatcherUnhandledException;

            MainWindow window = new MainWindow();
            app.Run(window);
        }

        private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            LogError("UI Exception", e.Exception);
            MessageBox.Show(
                "An unexpected error occurred:\n\n" + e.Exception.Message + "\n\nDetails written to launcher.log.",
                SettingsService.WindowTitle,
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            e.Handled = true;
        }

        private static void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            LogError("Fatal Exception", ex);
        }

        private static void LogError(string category, Exception ex)
        {
            try
            {
                string logPath = Path.Combine(SettingsService.BaseDir, "launcher.log");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}", DateTime.Now, category, ex != null ? ex.ToString() : "Unknown"));
                lock (LogLock)
                {
                    File.AppendAllText(logPath, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // Ignore logging errors.
            }
        }
    }
}
