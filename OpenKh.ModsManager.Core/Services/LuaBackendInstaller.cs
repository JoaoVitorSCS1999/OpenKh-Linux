using Octokit;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace OpenKh.Tools.ModsManager.Services
{
    public class LuaBackendArchiveException : Exception
    {
        public LuaBackendArchiveException(string fileName, Exception inner) :
            base($"Unable to extract \"{fileName}\" as it is not a zip file. You may have to install it manually.", inner)
        { }
    }

    /// <summary>LuaBackend (github.com/Sirius902/LuaBackend) in a game folder, loaded by Panacea as LuaBackend.dll.</summary>
    public static class LuaBackendInstaller
    {
        public const string DllName = "LuaBackend.dll";
        public const string TomlName = "LuaBackend.toml";

        public static bool IsInstalled(string gameFolder) =>
            File.Exists(Path.Combine(gameFolder, DllName)) && File.Exists(Path.Combine(gameFolder, TomlName));

        /// <summary>Downloads the latest release and extracts it into tempDir/LuaBackend; returns that folder.</summary>
        public static async Task<string> DownloadAsync(string tempDir)
        {
            var github = new GitHubClient(new ProductHeaderValue("LuaBackend"));
            var release = await github.Repository.Release.GetLatest("Sirius902", "LuaBackend");
            var asset = release.Assets[0];
            var archive = Path.Combine(tempDir, "LuaBackend" + Path.GetExtension(asset.Name));
            var extracted = Path.Combine(tempDir, "LuaBackend");

            using (var http = new HttpClient())
            using (var input = await http.GetStreamAsync(asset.BrowserDownloadUrl))
            using (var output = File.Create(archive))
                await input.CopyToAsync(output);

            try
            {
                using var zip = ZipFile.OpenRead(archive);
                zip.ExtractToDirectory(extracted, true);
            }
            catch (InvalidDataException ex)
            {
                throw new LuaBackendArchiveException(Path.GetFileName(archive), ex);
            }
            finally
            {
                File.Delete(archive);
            }
            return extracted;
        }

        /// <summary>Moves the release's DBGHELP.dll in as LuaBackend.dll and its LuaBackend.toml (with '/' paths).</summary>
        public static void Place(string extracted, string gameFolder)
        {
            var dll = Path.Combine(extracted, "DBGHELP.dll");
            if (File.Exists(dll))
                File.Move(dll, Path.Combine(gameFolder, DllName), true);
            var toml = Path.Combine(extracted, TomlName);
            if (File.Exists(toml))
            {
                var target = Path.Combine(gameFolder, TomlName);
                File.Move(toml, target, true);
                File.WriteAllText(target, LuaBackendToml.Normalize(File.ReadAllText(target)));
            }
        }

        public static void Remove(string gameFolder)
        {
            File.Delete(Path.Combine(gameFolder, DllName));
            File.Delete(Path.Combine(gameFolder, TomlName));
        }
    }
}
