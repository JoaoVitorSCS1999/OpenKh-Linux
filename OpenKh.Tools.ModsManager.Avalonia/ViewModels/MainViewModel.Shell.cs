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

    /// <summary>A theme in Settings → Theme.</summary>
    public record ThemeChoice(string Id, string Name);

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

        private PresetsViewModel _presets;

        /// <summary>The Presets page's view-model (made on first use).</summary>
        public PresetsViewModel Presets => _presets ??= new PresetsViewModel(Ui, this);

        /// <summary>Settings → Interface size, in percent (90-150).</summary>
        public int InterfaceScalePercent
        {
            get => (int)System.Math.Round(Services.InterfaceScale.Value * 100);
            set
            {
                Services.InterfaceScale.Set(value / 100.0);
                OnPropertyChanged();
            }
        }

        public RelayCommand ResetInterfaceScaleCommand => _resetScale ??= new RelayCommand(() =>
        {
            Services.InterfaceScale.Reset();
            OnPropertyChanged(nameof(InterfaceScalePercent));
        });
        private RelayCommand _resetScale;

        /// <summary>Settings → Theme's entries.</summary>
        public System.Collections.Generic.IReadOnlyList<ThemeChoice> ThemeChoices { get; } =
            System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(Services.ThemeService.Themes, t => new ThemeChoice(t.Id, t.Name)));

        public ThemeChoice SelectedThemeChoice
        {
            get => System.Linq.Enumerable.First(ThemeChoices, t => t.Id == Theme);
            set
            {
                if (value == null)
                    return;
                Theme = value.Id;
                OnPropertyChanged();
            }
        }

        public RelayCommand<AppPage> ShowPageCommand => _showPageCommand ??= new RelayCommand<AppPage>(page => CurrentPage = page);
    }
}
