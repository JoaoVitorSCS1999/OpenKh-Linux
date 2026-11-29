using Avalonia.Controls;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using System;

namespace OpenKh.Tools.ModsManager.Avalonia.Views
{
    public partial class BuildLogPage : UserControl
    {
        public BuildLogPage() => InitializeComponent();

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            // The Build log follows its last line.
            if (DataContext is MainViewModel vm)
                vm.LogLines.CollectionChanged += (_, _) =>
                {
                    if (vm.LogLines.Count > 0)
                        LogList.ScrollIntoView(vm.LogLines.Count - 1);
                };
        }
    }
}
