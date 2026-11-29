using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenKh.Tools.ModsManager.Services
{
    /// <summary>The native app's main window size and position, saved in mods-manager.yml.</summary>
    public record WindowBounds(int X, int Y, int Width, int Height, bool Maximized, double DetailsWidth)
    {
        // YamlDotNet needs a parameterless constructor and setters.
        public WindowBounds() : this(0, 0, 0, 0, false, 0) { }
        public int X { get; set; } = X;
        public int Y { get; set; } = Y;
        public int Width { get; set; } = Width;
        public int Height { get; set; } = Height;
        public bool Maximized { get; set; } = Maximized;
        public double DetailsWidth { get; set; } = DetailsWidth;
    }

    /// <summary>Rules of the native app's appearance settings.</summary>
    public static class UiSettings
    {
        public const string DefaultTheme = "gruvbox-dark";
        public const double MinScale = 0.9;
        public const double MaxScale = 1.5;

        /// <summary>Theme ids and display names, in the order the Settings page lists them.</summary>
        public static IReadOnlyList<(string Id, string Name)> Themes { get; } = new[]
        {
            ("gruvbox-dark", "Gruvbox Dark"),
            ("gruvbox-dark-hard", "Gruvbox Dark Hard"),
            ("gruvbox-light", "Gruvbox Light"),
            ("light", "Light"),
            ("dark", "Dark"),
            ("system", "Follow system"),
        };

        public static string NormalizeTheme(string id) =>
            Themes.Any(t => t.Id == id) ? id : DefaultTheme;

        /// <summary>0 (a file without the key) is the default size, 1.0.</summary>
        public static double ClampScale(double scale) =>
            scale <= 0 ? 1.0 : Math.Round(Math.Clamp(scale, MinScale, MaxScale), 2);
    }
}
