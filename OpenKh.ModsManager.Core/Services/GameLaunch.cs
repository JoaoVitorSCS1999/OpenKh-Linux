using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace OpenKh.Tools.ModsManager.Services
{
    /// <summary>
    /// How a game is started through Steam. With the stock launcher the game is chosen by Panacea's quick_launch
    /// (read inside "KINGDOM HEARTS HD 1.5+2.5 Launcher.exe"). The custom launcher with Melon Mix support replaces
    /// the exe Steam starts and opens the games itself, so quick_launch is never read there; it takes the game as
    /// a command line flag instead.
    /// </summary>
    public sealed class GameLaunch
    {
        public const string Kh1525EntryExe = "KINGDOM HEARTS HD 1.5+2.5 ReMIX.exe";

        // A flag only the custom launcher has. A .NET exe keeps its strings as UTF-16.
        private static readonly byte[] CustomLauncherMark = Encoding.Unicode.GetBytes("-skipLauncher");
        private const long MaxEntryExeSize = 64 * 1024 * 1024;

        public string AppId { get; private init; }

        /// <summary>The custom launcher's flag for the game; null when Panacea's quick_launch chooses it.</summary>
        public string Flag { get; private init; }

        public string Url => $"steam://rungameid/{AppId}";

        public static GameLaunch For(string gameFolder, string launchGame)
        {
            if (launchGame == "kh3d")
                return new GameLaunch { AppId = SteamLibrary.Kh28AppId };
            return new GameLaunch
            {
                AppId = SteamLibrary.Kh1525AppId,
                Flag = HasCustomLauncher(gameFolder) ? FlagFor(launchGame) : null,
            };
        }

        public static bool HasCustomLauncher(string gameFolder)
        {
            try
            {
                var exe = new FileInfo(Path.Combine(gameFolder, Kh1525EntryExe));
                return exe.Exists && exe.Length <= MaxEntryExeSize
                    && File.ReadAllBytes(exe.FullName).AsSpan().IndexOf(CustomLauncherMark) >= 0;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        // One flag only: the launcher starts a game for each flag it gets, so adding -skipLauncher starts it twice.
        private static string FlagFor(string launchGame) => launchGame?.ToLowerInvariant() switch
        {
            "kh1" => "-kh1",
            "kh2" => "-kh2",
            "bbs" => "-bbs",
            "recom" => "-recom",
            _ => null,
        };

        /// <summary>Writes panacea_settings.txt for this launch.</summary>
        public void PreparePanacea(string gameFolder, string modPath, string launchGame) =>
            PanaceaSettings.PrepareLaunch(gameFolder, modPath, Flag == null ? launchGame : null);

        /// <summary>The command that makes Steam start the game.</summary>
        public ProcessStartInfo Command(IEnumerable<string> steamRoots) =>
            Command(steamRoots, OperatingSystem.IsWindows(), IsOnPath("steam"));

        public ProcessStartInfo Command(IEnumerable<string> steamRoots, bool windows, bool steamOnPath)
        {
            if (Flag == null)
                return OpenUrl(Url, windows);

            // steam://rungameid takes no arguments; -applaunch adds them after the game's own launch options.
            ProcessStartInfo start;
            if (windows)
            {
                var exe = steamRoots.Select(root => Path.Combine(root, "steam.exe")).FirstOrDefault(File.Exists);
                if (exe == null)
                    return OpenUrl($"steam://run/{AppId}//{Flag}/", windows);
                start = new ProcessStartInfo(exe);
            }
            else if (!steamOnPath && steamRoots.Any(root => root.Contains("com.valvesoftware.Steam")))
            {
                start = new ProcessStartInfo("flatpak");
                start.ArgumentList.Add("run");
                start.ArgumentList.Add("com.valvesoftware.Steam");
            }
            else
            {
                start = new ProcessStartInfo("steam");
            }
            start.ArgumentList.Add("-applaunch");
            start.ArgumentList.Add(AppId);
            start.ArgumentList.Add(Flag);
            return start;
        }

        /// <summary>The command as text, for messages.</summary>
        public static string Describe(ProcessStartInfo command) =>
            string.Join(" ", new[] { command.FileName }.Concat(command.ArgumentList));

        private static ProcessStartInfo OpenUrl(string url, bool windows)
        {
            if (windows)
                return new ProcessStartInfo(url) { UseShellExecute = true };
            var start = new ProcessStartInfo("xdg-open");
            start.ArgumentList.Add(url);
            return start;
        }

        private static bool IsOnPath(string program) =>
            (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator)
                .Any(folder => folder.Length > 0 && File.Exists(Path.Combine(folder, program)));
    }
}
