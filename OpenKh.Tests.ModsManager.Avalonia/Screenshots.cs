using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    /// <summary>
    /// Saves renders of the windows for a person to look at: set OPENKH_SCREENSHOTS to a folder. Skipped otherwise.
    /// </summary>
    [Collection("Install")]
    public class Screenshots
    {
        private static readonly string Folder = Environment.GetEnvironmentVariable("OPENKH_SCREENSHOTS");

        public static void Save(Window window, string name)
        {
            Dispatcher.UIThread.RunJobs();
            window.CaptureRenderedFrame()?.Save(Path.Combine(Folder, name + ".png"));
        }

        [Fact]
        public void MainWindow()
        {
            if (string.IsNullOrEmpty(Folder))
                return;
            Directory.CreateDirectory(Folder);
            ConfigurationService.LaunchGame = "Recom";
            TestInstall.Clear();
            TestInstall.AddMod("KH1-in-ReCom", "KH1 Combat in Re:Chain of Memories", ("dll/kh1-recom.dll", "x"));
            TestInstall.AddMod("ReCoM - 60 FPS Script", "ReCoM - 60 FPS Script", ("scripts/recom_cutscene60.lua", "y"));
            try
            {
                MainWindowTest.Session.Dispatch(() =>
                {
                    foreach (var dark in new[] { true, false })
                    {
                        var vm = new MainViewModel(new FakeUi());
                        vm.ReloadModsList();
                        vm.ModsList[0].Enabled = true;
                        OpenKh.Tools.ModsManager.Avalonia.Services.ThemeService.Apply(dark ? "gruvbox-dark" : "gruvbox-light");
                        var window = new MainWindow { DataContext = vm, Width = 900, Height = 520 };
                        window.Show();
                        Save(window, dark ? "main-dark-empty" : "main-light-empty");
                        vm.SelectedValue = vm.ModsList[0];
                        Save(window, dark ? "main-dark-selected" : "main-light-selected");
                        if (dark)
                        {
                            vm.SearchText = "KH1";
                            Save(window, "main-dark-search");
                            vm.SearchText = "";
                        }
                        vm.IsLogVisible = true;
                        vm.LogLines.Add("[0.000] INF Building ReCoM - 60 FPS Script for PC - Default");
                        vm.LogLines.Add("[0.009] INF Building KH1-in-ReCom for PC - Default");
                        Save(window, dark ? "main-dark-log" : "main-light-log");
                        if (dark)
                        {
                            // Interface size 150 % with a drop-down open: the popup must be themed and scaled too.
                            OpenKh.Tools.ModsManager.Avalonia.Services.InterfaceScale.Set(1.5);
                            var combo = window.GetLogicalDescendants().OfType<ComboBox>().First();
                            combo.IsDropDownOpen = true;
                            Save(window, "main-scale150-popup");
                            foreach (var root in combo.GetVisualDescendants().OfType<global::Avalonia.Controls.Primitives.Popup>()
                                         .Select(p => p.Child == null ? null : TopLevel.GetTopLevel(p.Child)).Where(t => t is Window == false && t != null))
                                (root as global::Avalonia.Controls.Primitives.PopupRoot)?.CaptureRenderedFrame()?.Save(Path.Combine(Folder, "main-scale150-popup-root.png"));
                            combo.IsDropDownOpen = false;
                            OpenKh.Tools.ModsManager.Avalonia.Services.InterfaceScale.Reset();
                        }
                        window.Close();
                    }
                }, CancellationToken.None).Wait();
            }
            finally
            {
                TestInstall.Clear();
            }
        }
    
        [Fact]
        public void ThemesAndSizes()
        {
            if (string.IsNullOrEmpty(Folder))
                return;
            Directory.CreateDirectory(Folder);
            ConfigurationService.LaunchGame = "Recom";
            TestInstall.Clear();
            TestInstall.AddMod("KH1-in-ReCom", "KH1 Combat in Re:Chain of Memories", ("dll/kh1-recom.dll", "x"));
            TestInstall.AddMod("ReCoM - 60 FPS Script", "ReCoM - 60 FPS Script", ("scripts/recom_cutscene60.lua", "y"));
            TestInstall.AddMod("HD Textures", "HD Textures", ("raw/a.bin", "z"));
            try
            {
                MainWindowTest.Session.Dispatch(() =>
                {
                    MainWindow Open(int width, int height)
                    {
                        var vm = new MainViewModel(new FakeUi());
                        vm.ReloadModsList();
                        vm.ModsList[0].Enabled = true;
                        vm.ModsList[2].Enabled = true;
                        var window = new MainWindow { DataContext = vm };
                        window.Show();
                        window.Width = width;
                        window.Height = height;
                        vm.SelectedValue = vm.ModsList[0];
                        return window;
                    }
                    foreach (var theme in new[] { "gruvbox-dark", "gruvbox-dark-hard", "gruvbox-light", "light", "dark" })
                    {
                        OpenKh.Tools.ModsManager.Avalonia.Services.ThemeService.Apply(theme);
                        var window = Open(1100, 700);
                        Save(window, $"theme-{theme}");
                        window.Close();
                    }
                    OpenKh.Tools.ModsManager.Avalonia.Services.ThemeService.Apply("gruvbox-dark");
                    var big = Open(1920, 1040);
                    Save(big, "size-1920x1040");
                    big.Close();
                    OpenKh.Tools.ModsManager.Avalonia.Services.InterfaceScale.Set(1.5);
                    var scaled = Open(1600, 1000);
                    Save(scaled, "scale-150");
                    scaled.Close();
                    OpenKh.Tools.ModsManager.Avalonia.Services.InterfaceScale.Reset();
                }, CancellationToken.None).Wait();
            }
            finally
            {
                TestInstall.Clear();
            }
        }

        [Fact]
        public void Dialogs()
        {
            if (string.IsNullOrEmpty(Folder))
                return;
            Directory.CreateDirectory(Folder);
            MainWindowTest.Session.Dispatch(() =>
            {
                OpenKh.Tools.ModsManager.Avalonia.Services.ThemeService.Apply("gruvbox-dark");
                var install = new InstallModWindow { DataContext = new InstallModViewModel(new FakeUi()) };
                install.Show();
                Save(install, "install-dialog");
                install.Close();
                var progress = new ProgressWindow
                {
                    DataContext = new ProgressViewModel("Installing", "OpenKH/mod-template") { ProgressText = "Extracting 'mod.yml'...", ProgressValue = 0.4 },
                };
                progress.Show();
                Save(progress, "progress");
                progress.Close();
                Presets.Save("Everything", new[] { "a" });
                foreach (var page in new[] { AppPage.Presets, AppPage.Settings })
                {
                    var pageVm = new MainViewModel(new FakeUi()) { CurrentPage = page };
                    var host = new MainWindow { DataContext = pageVm, Width = 900, Height = 620 };
                    host.Show();
                    Save(host, page == AppPage.Presets ? "presets" : "settings");
                    host.Close();
                }
                Presets.Remove("Everything");
                var wizardVm = new SetupWizardViewModel(new FakeUi()) { SteamRoots = () => Array.Empty<string>() };
                var wizard = new SetupWizardWindow { DataContext = wizardVm };
                wizard.Show();
                Save(wizard, "wizard-1-edition");
                foreach (var page in new[] { "2-panacea", "3-lua", "4-data", "5-last" })
                {
                    typeof(SetupWizardViewModel).GetProperty("Page")!.SetValue(wizardVm, Enum.Parse<WizardPage>(
                        page switch { "2-panacea" => "Panacea", "3-lua" => "LuaBackend", "4-data" => "GameData", _ => "Last" }));
                    Save(wizard, "wizard-" + page);
                }
                wizard.Close();
            }, CancellationToken.None).Wait();
        }
    }
}
