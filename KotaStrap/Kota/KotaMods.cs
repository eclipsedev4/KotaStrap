using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace KotaStrap.Kota
{
    /// <summary>
    /// KotaStrap's built-in mods: FPS settings and the black &amp; white Kota topbar / hotbar.
    /// </summary>
    public static class KotaMods
    {
        private const string LOG_IDENT_CLASS = "KotaMods";

        // Roblox client folders that hold the topbar and hotbar (backpack) images.
        // Whatever PNGs the installed Roblox version actually ships in these folders get restyled,
        // so this keeps working when Roblox renames or adds icons.
        public static readonly string[] TopbarFolders = { @"content\textures\ui\TopBar" };
        public static readonly string[] HotbarFolders = { @"content\textures\ui\Backpack" };

        // Frame rate options shown in the Kota page. 0 = leave Roblox's in-game setting alone.
        public static readonly IReadOnlyDictionary<int, string> FpsCapOptions = new Dictionary<int, string>
        {
            { 0, "Roblox default" },
            { 60, "60 FPS" },
            { 120, "120 FPS" },
            { 144, "144 FPS" },
            { 165, "165 FPS" },
            { 240, "240 FPS" },
            { 360, "360 FPS" },
            { 9999, "Uncapped" },
        };

        private static string GeneratedManifestPath => Path.Combine(Paths.Base, "KotaGeneratedMods.json");

        private static string RobloxGlobalSettingsPath => Path.Combine(Paths.LocalAppData, "Roblox", "GlobalBasicSettings_13.xml");

        #region FPS / graphics flags
        // Every flag here is on Roblox's FastFlag allowlist (Sept 2025). Roblox ignores anything that isn't.
        public static class Flags
        {
            public const string PreferD3D11 = "FFlagDebugGraphicsPreferD3D11";
            public const string PreferVulkan = "FFlagDebugGraphicsPreferVulkan";
            public const string PreferOpenGL = "FFlagDebugGraphicsPreferOpenGL";
            public const string QualityLevel = "DFIntDebugFRMQualityLevelOverride";
            public const string GraySky = "FFlagDebugSkyGray";
            public const string PauseVoxelizer = "DFFlagDebugPauseVoxelizer";
            public const string GrassMin = "FIntFRMMinGrassDistance";
            public const string GrassMax = "FIntFRMMaxGrassDistance";
            public const string GrassMotion = "FIntGrassMovementReducedMotionFactor";

            public static readonly string[] MeshDetail =
            {
                "DFIntCSGLevelOfDetailSwitchingDistance",
                "DFIntCSGLevelOfDetailSwitchingDistanceL12",
                "DFIntCSGLevelOfDetailSwitchingDistanceL23",
                "DFIntCSGLevelOfDetailSwitchingDistanceL34",
            };
        }

        public static readonly IReadOnlyDictionary<int, string> QualityLevelOptions = new Dictionary<int, string>
        {
            { 0, "Roblox default" },
            { 1, "1 (lowest, max FPS)" },
            { 3, "3" },
            { 5, "5" },
            { 8, "8" },
            { 10, "10" },
            { 15, "15" },
            { 21, "21 (highest)" },
        };

        public static bool IsOn(string flag) => String.Equals(App.FastFlags.GetValue(flag), "True", StringComparison.OrdinalIgnoreCase);

        public static void SetOn(string flag, bool on) => App.FastFlags.SetValue(flag, on ? "True" : null);

        public static GraphicsApi GetGraphicsApi()
        {
            if (IsOn(Flags.PreferD3D11)) return GraphicsApi.Direct3D11;
            if (IsOn(Flags.PreferVulkan)) return GraphicsApi.Vulkan;
            if (IsOn(Flags.PreferOpenGL)) return GraphicsApi.OpenGL;
            return GraphicsApi.Automatic;
        }

        public static void SetGraphicsApi(GraphicsApi api)
        {
            SetOn(Flags.PreferD3D11, api == GraphicsApi.Direct3D11);
            SetOn(Flags.PreferVulkan, api == GraphicsApi.Vulkan);
            SetOn(Flags.PreferOpenGL, api == GraphicsApi.OpenGL);
        }

        public static int GetQualityLevel() => int.TryParse(App.FastFlags.GetValue(Flags.QualityLevel), out int level) ? level : 0;

        public static void SetQualityLevel(int level) => App.FastFlags.SetValue(Flags.QualityLevel, level > 0 ? level.ToString() : null);

        public static bool GetNoGrass() => App.FastFlags.GetValue(Flags.GrassMax) == "0";

        public static void SetNoGrass(bool on)
        {
            App.FastFlags.SetValue(Flags.GrassMin, on ? "0" : null);
            App.FastFlags.SetValue(Flags.GrassMax, on ? "0" : null);
        }

        public static bool GetStillGrass() => App.FastFlags.GetValue(Flags.GrassMotion) == "0";

        public static void SetStillGrass(bool on) => App.FastFlags.SetValue(Flags.GrassMotion, on ? "0" : null);

        public static bool GetLowDetailMeshes() => App.FastFlags.GetValue(Flags.MeshDetail[0]) == "0";

        public static void SetLowDetailMeshes(bool on)
        {
            foreach (string flag in Flags.MeshDetail)
                App.FastFlags.SetValue(flag, on ? "0" : null);
        }

        /// <summary>
        /// FPS Boost: lower anti-aliasing, lowest textures, no DPI upscaling, frozen lighting updates,
        /// no grass and low-detail meshes. All allowlisted flags.
        /// </summary>
        public static void SetFpsBoost(bool enabled)
        {
            var flags = FastFlagManager.PresetFlags;

            App.FastFlags.SetValue(flags["Rendering.MSAA"], enabled ? "1" : null);
            App.FastFlags.SetValue(flags["Rendering.TextureQuality.OverrideEnabled"], enabled ? "True" : null);
            App.FastFlags.SetValue(flags["Rendering.TextureQuality.Level"], enabled ? "0" : null);
            App.FastFlags.SetValue(flags["Rendering.DisableScaling"], enabled ? "True" : null);

            SetOn(Flags.PauseVoxelizer, enabled);
            SetNoGrass(enabled);
            SetLowDetailMeshes(enabled);
        }

        /// <summary>
        /// Writes the frame rate cap into Roblox's own settings file (the same value the in-game
        /// "Maximum Frame Rate" option saves). Runs right before Roblox starts.
        /// </summary>
        public static void ApplyFramerateCap()
        {
            const string LOG_IDENT = $"{LOG_IDENT_CLASS}::ApplyFramerateCap";

            int cap = App.Settings.Prop.KotaFpsCap;

            if (cap <= 0)
                return;

            string path = RobloxGlobalSettingsPath;

            if (!File.Exists(path))
            {
                App.Logger.WriteLine(LOG_IDENT, "Roblox settings file doesn't exist yet (Roblox hasn't been opened before), skipping");
                return;
            }

            try
            {
                var document = XDocument.Load(path);

                var properties = document.Descendants("Item")
                    .FirstOrDefault(x => (string?)x.Attribute("class") == "UserGameSettings")?
                    .Element("Properties");

                if (properties is null)
                {
                    App.Logger.WriteLine(LOG_IDENT, "UserGameSettings not found, skipping");
                    return;
                }

                var element = properties.Elements().FirstOrDefault(x => (string?)x.Attribute("name") == "FramerateCap");

                if (element is null)
                {
                    element = new XElement("int", new XAttribute("name", "FramerateCap"));
                    properties.Add(element);
                }

                if (element.Value == cap.ToString())
                    return;

                element.Value = cap.ToString();
                document.Save(path);

                App.Logger.WriteLine(LOG_IDENT, $"Set FramerateCap to {cap}");
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);
            }
        }
        #endregion

        #region Topbar / hotbar
        private class GeneratedManifest
        {
            public string VersionGuid { get; set; } = "";
            public bool Topbar { get; set; }
            public bool Hotbar { get; set; }
            public List<string> Files { get; set; } = new();
        }

        /// <summary>
        /// Generates black &amp; white versions of the Roblox topbar / hotbar images into the mods folder.
        /// The normal mod pipeline then copies them into Roblox, and restores the originals if turned off.
        /// Applies to every game.
        /// </summary>
        public static void PrepareThemedTextures(string versionDirectory, string versionGuid)
        {
            const string LOG_IDENT = $"{LOG_IDENT_CLASS}::PrepareThemedTextures";

            bool topbar = App.Settings.Prop.KotaTopbar;
            bool hotbar = App.Settings.Prop.KotaHotbar;

            var previous = LoadManifest();

            // nothing changed since last launch: keep what we generated
            if (previous.VersionGuid == versionGuid && previous.Topbar == topbar && previous.Hotbar == hotbar
                && previous.Files.All(x => File.Exists(Path.Combine(Paths.Modifications, x))))
            {
                App.Logger.WriteLine(LOG_IDENT, "Kota textures are up to date");
                return;
            }

            var folders = new List<string>();

            if (topbar)
                folders.AddRange(TopbarFolders);

            if (hotbar)
                folders.AddRange(HotbarFolders);

            var generated = new List<string>();

            foreach (string folder in folders)
            {
                string sourceFolder = Path.Combine(versionDirectory, folder);

                if (!Directory.Exists(sourceFolder))
                {
                    App.Logger.WriteLine(LOG_IDENT, $"{folder} doesn't exist in this Roblox version, skipping");
                    continue;
                }

                foreach (string sourceFile in Directory.GetFiles(sourceFolder, "*.png", SearchOption.AllDirectories))
                {
                    string relativePath = Path.GetRelativePath(versionDirectory, sourceFile);
                    string modFile = Path.Combine(Paths.Modifications, relativePath);

                    // never overwrite a mod file the user put there themselves
                    if (File.Exists(modFile) && !previous.Files.Contains(relativePath))
                        continue;

                    try
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(modFile)!);
                        MakeMonochrome(sourceFile, modFile);
                        generated.Add(relativePath);
                    }
                    catch (Exception ex)
                    {
                        App.Logger.WriteLine(LOG_IDENT, $"Failed to restyle {relativePath}");
                        App.Logger.WriteException(LOG_IDENT, ex);
                    }
                }
            }

            // remove anything we generated before that is no longer wanted,
            // so the mod pipeline puts Roblox's original image back
            foreach (string relativePath in previous.Files.Except(generated))
            {
                string modFile = Path.Combine(Paths.Modifications, relativePath);

                try
                {
                    if (File.Exists(modFile))
                        File.Delete(modFile);
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException(LOG_IDENT, ex);
                }
            }

            SaveManifest(new GeneratedManifest
            {
                VersionGuid = versionGuid,
                Topbar = topbar,
                Hotbar = hotbar,
                Files = generated
            });

            App.Logger.WriteLine(LOG_IDENT, $"Generated {generated.Count} Kota textures");
        }

        /// <summary>
        /// Kota look: removes colour and snaps near-white to white and near-black to black,
        /// keeping the original transparency. Running it twice gives the same result.
        /// </summary>
        private static void MakeMonochrome(string sourceFile, string destinationFile)
        {
            byte[] sourceBytes = File.ReadAllBytes(sourceFile);

            using var stream = new MemoryStream(sourceBytes);
            using var original = new Bitmap(stream);
            using var bitmap = original.Clone(new Rectangle(0, 0, original.Width, original.Height), PixelFormat.Format32bppArgb);

            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var data = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);

            try
            {
                int length = Math.Abs(data.Stride) * bitmap.Height;
                byte[] pixels = new byte[length];
                Marshal.Copy(data.Scan0, pixels, 0, length);

                // BGRA
                for (int i = 0; i < length; i += 4)
                {
                    if (pixels[i + 3] == 0)
                        continue;

                    double luminance = 0.0722 * pixels[i] + 0.7152 * pixels[i + 1] + 0.2126 * pixels[i + 2];

                    byte value = luminance switch
                    {
                        >= 190 => (byte)255,
                        <= 64 => (byte)0,
                        _ => (byte)Math.Round(luminance)
                    };

                    pixels[i] = pixels[i + 1] = pixels[i + 2] = value;
                }

                Marshal.Copy(pixels, 0, data.Scan0, length);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }

            string tempFile = destinationFile + ".kotatmp";
            bitmap.Save(tempFile, ImageFormat.Png);
            File.Move(tempFile, destinationFile, true);
        }

        private static GeneratedManifest LoadManifest()
        {
            try
            {
                if (File.Exists(GeneratedManifestPath))
                    return JsonSerializer.Deserialize<GeneratedManifest>(File.ReadAllText(GeneratedManifestPath)) ?? new();
            }
            catch (Exception ex)
            {
                App.Logger.WriteException($"{LOG_IDENT_CLASS}::LoadManifest", ex);
            }

            return new();
        }

        private static void SaveManifest(GeneratedManifest manifest)
        {
            try
            {
                File.WriteAllText(GeneratedManifestPath, JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                App.Logger.WriteException($"{LOG_IDENT_CLASS}::SaveManifest", ex);
            }
        }
        #endregion

        #region Cleanup
        /// <summary>
        /// KotaStrap 1.0.6 had a skybox option that put normal images where Roblox expects its own .tex
        /// sky format, which made Roblox close right after opening. Removes those files from the mods folder
        /// (only ones that are PNG images, so a real .tex sky mod someone added themselves is left alone).
        /// The mod pipeline then restores Roblox's original sky on the next launch.
        /// </summary>
        public static void RemoveBrokenSkybox()
        {
            const string LOG_IDENT = $"{LOG_IDENT_CLASS}::RemoveBrokenSkybox";

            string folder = Path.Combine(Paths.Modifications, @"PlatformContent\pc\textures\sky");

            if (!Directory.Exists(folder))
                return;

            byte[] pngSignature = { 0x89, 0x50, 0x4E, 0x47 };

            foreach (string file in Directory.GetFiles(folder, "sky512_*.tex"))
            {
                try
                {
                    byte[] header = new byte[4];

                    using (var stream = File.OpenRead(file))
                    {
                        if (stream.Read(header, 0, 4) < 4)
                            continue;
                    }

                    if (header.SequenceEqual(pngSignature))
                    {
                        File.Delete(file);
                        App.Logger.WriteLine(LOG_IDENT, $"Removed {Path.GetFileName(file)}");
                    }
                }
                catch (Exception ex)
                {
                    App.Logger.WriteException(LOG_IDENT, ex);
                }
            }
        }
        #endregion

        #region Roblox tray app
        /// <summary>
        /// Roblox's newer desktop app can stay running in the system tray after you close it. A new launch then hands
        /// the game to that background copy and exits, so KotaStrap loses track of it (no watermark, title, overlays or
        /// Discord status). Before launching, close any Roblox player that has no window open - it isn't running a game.
        /// </summary>
        public static void CloseIdleTrayRoblox()
        {
            const string LOG_IDENT = $"{LOG_IDENT_CLASS}::CloseIdleTrayRoblox";

            foreach (var process in Process.GetProcessesByName("RobloxPlayerBeta"))
            {
                using (process)
                {
                    try
                    {
                        if (KotaRobloxWindow.Find(process.Id) != IntPtr.Zero)
                            continue; // has a window: someone is playing, leave it alone

                        App.Logger.WriteLine(LOG_IDENT, $"Closing idle Roblox in the tray (PID {process.Id})");
                        process.Kill();
                        process.WaitForExit(3000);
                    }
                    catch (Exception ex)
                    {
                        App.Logger.WriteLine(LOG_IDENT, $"Couldn't close PID {process.Id}");
                        App.Logger.WriteException(LOG_IDENT, ex);
                    }
                }
            }
        }

        /// <summary>
        /// If Roblox handed the game to another Roblox process, find that one (a Roblox player with a window).
        /// </summary>
        public static int FindHandoffTarget(int exitedProcessId)
        {
            foreach (var process in Process.GetProcessesByName("RobloxPlayerBeta"))
            {
                using (process)
                {
                    if (process.Id != exitedProcessId && KotaRobloxWindow.Find(process.Id) != IntPtr.Zero)
                        return process.Id;
                }
            }

            return 0;
        }
        #endregion

        #region Log cleaner
        /// <summary>
        /// Deletes old Roblox log files (they pile up to hundreds of MB). Logs in use by a running Roblox are skipped.
        /// </summary>
        public static (int Files, long Bytes) CleanRobloxLogs()
        {
            const string LOG_IDENT = $"{LOG_IDENT_CLASS}::CleanRobloxLogs";

            string folder = Path.Combine(Paths.LocalAppData, "Roblox", "logs");

            int files = 0;
            long bytes = 0;

            if (!Directory.Exists(folder))
                return (0, 0);

            foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
            {
                try
                {
                    long size = new FileInfo(file).Length;
                    File.Delete(file);
                    files++;
                    bytes += size;
                }
                catch
                {
                    // in use by a running Roblox - leave it
                }
            }

            App.Logger.WriteLine(LOG_IDENT, $"Deleted {files} Roblox log files ({bytes / 1024 / 1024} MB)");

            return (files, bytes);
        }
        #endregion

        #region Da Hood
        public static void LaunchDaHood()
        {
            // goes through the roblox:// protocol, which KotaStrap registers as its own on install,
            // so it launches through KotaStrap with all the Kota mods applied
            Utilities.ShellExecute($"roblox://experiences/start?placeId={StaticContent.DaHoodPlaceId}");
        }
        #endregion
    }
}
