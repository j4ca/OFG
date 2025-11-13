using OFG.ViewModels;
using OFG.Views;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace OFG
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Preserve default WPF startup behavior
            base.OnStartup(e);

            // Create the StepBuilder page and its ViewModel
            var page = new StepBuilder();
            var vm = new StepBuilderViewModel();
            page.DataContext = vm;

            // Host the page in a NavigationWindow so it can be shown as the main UI
            var navWindow = new NavigationWindow
            {
                ShowsNavigationUI = false,
                Content = page,
                Title = "Step Builder"
            };

            // Set as the application's main window and show it
            this.MainWindow = navWindow;
            navWindow.Show();

            // Additional initialization can be placed here (logging, DI, etc.)
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            // Minimal safe handling: log and prevent default crash if appropriate
            // TODO: replace with real logging
            try
            {
                string msg = $"Unhandled UI exception: {e.Exception}";
                System.Diagnostics.Debug.WriteLine(msg);
            }
            catch
            {
                // Swallow any exceptions from logging to avoid recursive failures
            }

            // Optionally mark exception as handled to keep app running:
            // e.Handled = true;
        }
    }
}
