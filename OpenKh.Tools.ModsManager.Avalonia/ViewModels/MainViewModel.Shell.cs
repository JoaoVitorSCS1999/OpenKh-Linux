using CommunityToolkit.Mvvm.Input;

namespace OpenKh.Tools.ModsManager.Avalonia.ViewModels
{
    /// <summary>The main window's pages, one per sidebar item.</summary>
    public enum AppPage
    {
        Mods,
        Presets,
        BuildLog,
        Settings,
    }

    public partial class MainViewModel
    {
        private AppPage _currentPage = AppPage.Mods;
        private RelayCommand<AppPage> _showPageCommand;

        /// <summary>The page the main window shows (sidebar).</summary>
        public AppPage CurrentPage
        {
            get => _currentPage;
            set
            {
                if (SetProperty(ref _currentPage, value))
                    OnPageShown(value);
            }
        }

        partial void OnPageShown(AppPage page);

        public RelayCommand<AppPage> ShowPageCommand => _showPageCommand ??= new RelayCommand<AppPage>(page => CurrentPage = page);
    }
}
