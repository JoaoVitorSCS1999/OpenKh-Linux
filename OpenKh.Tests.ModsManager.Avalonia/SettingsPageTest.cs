using Avalonia.Controls;
using Avalonia.LogicalTree;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    [Collection("Install")]
    public class SettingsPageTest
    {
        private static T OnUi<T>(Func<T> f) => MainWindowTest.Session.Dispatch(f, CancellationToken.None).Result;

        private static (Window Window, SettingsPage Page, MainViewModel Vm) Open()
        {
            var vm = new MainViewModel(new FakeUi());
            var page = new SettingsPage { DataContext = vm };
            var window = new Window { Content = page };
            window.Show();
            return (window, page, vm);
        }

        [Fact]
        public void Settings_ThemeComboChangesTheme()
        {
            var saved = OnUi(() =>
            {
                var (w, page, _) = Open();
                var combo = page.FindControl<ComboBox>("ThemeCombo")!;
                combo.SelectedItem = combo.Items.OfType<ThemeChoice>().Single(t => t.Id == "gruvbox-light");
                var r = ConfigurationService.Theme;
                combo.SelectedItem = combo.Items.OfType<ThemeChoice>().Single(t => t.Id == "gruvbox-dark");
                w.Close();
                return r;
            });
            Assert.Equal("gruvbox-light", saved);
        }

        [Fact]
        public void Settings_SliderSetsScale()
        {
            var value = OnUi(() =>
            {
                var (w, page, _) = Open();
                page.FindControl<Slider>("ScaleSlider")!.Value = 150;
                var v = InterfaceScale.Value;
                InterfaceScale.Reset();
                w.Close();
                return v;
            });
            Assert.Equal(1.5, value);
        }

        [Fact]
        public void Settings_AboutLinks()
        {
            var links = OnUi(() =>
            {
                var (w, page, _) = Open();
                var l = page.GetLogicalDescendants().OfType<Button>().Select(b => b.CommandParameter as string).Where(p => p != null).ToList();
                w.Close();
                return l;
            });
            foreach (var url in new[]
            {
                "https://openkh.dev/tool/GUI.ModsManager/FAQ", "https://openkh.dev", "https://github.com/OpenKH/OpenKh",
                "https://discord.openkh.dev", "https://github.com/JoaoVitorSCS1999/OpenKh-Linux/issues",
                "https://github.com/JoaoVitorSCS1999/OpenKh-Linux/releases",
            })
                Assert.Contains(url, links);
        }

        [Fact]
        public void Settings_PanaceaHiddenWhenNotInstalled()
        {
            var visible = OnUi(() =>
            {
                var before = ConfigurationService.PanaceaInstalled;
                ConfigurationService.PanaceaInstalled = false;
                var (w, page, _) = Open();
                var v = page.FindControl<Control>("PanaceaCard")!.IsVisible;
                w.Close();
                ConfigurationService.PanaceaInstalled = before;
                return v;
            });
            Assert.False(visible);
        }
    }
}
