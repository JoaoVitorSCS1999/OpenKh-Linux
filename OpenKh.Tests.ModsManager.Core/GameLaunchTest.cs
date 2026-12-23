using System.Text;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager
{
    public class GameLaunchTest : IDisposable
    {
        private readonly string _game = Path.Combine(Path.GetTempPath(), $"openkh-launch-{Guid.NewGuid():N}");

        public GameLaunchTest() => Directory.CreateDirectory(_game);

        public void Dispose()
        {
            Directory.Delete(_game, true);
            GC.SuppressFinalize(this);
        }

        private void EntryExe(string text) =>
            File.WriteAllBytes(Path.Combine(_game, GameLaunch.Kh1525EntryExe), Encoding.Unicode.GetBytes(text));

        [Theory]
        [InlineData("kh1", "-kh1")]
        [InlineData("kh2", "-kh2")]
        [InlineData("bbs", "-bbs")]
        [InlineData("Recom", "-recom")]
        [InlineData("kh3d", null)]
        public void CustomLauncher_FlagPerGame(string game, string flag)
        {
            EntryExe("MZ -kh1 -skipLauncher");
            Assert.Equal(flag, GameLaunch.For(_game, game).Flag);
        }

        [Fact]
        public void StockOrMissingLauncher_UsesTheUrl()
        {
            Assert.Null(GameLaunch.For(_game, "kh2").Flag);
            EntryExe("MZ stock");
            var launch = GameLaunch.For(_game, "kh2");
            Assert.Null(launch.Flag);
            Assert.Equal("xdg-open steam://rungameid/2552430",
                GameLaunch.Describe(launch.Command(Array.Empty<string>(), windows: false, steamOnPath: true)));
        }

        [Fact]
        public void CustomLauncher_SteamCommands()
        {
            EntryExe("-skipLauncher");
            var launch = GameLaunch.For(_game, "kh2");
            var flatpak = new[] { "/home/u/.var/app/com.valvesoftware.Steam/.local/share/Steam" };
            Assert.Equal("steam -applaunch 2552430 -kh2", GameLaunch.Describe(launch.Command(flatpak, false, true)));
            Assert.Equal("flatpak run com.valvesoftware.Steam -applaunch 2552430 -kh2",
                GameLaunch.Describe(launch.Command(flatpak, false, false)));
            Assert.Equal("steam://run/2552430//-kh2/", launch.Command(new[] { _game }, true, false).FileName);
            File.WriteAllText(Path.Combine(_game, "steam.exe"), "");
            Assert.Equal(Path.Combine(_game, "steam.exe") + " -applaunch 2552430 -kh2",
                GameLaunch.Describe(launch.Command(new[] { _game }, true, false)));
        }
    }
}
