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
                WindowBoundsService.Restore(w, new WindowBounds(5000, 5000, 3000, 2000, false, 400), area, 1.0);
                var p = w.Position;
                var s = new Size(w.Width, w.Height);
                var w2 = new Window();
                WindowBoundsService.Restore(w2, new WindowBounds(0, 0, 1100, 700, true, 400), area, 1.0);
                return (p, s, w2.WindowState);
            });
            Assert.True(size.Width <= 1920 && size.Height <= 1080);
            Assert.True(pos.X >= 0 && pos.X + size.Width <= 1920 && pos.Y >= 0 && pos.Y + size.Height <= 1080);
            Assert.Equal(WindowState.Maximized, maxState);
        }

        [Fact]
        public void Bounds_ScaledDesktop_SizeInDipsFitsScreen()
        {
            // A 3840x2160 screen at 200 %: 1920x1080 DIPs. A saved 3000x2000 DIP window must shrink to fit.
            var (size, pos) = OnUi(() =>
            {
                var w = new Window();
                WindowBoundsService.Restore(w, new WindowBounds(3500, 0, 3000, 2000, false, 0), new PixelRect(0, 0, 3840, 2160), 2.0);
                return (new Size(w.Width, w.Height), w.Position);
            });
            Assert.True(size.Width <= 1920 && size.Height <= 1080, $"{size}");
            Assert.True(pos.X + size.Width * 2 <= 3840, $"{pos}");
        }

        [Fact]
        public void Bounds_Maximized_SavesNormalSizeAndPosition()
        {
            var saved = OnUi(() =>
            {
                var w = new Window { Width = 900, Height = 600 };
                w.Show();
                var normal = new WindowBoundsService.NormalBounds(w);
                w.Position = new PixelPoint(120, 80);
                w.WindowState = WindowState.Maximized;
                w.Width = 1920;
                w.Height = 1040;
                w.Position = new PixelPoint(0, 0);
                var b = WindowBoundsService.Capture(w, 300, normal);
                w.Close();
                return b;
            });
            Assert.True(saved.Maximized);
            Assert.Equal(900, saved.Width);
            Assert.Equal(600, saved.Height);
            Assert.Equal(120, saved.X);
            Assert.Equal(80, saved.Y);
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
