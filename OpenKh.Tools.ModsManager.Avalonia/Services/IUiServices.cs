using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenKh.Tools.ModsManager.Avalonia.Services
{
    /// <summary>What the view-models need from the windowing side; tests replace it.</summary>
    public interface IUiServices
    {
        Task<bool> AskYesNo(string text, string title);
        Task ShowMessage(string text, string title);
        /// <summary>Opens a URL or a folder with the desktop's default program.</summary>
        void Open(string urlOrPath);
        /// <summary>Starts a program without waiting for it.</summary>
        void Start(System.Diagnostics.ProcessStartInfo command);
        Task<string> PickFile(string title, string filterName, IReadOnlyList<string> extensions);
        Task<string> PickFolder(string title);
        /// <summary>Shows the window of a view-model as a modal dialog; true when it was accepted.</summary>
        Task<bool> ShowDialog(object viewModel);
        /// <summary>Shows the window of a view-model without waiting.</summary>
        void Show(object viewModel);
        void Exit();
        /// <summary>Puts text on the desktop's clipboard.</summary>
        Task SetClipboard(string text);
        /// <summary>Runs an action on the UI thread.</summary>
        Task OnUi(Action action);
    }
}
