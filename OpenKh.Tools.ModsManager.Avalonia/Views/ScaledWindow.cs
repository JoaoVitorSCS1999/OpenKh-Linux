using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using System;

namespace OpenKh.Tools.ModsManager.Avalonia.Views
{
    /// <summary>
    /// A window whose content follows the interface size (<see cref="InterfaceScale"/>): its content is wrapped in a
    /// <see cref="LayoutTransformControl"/>, and Ctrl + / Ctrl − / Ctrl 0 change the size in any window.
    /// </summary>
    public class ScaledWindow : Window
    {
        protected override Type StyleKeyOverride => typeof(Window);

        public ScaledWindow()
        {
            AddHandler(KeyDownEvent, OnScaleKey, handledEventsToo: false);
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == ContentProperty && change.NewValue is Control content and not ScaledContent)
            {
                var wrapper = new ScaledContent { LayoutTransform = InterfaceScale.CreateTransform() };
                Content = wrapper;
                wrapper.Child = content;
            }
        }

        private static void OnScaleKey(object sender, KeyEventArgs e)
        {
            // Shift is allowed: on most keyboards "+" is Shift+= (Ctrl+Shift+= is "Ctrl +").
            if ((e.KeyModifiers & ~KeyModifiers.Shift) != KeyModifiers.Control)
                return;
            switch (e.Key)
            {
                case Key.OemPlus or Key.Add:
                    InterfaceScale.Step(+1);
                    break;
                case Key.OemMinus or Key.Subtract:
                    InterfaceScale.Step(-1);
                    break;
                case Key.D0 or Key.NumPad0:
                    InterfaceScale.Reset();
                    break;
                default:
                    return;
            }
            e.Handled = true;
        }

        /// <summary>The wrapper around a <see cref="ScaledWindow"/>'s content.</summary>
        public class ScaledContent : LayoutTransformControl
        {
        }
    }
}
