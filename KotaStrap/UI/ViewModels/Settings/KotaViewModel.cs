using System.Windows.Input;

using CommunityToolkit.Mvvm.Input;

using KotaStrap.Kota;

namespace KotaStrap.UI.ViewModels.Settings
{
    public class KotaViewModel : NotifyPropertyChangedViewModel
    {
        public ICommand PlayDaHoodCommand => new RelayCommand(KotaMods.LaunchDaHood);

        public ICommand OpenModsFolderCommand => new RelayCommand(() => Process.Start("explorer.exe", Paths.Modifications));

        public IReadOnlyDictionary<int, string> FpsCapOptions => KotaMods.FpsCapOptions;

        public int FpsCap
        {
            get => App.Settings.Prop.KotaFpsCap;
            set => App.Settings.Prop.KotaFpsCap = value;
        }

        public bool FpsBoost
        {
            get => App.Settings.Prop.KotaFpsBoost;
            set
            {
                App.Settings.Prop.KotaFpsBoost = value;
                KotaMods.SetFpsBoost(value);
            }
        }

        public bool CustomTopbar
        {
            get => App.Settings.Prop.KotaTopbar;
            set => App.Settings.Prop.KotaTopbar = value;
        }

        public bool CustomHotbar
        {
            get => App.Settings.Prop.KotaHotbar;
            set => App.Settings.Prop.KotaHotbar = value;
        }

        public bool WindowBranding
        {
            get => App.Settings.Prop.KotaWindowBranding;
            set => App.Settings.Prop.KotaWindowBranding = value;
        }

        public bool ShowSplash
        {
            get => App.Settings.Prop.KotaShowSplash;
            set => App.Settings.Prop.KotaShowSplash = value;
        }
    }
}
