using CommunityToolkit.Mvvm.ComponentModel;
using OpenKh.Tools.ModsManager.Avalonia.Services;

namespace OpenKh.Tools.ModsManager.Avalonia.ViewModels
{
    /// <summary>The set-up wizard (game folders, Panacea, Lua Backend, game data).</summary>
    public partial class SetupWizardViewModel : ObservableObject
    {
        protected readonly IUiServices Ui;

        public SetupWizardViewModel(IUiServices ui) => Ui = ui;
    }
}
