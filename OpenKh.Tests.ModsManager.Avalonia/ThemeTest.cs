using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    [Collection("Install")]
    public class ThemeTest
    {
        private static T OnUi<T>(Func<T> f) => MainWindowTest.Session.Dispatch(f, CancellationToken.None).Result;

        private static Color Token(string key) =>
            Application.Current!.TryGetResource(key, Application.Current.ActualThemeVariant, out var v) ? (Color)v! : default;

        [Theory]
        [InlineData("gruvbox-dark", "Dark", true)]
        [InlineData("gruvbox-dark-hard", "Dark", true)]
        [InlineData("dark", "Dark", true)]
        [InlineData("gruvbox-light", "Light", false)]
        [InlineData("light", "Light", false)]
        public void Apply_SetsVariantAndDarkMode(string id, string variant, bool dark)
        {
            var (actual, darkMode) = OnUi(() =>
            {
                ThemeService.Apply(id);
                return (Application.Current!.RequestedThemeVariant!.Key.ToString(), ConfigurationService.DarkMode);
            });
            Assert.Equal(variant, actual);
            Assert.Equal(dark, darkMode);
            OnUi(() => { ThemeService.Apply("gruvbox-dark"); return 0; });
        }

        [Fact]
        public void Apply_SwapsTokens_OneThemeAtATime()
        {
            var (dark, light, count) = OnUi(() =>
            {
                ThemeService.Apply("gruvbox-dark");
                var d = Token("Bg0Color");
                ThemeService.Apply("gruvbox-light");
                var l = Token("Bg0Color");
                var c = Application.Current!.Resources.MergedDictionaries.Count(m => ThemeService.IsThemeDictionary(m));
                ThemeService.Apply("gruvbox-dark");
                return (d, l, c);
            });
            Assert.Equal(Color.Parse("#282828"), dark);
            Assert.Equal(Color.Parse("#fbf1c7"), light);
            Assert.Equal(1, count);
        }

        [Fact]
        public void GruvboxDark_OverridesFluentAccent()
        {
            var accent = OnUi(() => { ThemeService.Apply("gruvbox-dark"); return Token("SystemAccentColor"); });
            Assert.Equal(Color.Parse("#fabd2f"), accent);
        }

        [Fact]
        public void GruvboxDark_WindowBackgroundIsBg0_AndPlainDarkIsFluent()
        {
            var (gruvbox, plain) = OnUi(() =>
            {
                Color Region()
                {
                    var w = new global::Avalonia.Controls.Window();
                    w.Show();
                    var c = (w.Background as ISolidColorBrush)?.Color ?? default;
                    w.Close();
                    return c;
                }
                ThemeService.Apply("gruvbox-dark");
                var g = Region();
                ThemeService.Apply("dark");
                var p = Region();
                ThemeService.Apply("gruvbox-dark");
                return (g, p);
            });
            Assert.Equal(Color.Parse("#282828"), gruvbox);
            Assert.NotEqual(Color.Parse("#282828"), plain);
        }

        [Fact]
        public void UnknownId_FallsBackToGruvboxDark()
        {
            var current = OnUi(() => { ThemeService.Apply("nope"); return ThemeService.Current; });
            Assert.Equal("gruvbox-dark", current);
        }

        [Fact]
        public void System_FollowsPlatformVariant()
        {
            var (onLight, onDark) = OnUi(() =>
            {
                ThemeService.Apply("system");
                ThemeService.OnPlatformVariantChanged(ThemeVariant.Light);
                var l = Token("Bg0Color");
                ThemeService.OnPlatformVariantChanged(ThemeVariant.Dark);
                var d = Token("Bg0Color");
                ThemeService.Apply("gruvbox-dark");
                return (l, d);
            });
            Assert.Equal(Color.Parse("#fbf1c7"), onLight);
            Assert.Equal(Color.Parse("#282828"), onDark);
        }

        [Fact]
        public void ViewModelTheme_SavesAndApplies()
        {
            var (saved, current) = OnUi(() =>
            {
                var vm = new MainViewModel(new FakeUi()) { Theme = "gruvbox-dark-hard" };
                var r = (ConfigurationService.Theme, ThemeService.Current);
                vm.Theme = "gruvbox-dark";
                return r;
            });
            Assert.Equal("gruvbox-dark-hard", saved);
            Assert.Equal("gruvbox-dark-hard", current);
        }
    }
}
