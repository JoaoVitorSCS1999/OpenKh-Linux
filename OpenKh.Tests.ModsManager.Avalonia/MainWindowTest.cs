using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using OpenKh.Tools.ModsManager.Avalonia;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    [Collection("Install")]
    public class MainWindowTest
    {
        internal static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(TestApp));

        [Fact]
        public void MainWindow_Opens_WithSidebar()
        {
            var (nav, flyout) = Session.Dispatch(() =>
            {
                var window = new MainWindow { DataContext = new MainViewModel(new FakeUi()) };
                window.Show();
                var navItems = window.GetLogicalDescendants().OfType<RadioButton>().Where(r => r.Classes.Contains("nav"))
                    .Select(r => r.Content?.ToString()).ToList();
                var split = window.GetLogicalDescendants().OfType<SplitButton>().Single();
                var items = ((MenuFlyout)split.Flyout!).Items.OfType<MenuItem>().Select(m => m.Header?.ToString()).ToList();
                window.Close();
                return (navItems, items);
            }, CancellationToken.None).Result;
            Assert.Equal(new[] { "Mods", "Presets", "Build log", "Settings" }, nav);
            Assert.Equal(new[] { "Build only", "Build only (fast)", "Run only", "Fast restore" }, flyout);
        }

        [Fact]
        public void MainWindow_ShowsModsAndDetails()
        {
            ConfigurationService.LaunchGame = "Recom";
            TestInstall.Clear();
            TestInstall.AddMod("shown", "Shown mod");
            try
            {
                var (items, title) = Session.Dispatch(() =>
                {
                    var vm = new MainViewModel(new FakeUi());
                    vm.ReloadModsList();
                    var window = new MainWindow { DataContext = vm };
                    window.Show();
                    var list = window.GetLogicalDescendants().OfType<ListBox>().First(l => l.Name == "ModList");
                    vm.SelectedValue = vm.ModsList[0];
                    Dispatcher.UIThread.RunJobs();
                    var details = window.GetLogicalDescendants().OfType<TextBlock>().FirstOrDefault(t => t.Name == "DetailsTitle");
                    var result = (list.ItemCount, details?.Text);
                    window.Close();
                    return result;
                }, CancellationToken.None).Result;
                Assert.Equal(1, items);
                Assert.Equal("Shown mod", title);
            }
            finally
            {
                TestInstall.Clear();
            }
        }
    }
}
