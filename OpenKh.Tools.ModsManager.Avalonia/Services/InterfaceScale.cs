using Avalonia;
using Avalonia.Media;
using OpenKh.Tools.ModsManager.Services;
using System;

namespace OpenKh.Tools.ModsManager.Avalonia.Services
{
    /// <summary>
    /// The interface size (Settings → Interface size, Ctrl + / Ctrl − / Ctrl 0): one factor, 0.9 to 1.5, applied to
    /// every window's content (<see cref="Views.ScaledWindow"/>); popups inherit it (Styles/Controls.axaml).
    /// </summary>
    public static class InterfaceScale
    {
        public const double StepSize = 0.1;
        private static double _value = double.NaN;

        public static double Value
        {
            get
            {
                if (double.IsNaN(_value))
                    _value = ConfigurationService.InterfaceScale;
                return _value;
            }
        }

        public static event Action Changed;

        public static void Set(double value)
        {
            var clamped = UiSettings.ClampScale(value);
            ConfigurationService.InterfaceScale = clamped;
            if (clamped == Value)
                return;
            _value = clamped;
            Changed?.Invoke();
        }

        public static void Step(int direction) => Set(Value + Math.Sign(direction) * StepSize);

        public static void Reset() => Set(1.0);

        private static ScaleTransform _transform;

        /// <summary>The one transform every scaled window and popup uses; it follows <see cref="Value"/>.</summary>
        public static ScaleTransform CreateTransform()
        {
            if (_transform == null)
            {
                _transform = new ScaleTransform(Value, Value);
                Changed += () =>
                {
                    _transform.ScaleX = Value;
                    _transform.ScaleY = Value;
                };
            }
            return _transform;
        }
    }
}
