using Avalonia.Controls;
using OpenKh.Tools.ModsManager.Services;

namespace OpenKh.Tools.ModsManager.Avalonia.Views
{
    public partial class ModsPage : UserControl
    {
        public ModsPage()
        {
            InitializeComponent();
            // The details panel keeps the width the user dragged it to (saved with the window's bounds).
            var saved = ConfigurationService.MainWindowBounds?.DetailsWidth ?? 0;
            if (saved > 0)
            {
                Columns.ColumnDefinitions[0].Width = new GridLength(1, GridUnitType.Star);
                Columns.ColumnDefinitions[2].Width = new GridLength(saved);
            }
        }

        /// <summary>The details panel's current width, saved when the window closes.</summary>
        public double DetailsWidth => DetailsPanel.Bounds.Width;
    }
}
