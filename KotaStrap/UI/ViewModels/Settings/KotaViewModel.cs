using System.Windows;
using System.Windows.Input;

using CommunityToolkit.Mvvm.Input;

using KotaStrap.Kota;
using KotaStrap.Models.SettingTasks;

namespace KotaStrap.UI.ViewModels.Settings
{
    public class KotaViewModel : NotifyPropertyChangedViewModel
    {
        public ICommand PlayDaHoodCommand => new RelayCommand(KotaMods.LaunchDaHood);

        public ICommand OpenModsFolderCommand => new RelayCommand(() => Process.Start("explorer.exe", Paths.Modifications));

        public ICommand CleanLogsCommand => new RelayCommand(CleanLogs);

        private void CleanLogs()
        {
            var (files, bytes) = KotaMods.CleanRobloxLogs();

            Frontend.ShowMessageBox(files == 0
                ? "No Roblox logs to clean."
                : $"Deleted {files} Roblox log files and freed {bytes / 1024.0 / 1024.0:0.#} MB.",
                MessageBoxImage.Information);
        }

        #region FPS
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

                // FPS Boost flips some of the graphics switches below
                OnPropertyChanged(nameof(FreezeLighting));
                OnPropertyChanged(nameof(NoGrass));
                OnPropertyChanged(nameof(LowDetailMeshes));
            }
        }
        #endregion

        #region Graphics (allowlisted FastFlags)
        public IEnumerable<GraphicsApi> GraphicsApis { get; } = Enum.GetValues<GraphicsApi>();

        public GraphicsApi SelectedGraphicsApi
        {
            get => KotaMods.GetGraphicsApi();
            set => KotaMods.SetGraphicsApi(value);
        }

        public IReadOnlyDictionary<int, string> QualityLevelOptions => KotaMods.QualityLevelOptions;

        public int QualityLevel
        {
            get => KotaMods.GetQualityLevel();
            set => KotaMods.SetQualityLevel(value);
        }

        public bool GraySky
        {
            get => KotaMods.IsOn(KotaMods.Flags.GraySky);
            set => KotaMods.SetOn(KotaMods.Flags.GraySky, value);
        }

        public bool FreezeLighting
        {
            get => KotaMods.IsOn(KotaMods.Flags.PauseVoxelizer);
            set => KotaMods.SetOn(KotaMods.Flags.PauseVoxelizer, value);
        }

        public bool NoGrass
        {
            get => KotaMods.GetNoGrass();
            set => KotaMods.SetNoGrass(value);
        }

        public bool StillGrass
        {
            get => KotaMods.GetStillGrass();
            set => KotaMods.SetStillGrass(value);
        }

        public bool LowDetailMeshes
        {
            get => KotaMods.GetLowDetailMeshes();
            set => KotaMods.SetLowDetailMeshes(value);
        }
        #endregion

        #region Mods
        public EnumModPresetTask<Enums.CursorType> CursorTask => KotaPresets.CursorTask;

        public EnumModPresetTask<ShiftLockCursor> ShiftLockTask => KotaPresets.ShiftLockTask;

        public EnumModPresetTask<SkyboxType> SkyboxTask => KotaPresets.SkyboxTask;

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
        #endregion

        #region KotaStrap
        public bool WindowBranding
        {
            get => App.Settings.Prop.KotaWindowBranding;
            set => App.Settings.Prop.KotaWindowBranding = value;
        }

        public bool WatermarkLocked => StaticContent.WatermarkLocked;

        public bool WatermarkCanToggle => !StaticContent.WatermarkLocked;

        public bool Watermark
        {
            get => StaticContent.WatermarkLocked || App.Settings.Prop.KotaWatermark;
            set => App.Settings.Prop.KotaWatermark = value;
        }

        public IEnumerable<WatermarkCorner> WatermarkCorners { get; } = Enum.GetValues<WatermarkCorner>();

        public WatermarkCorner SelectedWatermarkCorner
        {
            get => App.Settings.Prop.KotaWatermarkCorner;
            set => App.Settings.Prop.KotaWatermarkCorner = value;
        }

        public bool InputOverlay
        {
            get => App.Settings.Prop.KotaInputOverlay;
            set => App.Settings.Prop.KotaInputOverlay = value;
        }

        public WatermarkCorner SelectedInputOverlayCorner
        {
            get => App.Settings.Prop.KotaInputOverlayCorner;
            set => App.Settings.Prop.KotaInputOverlayCorner = value;
        }

        public bool ShowSplash
        {
            get => App.Settings.Prop.KotaShowSplash;
            set => App.Settings.Prop.KotaShowSplash = value;
        }
        #endregion
    }
}
