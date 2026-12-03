using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KotaStrap
{
    public static class StaticContent
    {
        // KotaStrap: help pages still point at the upstream KotaStrap/KotaStrap wiki (same engine)
        public const string WikiBase = "https://corestrap.app";

        public const string WebsiteBase = $"https://github.com/{App.ProjectRepository}";
        // public const string WebsiteBase = "http://localhost:4321";

        public const string RobloxGroupURL = WebsiteBase;

        // KOTA: put your Discord server invite here
        public const string DiscordURL = "https://discord.gg/nW4nVA35pD";

        // KOTA: create an app named "KotaStrap" at https://discord.com/developers/applications and paste its Application ID here.
        // Discord shows the app name, so profiles will read "Playing KotaStrap".
        public const string DiscordApplicationId = "1577816653268263042";

        // Shown as the KotaStrap logo in Discord Rich Presence (works once the repo is pushed to GitHub)
        public const string KotaLogoUrl = $"https://raw.githubusercontent.com/{App.ProjectRepository}/main/Images/KotaIcon.png";

        public const long DaHoodPlaceId = 2788229376;

        // KOTA: while this is true the in-game KotaStrap watermark is always on for everyone (the switch is locked).
        // Set it to false in a later version to let players turn the watermark off.
        public const bool WatermarkLocked = true;

        public const string DownloadURL = $"{WebsiteBase}/releases/latest";

        public const string HelpURL = $"{WikiBase}/wiki/help/";

        public const string NewsfeedURL = $"{WikiBase}/newsletter/rss.xml";

        public const string NewsURL = $"{WebsiteBase}/releases";
    }
}

