using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace OpenKh.Tools.ModsManager.Avalonia.Services
{
    public sealed class AvaloniaUi : IUiServices
    {
        private readonly IClassicDesktopStyleApplicationLifetime _desktop;

        public AvaloniaUi(IClassicDesktopStyleApplicationLifetime desktop) => _desktop = desktop;

        // Dialogs belong to the topmost open window of the app.
        private Window Owner => _desktop.Windows.LastOrDefault(w => w.IsActive) ?? _desktop.MainWindow;

        public Task<bool> AskYesNo(string text, string title) =>
            new MessageDialog(text, title, yesNo: true).ShowDialog<bool>(Owner);

        public Task ShowMessage(string text, string title) =>
            new MessageDialog(text, title, yesNo: false).ShowDialog<bool>(Owner);

        public void Open(string urlOrPath)
        {
            var start = OperatingSystem.IsWindows()
                ? new ProcessStartInfo(urlOrPath) { UseShellExecute = true }
                : new ProcessStartInfo("xdg-open", urlOrPath);
            Process.Start(start)?.Dispose();
        }

        public async Task<string> PickFile(string title, string filterName, IReadOnlyList<string> extensions)
        {
            var files = await Owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = title,
                FileTypeFilter = new[] { new FilePickerFileType(filterName) { Patterns = extensions.Select(e => "*." + e).ToList() } },
            });
            return files.FirstOrDefault()?.TryGetLocalPath();
        }

        public async Task<string> PickFolder(string title)
        {
            var folders = await Owner.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = title });
            return folders.FirstOrDefault()?.TryGetLocalPath();
        }

        public async Task<bool> ShowDialog(object viewModel)
        {
            var window = ViewLocator.WindowFor(viewModel);
            return await window.ShowDialog<bool?>(Owner) == true;
        }

        public void Show(object viewModel) => ViewLocator.WindowFor(viewModel).Show(Owner);

        public void Exit() => _desktop.Shutdown();

        public Task OnUi(Action action) => Dispatcher.UIThread.InvokeAsync(action).GetTask();
    }
}
