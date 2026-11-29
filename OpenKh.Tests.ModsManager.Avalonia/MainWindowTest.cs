using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using OpenKh.Tools.ModsManager.Avalonia;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    [Collection("Install")]
    public class MainWindowTest
    {
        internal static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(TestApp));

        [Fact]
        public void MainWindow_Opens_WithMenus()
        {
            var headers = Session.Dispatch(() =>
            {
                var window = new MainWindow { DataContext = new MainViewModel(new FakeUi()) };
                window.Show();
                var menu = window.GetLogicalDescendants().OfType<Menu>().First();
                var result = menu.Items.OfType<MenuItem>().Select(i => i.Header?.ToString()).ToList();
                window.Close();
                return result;
            }, CancellationToken.None).Result;
            Assert.Equal(new[] { "_Mods", "Mod Loader", "_Settings", "_Info", "Presets" }, headers.Take(5));
        }
    }
}
