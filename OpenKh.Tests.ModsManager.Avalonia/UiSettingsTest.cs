using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    /// <summary>The native app's appearance settings in Core's mods-manager.yml (theme, interface size, window size).</summary>
    [Collection("Install")]
    public class UiSettingsTest
    {
        private static string ConfigText() => File.ReadAllText(Path.Combine(TestInstall.Root, "mods-manager.yml"));

        [Fact]
        public void MissingTheme_IsGruvboxDark()
        {
            Assert.Equal("gruvbox-dark", UiSettings.NormalizeTheme(null));
            Assert.Equal("gruvbox-dark", UiSettings.NormalizeTheme(""));
            Assert.Equal("gruvbox-dark", UiSettings.NormalizeTheme("no-such-theme"));
            Assert.Equal("gruvbox-light", UiSettings.NormalizeTheme("gruvbox-light"));
        }

        [Fact]
        public void Theme_IsSavedWithoutTouchingDarkMode()
        {
            ConfigurationService.DarkMode = false;
            ConfigurationService.Theme = "gruvbox-light";
            Assert.Equal("gruvbox-light", ConfigurationService.Theme);
            Assert.False(ConfigurationService.DarkMode);
            Assert.Contains("theme: gruvbox-light", ConfigText());
            ConfigurationService.Theme = "gruvbox-dark";
        }

        [Fact]
        public void InterfaceScale_Clamped()
        {
            ConfigurationService.InterfaceScale = 2.0;
            Assert.Equal(1.5, ConfigurationService.InterfaceScale);
            ConfigurationService.InterfaceScale = 0.5;
            Assert.Equal(0.9, ConfigurationService.InterfaceScale);
            ConfigurationService.InterfaceScale = 1.2;
            Assert.Equal(1.2, ConfigurationService.InterfaceScale);
            Assert.Contains("interfaceScale: 1.2", ConfigText());
            Assert.Equal(1.0, UiSettings.ClampScale(0));
            ConfigurationService.InterfaceScale = 1.0;
        }

        [Fact]
        public void Bounds_AreSaved()
        {
            ConfigurationService.MainWindowBounds = new WindowBounds(10, 20, 1100, 700, false, 400);
            Assert.Equal(new WindowBounds(10, 20, 1100, 700, false, 400), ConfigurationService.MainWindowBounds);
            Assert.Contains("mainWindowBounds:", ConfigText());
            Assert.Contains("width: 1100", ConfigText());
        }
    }
}
