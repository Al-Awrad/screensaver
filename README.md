# Al-Awrad Screensavers

Two screensavers for Windows and Android TV featuring **الله ﷻ** and **محمد ﷺ**. Noor pairs Arabic calligraphy with geometric ornament and moving light. AsciiSaver builds the same inscriptions from animated block characters.

**[Download the Windows installer ZIP](https://github.com/Al-Awrad/screensaver/releases/latest/download/Al-Awrad-Screensavers-Windows.zip)** · [Release notes and checksums](https://github.com/Al-Awrad/screensaver/releases/latest) · [Installation](#windows-installation)

## Android TV screensavers

Choose one APK for Android TV 8.0 or later.

| Android TV edition | Download |
|---|---|
| Noor · Arabic calligraphy with drifting lights and simplified transitions | [Noor 1.0 APK](https://raw.githubusercontent.com/Al-Awrad/screensaver/main/android-tv/Noor.apk) |
| AsciiSaver · Animated block lettering | [AsciiSaver 1.0 APK](https://raw.githubusercontent.com/Al-Awrad/screensaver/main/android-tv/AsciiSaver.apk) |

Install the APK on your TV, then select it in the TV’s screen saver settings. Some TCL models also require automatic startup permission for the selected screensaver.

[Android TV files](android-tv/) · [SHA-256 checksums](android-tv/SHA256SUMS)

## Windows gallery

| Noor · Peacock Gold | Noor · Amethyst |
|:---:|:---:|
| [![Gold calligraphy between arches and forked lightning](docs/screenshots/noor-arcades.png)](docs/screenshots/noor-arcades.png) | [![Lavender calligraphy with geometric mosaics and orbiting lights](docs/screenshots/noor-mosaic.png)](docs/screenshots/noor-mosaic.png) |
| **Noor · Midnight Ice** | **Noor · Emerald Silk** |
| [![Silver crescents and reflected light on bubbles](docs/screenshots/noor-moon.png)](docs/screenshots/noor-moon.png) | [![Hanging lanterns and fireworks on emerald green](docs/screenshots/noor-lanterns.png)](docs/screenshots/noor-lanterns.png) |
| **AsciiSaver · Rose** | **AsciiSaver · Spotlights** |
| [![Rose block lettering on black](docs/screenshots/ascii-rose.png)](docs/screenshots/ascii-rose.png) | [![Turquoise and gold block lettering during the spotlight effect](docs/screenshots/ascii-spotlights.png)](docs/screenshots/ascii-spotlights.png) |

Select a screenshot to see the full 1600 × 900 frame.

| | Noor | AsciiSaver |
|---|---|---|
| Lettering | Up to seven Arabic typefaces, with a Segoe UI fallback | Editable text art |
| Motion | 37 effects, 8 palettes and 6 backgrounds | 36 effects enabled by default |
| Displays | Independent scenes on each monitor, including portrait and ultrawide | Primary monitor, other monitors black |
| Customization | Fonts, colors, backgrounds and effects shuffle automatically | Edit the art and effect list locally |

Noor renders at native resolution through 4K and 5120 × 1440 on systems with more than 4 GB of RAM. It prepares the next scene in the background and blends the two backgrounds before presenting each frame. On ultrawide screens, only the animated center needs redrawing between transitions.

Playback follows the Windows desktop refresh cycle, targeting about 60 frames per second. On battery power, with two or fewer logical processors, or with up to 4 GB of RAM, Noor targets about 30 frames per second. On low-memory systems it also limits the rendering surface to 2.3 million pixels. Actual speed depends on the hardware and display refresh rate.

## Windows installation

For Windows 10 and 11. Both screensavers are included in one download.

1. [Download the installer ZIP](https://github.com/Al-Awrad/screensaver/releases/latest/download/Al-Awrad-Screensavers-Windows.zip) and choose **Extract All**.
2. Open the extracted folder and double-click **install.cmd**. A normal installation needs no administrator privileges.
3. Leave the computer idle for **88 seconds** to see Noor. Windows runs one screensaver at a time.

To register both in the Windows **Change screen saver** list, right-click **install.cmd** and choose **Run as administrator**. This also copies both screensavers into Windows System32.

### Preview or switch

Right-click either `.scr` file and choose **Test**. Press a key or move the mouse to exit. For a windowed Noor preview, choose **Configure**. Use **←** and **→** to change scenes and **Esc** to close.

To switch without administrator privileges, open Command Prompt in the extracted folder and run one of these commands. The wait time is in seconds.

```bat
install.cmd -Select AsciiSaver -Seconds 300
install.cmd -Select Noor -Seconds 88
```

### Personalize AsciiSaver

Open `%LOCALAPPDATA%\AsciiSaver` in File Explorer. Edit `screensaver.txt` to change the artwork, separating pieces with a line containing only `%%`. Edit `settings.txt` to choose effects. Reinstalling keeps your changes. Noor installs separately in `%LOCALAPPDATA%\Al-Awrad\Noor`.

### Uninstall

Run **uninstall.cmd** from the extracted folder. If you installed as administrator, run the uninstaller as administrator too. It removes both savers and preserves your ASCII art and settings.

## Verify the Windows download

In PowerShell, run this command in the download folder and compare its output with the SHA-256 value on the [release page](https://github.com/Al-Awrad/screensaver/releases/latest).

```powershell
Get-FileHash .\Al-Awrad-Screensavers-Windows.zip -Algorithm SHA256
```

## Build Noor for Windows from source

The release includes compiled screensavers. To rebuild [Noor.cs](Noor.cs) on 64-bit Windows, run this in Command Prompt from the repository root.

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /unsafe /optimize /target:winexe /out:Noor.scr Noor.cs
```

The original AsciiSaver is distributed as a compiled Windows screensaver with its text and settings files.
