<p align="center">
    <img src="Images/WordmarkDark.png#gh-dark-mode-only" width="460">
    <img src="Images/WordmarkLight.png#gh-light-mode-only" width="460">
</p>

<p align="center"><b>The #1 Da Hood bootstrapper.</b></p>

KotaStrap is a Roblox bootstrapper for Windows that replaces the standard Roblox launcher. It has a black-and-white interface and built-in mods.

## Features

- **Play Da Hood** – a one-click launch from the Kota page.
- **FPS**
  - **Frame rate cap**: sets Roblox's own *Maximum Frame Rate* setting before every launch. The options are 60, 120, 144, 165, 240, 360 and uncapped.
  - **FPS Boost**: lowers anti-aliasing, texture quality and high-DPI scaling. It only uses flags that Roblox still allows on its FastFlag allowlist.
- **Graphics** – every option uses a flag on Roblox's official FastFlag allowlist, so they all actually work:
  - Graphics API (Automatic, Direct3D 11, Vulkan or OpenGL)
  - a locked graphics quality level
  - gray sky
  - frozen lighting updates
  - no grass or still grass
  - low-detail meshes
- **Kota crosshairs** – Dot, Cross and Circle cursors, plus matching shift-lock crosshairs.
- **Skybox (experimental)** – Kota Night, Gray, Sunset and Purple. These replace the default Roblox sky, so they only show in games that don't use their own sky.
- **KotaStrap watermark** – the KotaStrap banner sits in a corner of the Roblox window (top left by default, below Roblox's top bar), and you can pick which corner. It has a transparent background, clicks go straight through it, and it only shows while Roblox is the active window.
- **Keystrokes & CPS overlay** – a small keyboard outline lights up the keys you press, and a mouse outline lights up the button you click with your clicks per second on each button. It only shows while Roblox is the active window.
- **Clean Roblox logs** – deletes old log files with one click.
- **Kota topbar and hotbar** – the Roblox topbar and backpack slots are restyled in clean black and white in **every game**. KotaStrap processes whatever images the installed Roblox version ships, so the restyle keeps working after Roblox updates. To use your own icon, drop a PNG with the same name into `Modifications\content\textures\ui\TopBar`. KotaStrap never overwrites your files.
- **KotaStrap window** – when Roblox is launched through KotaStrap, its window is called "Roblox with KotaStrap" and uses the KotaStrap icon in the title bar and taskbar. Launching Roblox some other way leaves it as normal Roblox.
- **Opening animation** – the logo spins in, the "KotaStrap" text slides out from behind it, and then the underline draws in. The launch window plays the same animation while Roblox updates.
- **Discord Rich Presence** – shows "Playing **KotaStrap**" with the KotaStrap logo, the game you're in and who made it. When joins are allowed (Integrations → *Allow activity joining*), friends get a **Join server** button.
- **Auto-updater** – checks this repo's GitHub releases on launch and updates itself.
- Also included: a custom mods folder, FastFlag editor, server location, multi-instance handling, the custom bootstrapper themes and more.

## Setup (one time)

1. **GitHub repo.** In `KotaStrap/App.xaml.cs`, set `ProjectRepository` to your `"username/KotaStrap"`. The auto-updater reads releases from it.
2. **Discord.** Create an application named **KotaStrap** at https://discord.com/developers/applications. Then paste its *Application ID* into `DiscordApplicationId` in `KotaStrap/StaticContent.cs`. The logo loads from `Images/KotaIcon.png` in your repo, so nothing needs uploading to Discord. Also set `DiscordURL` to your server invite.
3. **Build.** You can build in one of two ways:
   - **GitHub (no installs):** push the repo, then push a tag such as `v1.0.0`. The *CI (Release)* workflow builds `KotaStrap-v1.0.0.exe` and publishes it as a release.
   - **Locally:** install Visual Studio 2022 with *.NET desktop development* and the .NET 6 SDK. Open `KotaStrap.sln` and build **Release**.

To ship an update, raise `<Version>` in `KotaStrap/KotaStrap.csproj` (for example to `1.0.1`) and push the matching tag (`v1.0.1`). Installed copies update themselves on their next launch.


## Is it safe / can it get me banned?

KotaStrap doesn't inject into Roblox or touch gameplay. It only does what other popular Roblox bootstrappers do: it downloads the official Roblox client, swaps image files in the client folder and sets allowed client settings.
