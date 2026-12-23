using OpenKh.Tools.ModsManager.Avalonia.Services;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    /// <summary>Records what the view-models ask the user and answers with fixed values.</summary>
    public sealed class FakeUi : IUiServices
    {
        public bool Answer { get; set; }
        public List<(string Text, string Title)> Questions { get; } = new();
        public List<(string Text, string Title)> Messages { get; } = new();
        public List<string> Opened { get; } = new();
        public List<object> Windows { get; } = new();
        public string FileToPick { get; set; }
        public string FolderToPick { get; set; }

        public Task<bool> AskYesNo(string text, string title)
        {
            Questions.Add((text, title));
            return Task.FromResult(Answer);
        }

        public Task ShowMessage(string text, string title)
        {
            Messages.Add((text, title));
            return Task.CompletedTask;
        }

        public void Open(string urlOrPath) => Opened.Add(urlOrPath);

        public List<System.Diagnostics.ProcessStartInfo> Started { get; } = new();

        public void Start(System.Diagnostics.ProcessStartInfo command) => Started.Add(command);

        public Task<string> PickFile(string title, string filterName, IReadOnlyList<string> extensions) => Task.FromResult(FileToPick);

        public Task<string> PickFolder(string title) => Task.FromResult(FolderToPick);

        /// <summary>Fills a dialog's view-model before it "closes"; returns the dialog result (default: Answer).</summary>
        public Func<object, bool> OnDialog { get; set; }

        public Task<bool> ShowDialog(object viewModel)
        {
            Windows.Add(viewModel);
            return Task.FromResult(OnDialog?.Invoke(viewModel) ?? Answer);
        }

        public void Show(object viewModel) => Windows.Add(viewModel);

        public void Exit() => Opened.Add("exit");

        public string Clipboard { get; private set; }

        public Task SetClipboard(string text)
        {
            Clipboard = text;
            return Task.CompletedTask;
        }

        public Task OnUi(Action action)
        {
            action();
            return Task.CompletedTask;
        }
    }
}
