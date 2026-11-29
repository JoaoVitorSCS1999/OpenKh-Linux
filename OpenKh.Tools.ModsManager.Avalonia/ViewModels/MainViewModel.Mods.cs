using CommunityToolkit.Mvvm.Input;
using OpenKh.Tools.ModsManager.Services;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace OpenKh.Tools.ModsManager.Avalonia.ViewModels
{
    /// <summary>The mod list: order is the Build priority, the ticked ones are the enabled mods.</summary>
    public partial class MainViewModel
    {
        private ModViewModel _selectedValue;

        public ObservableCollection<ModViewModel> ModsList { get; } = new();

        private string _searchText = "";

        /// <summary>The mods shown: <see cref="ModsList"/> filtered by <see cref="SearchText"/>, in the same order.</summary>
        public ObservableCollection<ModViewModel> VisibleMods { get; } = new();

        /// <summary>Filters the shown mods by name or author; never changes the order or the enabled mods.</summary>
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (!SetProperty(ref _searchText, value ?? ""))
                    return;
                OnPropertyChanged(nameof(IsFiltering));
                RebuildVisibleMods();
                NotifyModCommands();
            }
        }

        /// <summary>While filtering, reordering is off: a move past hidden mods would change priority unseen.</summary>
        public bool IsFiltering => !string.IsNullOrWhiteSpace(SearchText);

        private bool Matches(ModViewModel mod)
        {
            if (!IsFiltering)
                return true;
            var text = SearchText.Trim();
            return (mod.Name ?? "").Contains(text, StringComparison.OrdinalIgnoreCase)
                || (mod.Author ?? "").Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        private void RebuildVisibleMods()
        {
            var selected = SelectedValue;
            VisibleMods.Clear();
            foreach (var mod in ModsList.Where(Matches))
                VisibleMods.Add(mod);
            if (selected != null && VisibleMods.Contains(selected))
                SelectedValue = selected;
        }

        private void OnModsListChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Without a filter the shown list mirrors each change (keeps the list's selection and scroll).
            if (IsFiltering)
            {
                RebuildVisibleMods();
                return;
            }
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add when e.NewItems.Count == 1:
                    VisibleMods.Insert(e.NewStartingIndex, (ModViewModel)e.NewItems[0]);
                    break;
                case NotifyCollectionChangedAction.Remove when e.OldItems.Count == 1:
                    VisibleMods.RemoveAt(e.OldStartingIndex);
                    break;
                case NotifyCollectionChangedAction.Move when e.NewItems.Count == 1:
                    VisibleMods.Move(e.OldStartingIndex, e.NewStartingIndex);
                    break;
                case NotifyCollectionChangedAction.Replace when e.NewItems.Count == 1:
                    VisibleMods[e.NewStartingIndex] = (ModViewModel)e.NewItems[0];
                    break;
                default:
                    RebuildVisibleMods();
                    break;
            }
        }

        public RelayCommand MoveTopCommand { get; private set; }
        public RelayCommand MoveUpCommand { get; private set; }
        public RelayCommand MoveDownCommand { get; private set; }
        public AsyncRelayCommand RemoveModCommand { get; private set; }
        public RelayCommand OpenModFolderCommand { get; private set; }
        public RelayCommand ToggleSelectedCommand { get; private set; }

        public ModViewModel SelectedValue
        {
            get => _selectedValue;
            set
            {
                SetProperty(ref _selectedValue, value);
                OnPropertyChanged(nameof(IsModSelected));
                OnPropertyChanged(nameof(IsModUnselected));
                NotifyModCommands();
            }
        }

        public bool IsModSelected => SelectedValue != null;
        public bool IsModUnselected => SelectedValue == null;

        partial void InitializeMods()
        {
            ModsList.CollectionChanged += OnModsListChanged;
            MoveTopCommand = new RelayCommand(() => Move(0), () => !IsFiltering && SelectedIndex > 0);
            MoveUpCommand = new RelayCommand(() => Move(SelectedIndex - 1), () => !IsFiltering && SelectedIndex > 0);
            MoveDownCommand = new RelayCommand(() => Move(SelectedIndex + 1), () => !IsFiltering && SelectedIndex >= 0 && SelectedIndex < ModsList.Count - 1);
            RemoveModCommand = new AsyncRelayCommand(RemoveSelected, () => IsModSelected);
            OpenModFolderCommand = new RelayCommand(() => Ui.Open(SelectedValue.Path), () => IsModSelected);
            ToggleSelectedCommand = new RelayCommand(() => SelectedValue.Enabled = !SelectedValue.Enabled, () => IsModSelected);
            InitializeInstall();
            InitializeBuild();
        }

        /// <summary>The update check started by the last game change (it runs in the background).</summary>
        public Task UpdatesChecked { get; private set; } = Task.CompletedTask;

        partial void OnGameChangedMods()
        {
            ReloadModsList();
            if (ModsList.Count > 0)
                UpdatesChecked = FetchUpdates();
        }

        public void ReloadModsList()
        {
            ModsList.Clear();
            if (Directory.Exists(ConfigurationService.InstalledModsPath))
            {
                foreach (var model in ModsService.GetMods(ModsService.Mods))
                    ModsList.Add(NewModViewModel(model));
            }
            SelectedValue = null;
        }

        /// <summary>The enabled mods in list order become the game's enabled list.</summary>
        public void ModEnableStateChanged() =>
            ConfigurationService.EnabledMods = ModsList.Where(m => m.Enabled).Select(m => m.Source).ToList();

        private int SelectedIndex => SelectedValue == null ? -1 : ModsList.IndexOf(SelectedValue);

        private void Move(int newIndex)
        {
            var item = SelectedValue;
            ModsList.Move(ModsList.IndexOf(item), newIndex);
            SelectedValue = item;
            ModEnableStateChanged();
        }

        private async Task RemoveSelected()
        {
            var mod = SelectedValue;
            if (!await Ui.AskYesNo($"Do you want to delete the mod '{mod.Source}'?", $"Remove mod {mod.Source}"))
                return;
            await ModsService.CleanModFiles(mod.Path);
            ModsList.Remove(mod);
            SelectedValue = null;
            ModEnableStateChanged();
        }

        private void NotifyModCommands()
        {
            MoveTopCommand?.NotifyCanExecuteChanged();
            MoveUpCommand?.NotifyCanExecuteChanged();
            MoveDownCommand?.NotifyCanExecuteChanged();
            RemoveModCommand?.NotifyCanExecuteChanged();
            OpenModFolderCommand?.NotifyCanExecuteChanged();
            ToggleSelectedCommand?.NotifyCanExecuteChanged();
        }
    }
}
