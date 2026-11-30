using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using OpenKh.Tools.ModsManager.Avalonia.Services;
using OpenKh.Tools.ModsManager.Avalonia.Views;
using OpenKh.Tools.ModsManager.Services;
using Xunit;

namespace OpenKh.Tests.ModsManager.Avalonia
{
    [Collection("Install")]
    public class InterfaceScaleTest
    {
        private static T OnUi<T>(Func<T> f) => MainWindowTest.Session.Dispatch(f, CancellationToken.None).Result;

        [Fact]
        public void Step_ClampsAndPersists()
        {
            var (max, min, saved) = OnUi(() =>
            {
                InterfaceScale.Reset();
                for (var i = 0; i < 6; i++) InterfaceScale.Step(+1);
                var hi = InterfaceScale.Value;
                for (var i = 0; i < 7; i++) InterfaceScale.Step(-1);
                var lo = InterfaceScale.Value;
                var s = ConfigurationService.InterfaceScale;
                InterfaceScale.Reset();
                return (hi, lo, s);
            });
            Assert.Equal(1.5, max);
            Assert.Equal(0.9, min);
            Assert.Equal(0.9, saved);
        }

        [Fact]
        public void CtrlPlus_ScalesWindowContent()
        {
            var (before, after, reset) = OnUi(() =>
            {
                InterfaceScale.Reset();
                var box = new Border { Width = 100, Height = 100 };
                var window = new ScaledWindow { Content = new StackPanel { Children = { box } }, Width = 400, Height = 400 };
                window.Show();
                Size Size() { window.UpdateLayout(); var b = box.TransformToVisual(window)!.Value.Transform(new Point(100, 100)) - box.TransformToVisual(window)!.Value.Transform(new Point(0, 0)); return new Size(b.X, b.Y); }
                var s1 = Size();
                window.KeyPressQwerty(PhysicalKey.Equal, RawInputModifiers.Control);
                var s2 = Size();
                window.KeyPressQwerty(PhysicalKey.Digit0, RawInputModifiers.Control);
                var s3 = Size();
                window.Close();
                return (s1, s2, s3);
            });
            Assert.Equal(new Size(100, 100), before);
            Assert.Equal(110, after.Width, 3);
            Assert.Equal(new Size(100, 100), reset);
        }

        [Fact]
        public void CtrlShiftEquals_AlsoEnlarges()
        {
            var value = OnUi(() =>
            {
                InterfaceScale.Reset();
                var window = new ScaledWindow { Content = new Border(), Width = 200, Height = 200 };
                window.Show();
                window.KeyPressQwerty(PhysicalKey.Equal, RawInputModifiers.Control | RawInputModifiers.Shift);
                var v = InterfaceScale.Value;
                window.Close();
                InterfaceScale.Reset();
                return v;
            });
            Assert.Equal(1.1, value, 3);
        }

        [Fact]
        public void SettingsPercent_FollowsShortcutChanges()
        {
            var (percent, raised) = OnUi(() =>
            {
                InterfaceScale.Reset();
                var vm = new OpenKh.Tools.ModsManager.Avalonia.ViewModels.MainViewModel(new FakeUi());
                var changed = false;
                vm.PropertyChanged += (_, e) => changed |= e.PropertyName == "InterfaceScalePercent";
                InterfaceScale.Step(+1);
                var p = vm.InterfaceScalePercent;
                InterfaceScale.Reset();
                return (p, changed);
            });
            Assert.Equal(110, percent);
            Assert.True(raised);
        }

        [Fact]
        public void Popup_ContentIsScaled()
        {
            var width = OnUi(() =>
            {
                InterfaceScale.Set(1.5);
                var box = new Border { Width = 100, Height = 20 };
                var popup = new global::Avalonia.Controls.Primitives.Popup { Child = box };
                var window = new ScaledWindow { Content = new Panel { Children = { popup } }, Width = 400, Height = 400 };
                window.Show();
                popup.IsOpen = true;
                popup.Child!.UpdateLayout();
                var root = TopLevel.GetTopLevel(box)!;
                root.UpdateLayout();
                var w = box.TransformToVisual(root)!.Value.Transform(new Point(100, 0)).X - box.TransformToVisual(root)!.Value.Transform(new Point(0, 0)).X;
                popup.IsOpen = false;
                window.Close();
                InterfaceScale.Reset();
                return w;
            });
            Assert.Equal(150, width, 3);
        }
    }
}
