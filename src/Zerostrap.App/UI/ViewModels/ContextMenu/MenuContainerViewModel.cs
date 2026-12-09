using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Zerostrap.UI.Chat
{
    public class MenuContainerViewModel : ObservableObject
    {
        private double _saturation = App.Settings.Prop.Saturation;
        private double _contrast = App.Settings.Prop.Contrast;
        private double _colorTemperature = App.Settings.Prop.ColorTemperature;

        public double Saturation
        {
            get => _saturation;
            set
            {
                double clamped = Math.Clamp(value, 0, 200);
                if (SetProperty(ref _saturation, clamped))
                {
                    App.Settings.Prop.Saturation = clamped;
                    App.Settings.SaveDeferred();
                    OnPropertyChanged(nameof(SaturationDisplay));
                    Zerostrap.Utility.ScreenColorEffect.ApplyConfigured();
                }
            }
        }

        public string SaturationDisplay =>
            Saturation == 100
                ? "Disabled"
                : $"{Saturation:0}";

        public double Contrast
        {
            get => _contrast;
            set
            {
                double clamped = Math.Clamp(value, 0, 200);
                if (SetProperty(ref _contrast, clamped))
                {
                    App.Settings.Prop.Contrast = clamped;
                    App.Settings.SaveDeferred();
                    OnPropertyChanged(nameof(ContrastDisplay));
                    Zerostrap.Utility.ScreenColorEffect.ApplyConfigured();
                }
            }
        }

        public string ContrastDisplay =>
            Contrast == 100
                ? "Disabled"
                : $"{Contrast:0}";

        public double ColorTemperature
        {
            get => _colorTemperature;
            set
            {
                double clamped = Math.Clamp(value, -100, 100);
                if (SetProperty(ref _colorTemperature, clamped))
                {
                    App.Settings.Prop.ColorTemperature = clamped;
                    App.Settings.SaveDeferred();
                    OnPropertyChanged(nameof(ColorTemperatureDisplay));
                    Zerostrap.Utility.ScreenColorEffect.ApplyConfigured();
                }
            }
        }

        public string ColorTemperatureDisplay =>
            ColorTemperature == 0
                ? "Disabled"
                : $"{ColorTemperature:0}";
    }
}
