using System.Configuration;
using System.Data;
using System.Windows;

namespace PL
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            // Prevent app crash on unhandled UI dispatcher exceptions (like XML transient errors or networking failures)
            var message = e.Exception.InnerException != null 
                ? $"{e.Exception.Message}\n\nפרטים נוספים:\n{e.Exception.InnerException.Message}" 
                : e.Exception.Message;
            MessageBox.Show($"התרחשה שגיאה בלתי צפויה במערכת:\n{message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
            e.Handled = true;
        }
    }

}
