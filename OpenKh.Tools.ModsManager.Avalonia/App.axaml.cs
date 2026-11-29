using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using OpenKh.Common;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using OpenKh.Tools.ModsManager.Services;
using System;
using System.IO;

namespace OpenKh.Tools.ModsManager.Avalonia
{
    public class App : Application
    {
        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public override void OnFrameworkInitializationCompleted()
        {
            ApplyTheme(ConfigurationService.DarkMode);
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var ui = new AvaloniaUi(desktop);
                UserPrompt.Current = new AvaloniaUserPrompt(ui);
                AppDomain.CurrentDomain.UnhandledException += (_, e) => LogUnhandledException((Exception)e.ExceptionObject);
                var viewModel = new MainViewModel(ui);
                desktop.MainWindow = new MainWindow { DataContext = viewModel };
                desktop.MainWindow.Opened += (_, _) => viewModel.StartUp();
                desktop.Exit += (_, _) => Log.Close();
            }
            base.OnFrameworkInitializationCompleted();
        }

        public static void ApplyTheme(bool dark)
        {
            if (Current != null)
                Current.RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
        }

        private static void LogUnhandledException(Exception exception)
        {
            // As the Windows app: the error is saved next to the configuration.
            try
            {
                File.AppendAllText(Path.Combine(OpenkhInstallation.Directory, "crash_log.txt"),
                    $"[{DateTime.Now}] Unhandled exception:\n{exception}\n\n");
            }
            catch
            {
                // Nothing else can be done here.
            }
        }
    }
}
