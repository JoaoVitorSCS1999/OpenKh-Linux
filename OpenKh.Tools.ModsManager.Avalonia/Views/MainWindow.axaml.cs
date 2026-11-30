using Avalonia.Controls;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using OpenKh.Tools.ModsManager.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace OpenKh.Tools.ModsManager.Avalonia.Views
{
    public partial class MainWindow : ScaledWindow
    {
        // One instance per page, so a page keeps its state (selection, scroll) while another is shown.
        private readonly Dictionary<AppPage, Control> _pages = new();
        private MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();
            WindowBoundsService.NormalBounds normal = null;
            Opened += (_, _) =>
            {
                var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
                if (screen != null)
                    WindowBoundsService.Restore(this, ConfigurationService.MainWindowBounds, screen.WorkingArea, screen.Scaling);
                normal = new WindowBoundsService.NormalBounds(this);
            };
            Closing += (_, _) => ConfigurationService.MainWindowBounds = WindowBoundsService.Capture(this,
                _pages.TryGetValue(AppPage.Mods, out var mods) && mods is ModsPage page && page.DetailsWidth > 0
                    ? page.DetailsWidth : ConfigurationService.MainWindowBounds?.DetailsWidth ?? 0,
                normal ?? new WindowBoundsService.NormalBounds(this));
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            if (_vm != null)
                _vm.PropertyChanged -= OnViewModelChanged;
            _vm = DataContext as MainViewModel;
            _pages.Clear();
            if (_vm == null)
                return;
            _vm.PropertyChanged += OnViewModelChanged;
            ShowPage(_vm.CurrentPage);
        }

        private void OnViewModelChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.CurrentPage))
                ShowPage(_vm.CurrentPage);
        }

        private void ShowPage(AppPage page)
        {
            if (!_pages.TryGetValue(page, out var control))
            {
                control = page switch
                {
                    AppPage.Presets => new PresetsPage(),
                    AppPage.BuildLog => new BuildLogPage(),
                    AppPage.Settings => new SettingsPage(),
                    _ => new ModsPage(),
                };
                _pages[page] = control;
            }
            PageHost.Content = control;
        }
    }
}
