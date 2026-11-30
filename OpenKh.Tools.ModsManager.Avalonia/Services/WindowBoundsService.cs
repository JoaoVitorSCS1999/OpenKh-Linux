using Avalonia;
using Avalonia.Controls;
using OpenKh.Tools.ModsManager.Services;
using System;

namespace OpenKh.Tools.ModsManager.Avalonia.Services
{
    /// <summary>
    /// Saves and restores the main window's size, position and maximized state (mods-manager.yml). Sizes are in
    /// device-independent pixels, positions and screen areas in physical pixels (the screen's scaling converts).
    /// The position is applied only where the windowing system lets an app place its window (X11 / XWayland); on
    /// Wayland the compositor places it and only the size comes back.
    /// </summary>
    public static class WindowBoundsService
    {
        public static void Restore(Window window, WindowBounds bounds, PixelRect workingArea, double scaling)
        {
            if (bounds == null || bounds.Width <= 0 || bounds.Height <= 0)
                return;
            scaling = scaling > 0 ? scaling : 1;
            var width = Math.Min(Math.Max(bounds.Width, window.MinWidth), workingArea.Width / scaling);
            var height = Math.Min(Math.Max(bounds.Height, window.MinHeight), workingArea.Height / scaling);
            window.Width = width;
            window.Height = height;
            var x = Math.Clamp(bounds.X, workingArea.X, Math.Max(workingArea.X, workingArea.Right - (int)Math.Ceiling(width * scaling)));
            var y = Math.Clamp(bounds.Y, workingArea.Y, Math.Max(workingArea.Y, workingArea.Bottom - (int)Math.Ceiling(height * scaling)));
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Position = new PixelPoint(x, y);
            if (bounds.Maximized)
                window.WindowState = WindowState.Maximized;
        }

        /// <summary>What is saved: the window's normal (not maximized) size and position, and whether it is maximized.</summary>
        public static WindowBounds Capture(Window window, double detailsWidth, NormalBounds normal) =>
            new(normal.Position.X, normal.Position.Y, (int)normal.Size.Width, (int)normal.Size.Height,
                window.WindowState == WindowState.Maximized, detailsWidth);

        /// <summary>Follows a window's size and position while it is in its normal state (not maximized).</summary>
        public sealed class NormalBounds
        {
            public PixelPoint Position { get; private set; }
            public Size Size { get; private set; }

            public NormalBounds(Window window)
            {
                Update(window);
                window.PropertyChanged += (_, e) =>
                {
                    if (e.Property == Window.WidthProperty || e.Property == Window.HeightProperty ||
                        e.Property == Window.WindowStateProperty || e.Property == Window.ClientSizeProperty)
                        Update(window);
                };
                window.PositionChanged += (_, _) => Update(window);
            }

            private void Update(Window window)
            {
                if (window.WindowState != WindowState.Normal)
                    return;
                Position = window.Position;
                Size = new Size(double.IsNaN(window.Width) ? window.ClientSize.Width : window.Width,
                    double.IsNaN(window.Height) ? window.ClientSize.Height : window.Height);
            }
        }
    }
}
