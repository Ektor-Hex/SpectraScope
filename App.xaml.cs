using System.Windows;

namespace SpectraScope
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Global exception handlers to capture runtime errors and help debugging
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            System.Threading.Tasks.TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        private void TaskScheduler_UnobservedTaskException(object? sender, System.Threading.Tasks.UnobservedTaskExceptionEventArgs e)
        {
            LogException(e.Exception, "UnobservedTaskException");
            e.SetObserved();
        }

        private void CurrentDomain_UnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogException(ex, "UnhandledException");
            }
            else
            {
                LogText("Unhandled exception object: " + e.ExceptionObject?.ToString(), "UnhandledException");
            }
        }

        private void App_DispatcherUnhandledException(object? sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogException(e.Exception, "DispatcherUnhandledException");
            MessageBox.Show($"Se produjo un error: {e.Exception.Message}\nSe ha guardado un log en %TEMP%/SpectraScope_error.log", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void LogException(Exception ex, string context)
        {
            try
            {
                string temp = System.IO.Path.GetTempPath();
                string file = System.IO.Path.Combine(temp, "SpectraScope_error.log");
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("----- " + DateTime.Now.ToString("s") + " -----");
                sb.AppendLine("Context: " + context);
                sb.AppendLine(ex.ToString());
                sb.AppendLine();
                System.IO.File.AppendAllText(file, sb.ToString());
            }
            catch
            {
                // ignore logging failures
            }
        }

        private void LogText(string text, string context)
        {
            try
            {
                string temp = System.IO.Path.GetTempPath();
                string file = System.IO.Path.Combine(temp, "SpectraScope_error.log");
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("----- " + DateTime.Now.ToString("s") + " -----");
                sb.AppendLine("Context: " + context);
                sb.AppendLine(text);
                sb.AppendLine();
                System.IO.File.AppendAllText(file, sb.ToString());
            }
            catch
            {
            }
        }
    }
}
