using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.LogicalTree;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    [Collection("Install")]
    public class ShellTest
    {
        private static T OnUi<T>(Func<T> f) => MainWindowTest.Session.Dispatch(f, CancellationToken.None).Result;

        [Fact]
        public void NavSwitchesPage()
        {
            var (start, shown) = OnUi(() =>
            {
                var vm = new MainViewModel(new FakeUi());
                var window = new MainWindow { DataContext = vm };
                window.Show();
                var first = vm.CurrentPage;
                vm.ShowPageCommand.Execute(AppPage.Settings);
                var page = window.FindControl<ContentControl>("PageHost")!.Content?.GetType().Name;
                window.Close();
                return (first, page);
            });
            Assert.Equal(AppPage.Mods, start);
            Assert.Equal(nameof(SettingsPage), shown);
        }

        [Fact]
        public void Shortcuts_AllBound()
        {
            var gestures = OnUi(() => new MainWindow { DataContext = new MainViewModel(new FakeUi()) }.KeyBindings
                .Select(k => k.Gesture).ToList());
            foreach (var g in new[] { "Alt+W", "Insert", "F5", "Ctrl+B", "Ctrl+F5", "Delete", "Ctrl+O", "Alt+Up", "Alt+Down" })
                Assert.Contains(KeyGesture.Parse(g), gestures);
        }

        [Fact]
        public void Bounds_ClampedToScreen()
        {
            var (pos, size, maxState) = OnUi(() =>
            {
                var area = new PixelRect(0, 0, 1920, 1080);
                var w = new Window();
                WindowBoundsService.Restore(w, new WindowBounds(5000, 5000, 3000, 2000, false, 400), area);
                var p = w.Position;
                var s = new Size(w.Width, w.Height);
                var w2 = new Window();
                WindowBoundsService.Restore(w2, new WindowBounds(0, 0, 1100, 700, true, 400), area);
                return (p, s, w2.WindowState);
            });
            Assert.True(size.Width <= 1920 && size.Height <= 1080);
            Assert.True(pos.X >= 0 && pos.X + size.Width <= 1920 && pos.Y >= 0 && pos.Y + size.Height <= 1080);
            Assert.Equal(WindowState.Maximized, maxState);
        }

        [Fact]
        public void Bounds_SavedOnClose()
        {
            var (w, h) = OnUi(() =>
            {
                var window = new MainWindow { DataContext = new MainViewModel(new FakeUi()) };
                window.Show();
                window.Width = 1000;
                window.Height = 650;
                window.Close();
                return (ConfigurationService.MainWindowBounds!.Width, ConfigurationService.MainWindowBounds.Height);
            });
            Assert.Equal(1000, w);
            Assert.Equal(650, h);
        }
    }
}
