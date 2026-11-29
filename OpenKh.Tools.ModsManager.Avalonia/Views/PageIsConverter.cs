using Avalonia.Data.Converters;
using OpenKh.Tools.ModsManager.Avalonia.ViewModels;
using System;
using System.Globalization;

namespace OpenKh.Tools.ModsManager.Avalonia.Views
{
    /// <summary>True when the current page is the one given as the parameter (sidebar items).</summary>
    public class PageIsConverter : IValueConverter
    {
        public static readonly PageIsConverter Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is AppPage page && parameter is AppPage wanted && page == wanted;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true && parameter is AppPage wanted ? wanted : global::Avalonia.Data.BindingOperations.DoNothing;
    }
}
