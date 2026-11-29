using Avalonia.Controls;
using Avalonia.Threading;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using System;

namespace OpenKh.Tools.ModsManager.Avalonia.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            // The Build log follows its last line.
            if (DataContext is MainViewModel vm)
                vm.LogLines.CollectionChanged += (_, _) => Dispatcher.UIThread.Post(() => LogScroll.ScrollToEnd());
        }
    }
}
