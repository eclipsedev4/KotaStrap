using KotaStrap.Models.SettingTasks;

namespace KotaStrap.Kota
{
    /// <summary>
    /// KotaStrap's built-in file mods (cursors, shift-lock crosshair, skyboxes).
    /// Shared so the Kota page and the Mods page always show the same choice.
    /// </summary>
    public static class KotaPresets
    {
        private const string CursorFolder = @"content\textures\Cursors\KeyboardMouse";
        private const string SkyFolder = @"PlatformContent\pc\textures\sky";

        private static Dictionary<string, string> Cursor(string set, string source) => new()
        {
            { $@"{CursorFolder}\ArrowCursor.png",    $"Cursor.{set}.ArrowCursor.png"    },
            { $@"{CursorFolder}\ArrowFarCursor.png", $"Cursor.{set}.ArrowFarCursor.png" }
        };

        private static Dictionary<string, string> Sky(string set)
        {
            var map = new Dictionary<string, string>();

            foreach (string face in new[] { "bk", "dn", "ft", "lf", "rt", "up" })
                map[$@"{SkyFolder}\sky512_{face}.tex"] = $"Sky.{set}.sky512_{face}.png";

            return map;
        }

        private static EnumModPresetTask<CursorType>? _cursorTask;
        private static EnumModPresetTask<ShiftLockCursor>? _shiftLockTask;
        private static EnumModPresetTask<SkyboxType>? _skyboxTask;

        public static EnumModPresetTask<CursorType> CursorTask => _cursorTask ??= new("CursorType", new()
        {
            { CursorType.From2006, Cursor("From2006", "") },
            { CursorType.From2013, Cursor("From2013", "") },
            { CursorType.KotaDot, Cursor("KotaDot", "") },
            { CursorType.KotaCross, Cursor("KotaCross", "") },
            { CursorType.KotaCircle, Cursor("KotaCircle", "") },
        });

        public static EnumModPresetTask<ShiftLockCursor> ShiftLockTask => _shiftLockTask ??= new("KotaShiftLockCursor", new()
        {
            { ShiftLockCursor.KotaDot, new() { { @"content\textures\MouseLockedCursor.png", "Cursor.KotaDot.MouseLockedCursor.png" } } },
            { ShiftLockCursor.KotaCross, new() { { @"content\textures\MouseLockedCursor.png", "Cursor.KotaCross.MouseLockedCursor.png" } } },
            { ShiftLockCursor.KotaCircle, new() { { @"content\textures\MouseLockedCursor.png", "Cursor.KotaCircle.MouseLockedCursor.png" } } },
        });

        public static EnumModPresetTask<SkyboxType> SkyboxTask => _skyboxTask ??= new("KotaSkybox", new()
        {
            { SkyboxType.KotaNight, Sky("KotaNight") },
            { SkyboxType.KotaGray, Sky("KotaGray") },
            { SkyboxType.KotaSunset, Sky("KotaSunset") },
            { SkyboxType.KotaPurple, Sky("KotaPurple") },
        });
    }
}
