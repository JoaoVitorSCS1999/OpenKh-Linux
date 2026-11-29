using Avalonia;
using Avalonia.Controls;
using OpenKh.Tools.ModsManager.Services;
using System;

namespace OpenKh.Tools.ModsManager.Avalonia.Services
{
    /// <summary>
    /// Saves and restores the main window's size, position and maximized state (mods-manager.yml). The position is
    /// applied only where the windowing system lets an app place its window (X11 / XWayland); on Wayland the
    /// compositor places it and only the size comes back.
    /// </summary>
    public static class WindowBoundsService
    {
        public static void Restore(Window window, WindowBounds bounds, PixelRect workingArea)
        {
            if (bounds == null || bounds.Width <= 0 || bounds.Height <= 0)
                return;
            var width = Math.Min(Math.Max(bounds.Width, window.MinWidth), workingArea.Width);
            var height = Math.Min(Math.Max(bounds.Height, window.MinHeight), workingArea.Height);
            window.Width = width;
            window.Height = height;
            var x = Math.Clamp(bounds.X, workingArea.X, workingArea.Right - (int)width);
            var y = Math.Clamp(bounds.Y, workingArea.Y, workingArea.Bottom - (int)height);
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Position = new PixelPoint(x, y);
            if (bounds.Maximized)
                window.WindowState = WindowState.Maximized;
        }

        public static WindowBounds Capture(Window window, double detailsWidth) =>
            new(window.Position.X, window.Position.Y,
                (int)(window.WindowState == WindowState.Normal ? window.Width : ConfigurationService.MainWindowBounds?.Width ?? window.Width),
                (int)(window.WindowState == WindowState.Normal ? window.Height : ConfigurationService.MainWindowBounds?.Height ?? window.Height),
                window.WindowState == WindowState.Maximized, detailsWidth);
    }
}
