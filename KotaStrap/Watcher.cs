using KotaStrap.AppData;
using KotaStrap.Integrations;
using KotaStrap.Models;

namespace KotaStrap
{
    public class Watcher : IDisposable
    {
        private readonly InterProcessLock _lock = new("Watcher");

        private readonly WatcherData? _watcherData;
        
        private readonly NotifyIconWrapper? _notifyIcon;

        public readonly ActivityWatcher? ActivityWatcher;

        public readonly DiscordRichPresence? RichPresence;

        private readonly Kota.KotaWindowBranding? _windowBranding;

        private readonly CancellationTokenSource _brandingCancel = new();

        private readonly UI.Elements.Kota.KotaWatermarkWindow? _watermark;

        private readonly UI.Elements.Kota.KotaInputOverlayWindow? _inputOverlay;

        public Watcher()
        {
            const string LOG_IDENT = "Watcher";

            if (!_lock.IsAcquired)
            {
                App.Logger.WriteLine(LOG_IDENT, "Watcher instance already exists");
                return;
            }

            string? watcherDataArg = App.LaunchSettings.WatcherFlag.Data;

            if (String.IsNullOrEmpty(watcherDataArg))
            {
#if DEBUG
                string path = new RobloxPlayerData().ExecutablePath;
                if (!File.Exists(path))
                    throw new ApplicationException("Roblox player is not been installed");

                using var gameClientProcess = Process.Start(path);

                _watcherData = new() { ProcessId = gameClientProcess.Id };
#else
                throw new Exception("Watcher data not specified");
#endif
            }
            else
            {
                _watcherData = JsonSerializer.Deserialize<WatcherData>(Encoding.UTF8.GetString(Convert.FromBase64String(watcherDataArg)));
            }

            if (_watcherData is null)
                throw new Exception("Watcher data is invalid");

            if (App.Settings.Prop.EnableActivityTracking)
            {
                ActivityWatcher = new(_watcherData.LogFile);

                if (App.Settings.Prop.UseDisableAppPatch)
                {
                    ActivityWatcher.OnAppClose += delegate
                    {
                        App.Logger.WriteLine(LOG_IDENT, "Received desktop app exit, closing Roblox");
                        using var process = Process.GetProcessById(_watcherData.ProcessId);
                        process.CloseMainWindow();
                    };
                }

                if (App.Settings.Prop.UseDiscordRichPresence)
                    RichPresence = new(ActivityWatcher);
            }

            // KotaStrap banner in the corner of the Roblox window
            if (App.Settings.Prop.KotaWatermark || StaticContent.WatermarkLocked)
            {
                try
                {
                    _watermark = new(_watcherData.ProcessId, App.Settings.Prop.KotaWatermarkCorner);
                    _watermark.Start();
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException(LOG_IDENT, ex);
                }
            }

            // keystrokes + mouse/CPS overlay
            if (App.Settings.Prop.KotaInputOverlay)
            {
                try
                {
                    _inputOverlay = new(_watcherData.ProcessId, App.Settings.Prop.KotaInputOverlayCorner);
                    _inputOverlay.Start();
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException(LOG_IDENT, ex);
                }
            }

            if (App.Settings.Prop.KotaWindowBranding)
                _windowBranding = new(_watcherData.ProcessId);

            _notifyIcon = new(this);
        }

        public void KillRobloxProcess() => CloseProcess(_watcherData!.ProcessId, true);

        public void CloseProcess(int pid, bool force = false)
        {
            const string LOG_IDENT = "Watcher::CloseProcess";

            try
            {
                using var process = Process.GetProcessById(pid);

                App.Logger.WriteLine(LOG_IDENT, $"Killing process '{process.ProcessName}' (pid={pid}, force={force})");

                if (process.HasExited)
                {
                    App.Logger.WriteLine(LOG_IDENT, $"PID {pid} has already exited");
                    return;
                }

                if (force)
                    process.Kill();
                else
                    process.CloseMainWindow();
            }
            catch (Exception ex)
            {
                App.Logger.WriteLine(LOG_IDENT, $"PID {pid} could not be closed");
                App.Logger.WriteException(LOG_IDENT, ex);
            }
        }

        public async Task Run()
        {
            const string LOG_IDENT = "Watcher::Run";

            if (!_lock.IsAcquired || _watcherData is null)
                return;

            ActivityWatcher?.Start();

            // "Roblox with KotaStrap" title + KotaStrap icon on the Roblox window
            if (_windowBranding is not null)
                _ = Task.Run(() => _windowBranding.Run(_brandingCancel.Token));

            int trackedPid = _watcherData.ProcessId;
            DateTime started = DateTime.UtcNow;
            DateTime? windowLostAt = null;
            bool hadWindow = false;

            while (true)
            {
                bool alive = Utilities.GetProcessesSafe().Any(x => x.Id == trackedPid);

                if (!alive)
                {
                    // Roblox's desktop app can hand the game to another Roblox process and exit - follow it
                    int handoff = Kota.KotaMods.FindHandoffTarget(trackedPid);

                    if (handoff == 0 && (DateTime.UtcNow - started).TotalSeconds < 20)
                    {
                        // the other process may not have opened its window yet
                        await Task.Delay(1000);
                        handoff = Kota.KotaMods.FindHandoffTarget(trackedPid);

                        if (handoff == 0)
                            continue;
                    }

                    if (handoff == 0)
                        break;

                    App.Logger.WriteLine(LOG_IDENT, $"Roblox handed off from PID {trackedPid} to PID {handoff}, following it");
                    trackedPid = handoff;
                    hadWindow = false;
                    windowLostAt = null;

                    if (_windowBranding is not null)
                        _windowBranding.ProcessId = handoff;

                    _watermark?.Dispatcher.Invoke(() => _watermark.ProcessId = handoff);
                    _inputOverlay?.Dispatcher.Invoke(() => _inputOverlay.ProcessId = handoff);

                    continue;
                }

                // the Roblox app can keep running in the tray after the game window closes - treat that as closed
                bool hasWindow = Kota.KotaRobloxWindow.Find(trackedPid) != IntPtr.Zero;

                if (hasWindow)
                {
                    hadWindow = true;
                    windowLostAt = null;
                }
                else if (hadWindow)
                {
                    windowLostAt ??= DateTime.UtcNow;

                    if ((DateTime.UtcNow - windowLostAt.Value).TotalSeconds > 10)
                        break;
                }

                await Task.Delay(1000);
            }

            if (_watcherData.AutoclosePids is not null)
            {
                foreach (int pid in _watcherData.AutoclosePids)
                    CloseProcess(pid);
            }

            if (App.LaunchSettings.TestModeFlag.Active)
                Process.Start(Paths.Process, "-settings -testmode");
        }

        public void Dispose()
        {
            App.Logger.WriteLine("Watcher::Dispose", "Disposing Watcher");

            _notifyIcon?.Dispose();
            RichPresence?.Dispose();

            _brandingCancel.Cancel();

            try
            {
                _watermark?.Dispatcher.Invoke(_watermark.Stop);
                _inputOverlay?.Dispatcher.Invoke(_inputOverlay.Stop);
            }
            catch (Exception ex)
            {
                App.Logger.WriteException("Watcher::Dispose", ex);
            }
            _windowBranding?.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
