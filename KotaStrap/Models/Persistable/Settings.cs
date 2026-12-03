using System.Collections.ObjectModel;

namespace KotaStrap.Models.Persistable
{
    public class Settings
    {
        // kotastrap configuration
        public BootstrapperStyle BootstrapperStyle { get; set; } = BootstrapperStyle.KotaDialog;
        public BootstrapperIcon BootstrapperIcon { get; set; } = BootstrapperIcon.IconKotaStrap;
        public string BootstrapperTitle { get; set; } = App.ProjectName;
        public string BootstrapperIconCustomLocation { get; set; } = "";
        public Theme Theme { get; set; } = Theme.Dark;
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool DeveloperMode { get; set; } = false;
        public bool CheckForUpdates { get; set; } = true;
        public bool ConfirmLaunches { get; set; } = false;
        public string Locale { get; set; } = "nil";
        public bool UseFastFlagManager { get; set; } = true;
        public bool WPFSoftwareRender { get; set; } = false;
        public bool EnableAnalytics { get; set; } = false;
        public bool BackgroundUpdatesEnabled { get; set; } = false;
        public bool DebugDisableVersionPackageCleanup { get; set; } = false;
        public string? SelectedCustomTheme { get; set; } = null;
        public WebEnvironment WebEnvironment { get; set; } = WebEnvironment.Production;
        public bool ShowNewsfeed { get; set; } = false;

        // integration configuration
        public bool EnableActivityTracking { get; set; } = true;
        public bool UseDiscordRichPresence { get; set; } = true;
        public bool HideRPCButtons { get; set; } = true;
        public bool ShowAccountOnRichPresence { get; set; } = false;
        public bool ShowServerDetails { get; set; } = false;
        public ObservableCollection<CustomIntegration> CustomIntegrations { get; set; } = new();

        // KotaStrap configuration
        public bool KotaShowSplash { get; set; } = true;
        public bool KotaStyleMigrated { get; set; } = false;
        public bool KotaWatermarkCornerMigrated { get; set; } = false;
        public int KotaFpsCap { get; set; } = 0; // 0 = leave Roblox's own setting alone
        public bool KotaFpsBoost { get; set; } = false;
        public bool KotaTopbar { get; set; } = true;
        public bool KotaHotbar { get; set; } = true;
        public bool KotaWindowBranding { get; set; } = true;
        public bool KotaWatermark { get; set; } = true;
        public WatermarkCorner KotaWatermarkCorner { get; set; } = WatermarkCorner.TopLeft;
        public bool KotaInputOverlay { get; set; } = false;
        public WatermarkCorner KotaInputOverlayCorner { get; set; } = WatermarkCorner.BottomLeft;

        // mod preset configuration
        public bool UseDisableAppPatch { get; set; } = false;
    }
}
