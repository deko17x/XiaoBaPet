<div align="center">
  <img src="images/icon.png" width="90" alt="XiaoBaPet" />
  <h1>XiaoBaPet · 小八桌宠</h1>
  <p>Hachiware types along with you, puts on headphones for music, and switches to pajamas and a night light at 10 PM.</p>
  <p><a href='README.md'>简体中文</a> · English</p>
  <p>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml"><img alt="Windows CI" src="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml/badge.svg?branch=main" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/macos.yml"><img alt="macOS CI" src="https://github.com/deko17x/XiaoBaPet/actions/workflows/macos.yml/badge.svg?branch=main" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/deko17x/XiaoBaPet/total?label=Downloads" /></a>
    <a href="LICENSE"><img alt="Code license MIT" src="https://img.shields.io/badge/Code-MIT-337a65" /></a>
  </p>
  <p><b>Free download · v1.0.1</b></p>
  <p>
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest/download/XiaoBaPet.exe"><img alt="Windows 10 / 11 · EXE" src="https://img.shields.io/badge/Windows%2010%20%2F%2011-EXE-1467bd?style=for-the-badge" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-arm64.zip"><img alt="Mac · Apple silicon · ZIP" src="https://img.shields.io/badge/Mac-Apple%20Silicon-146f69?style=for-the-badge" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-x64.zip"><img alt="Mac · Intel · ZIP" src="https://img.shields.io/badge/Mac-Intel-495579?style=for-the-badge" /></a>
  </p>
  <p>Mac requires macOS 14.2 or later. Open the Apple menu → About This Mac. Choose Apple silicon for an M-series chip or Intel for an Intel processor.</p>
  <p><a href="#windows-quick-start">Windows setup</a> · <a href="#macos">Mac setup &amp; permissions</a> · <a href="https://github.com/deko17x/XiaoBaPet/releases">Releases &amp; checksums</a> · <a href="https://github.com/deko17x/XiaoBaPet/issues/new?template=01-bug-report.yml">Report a bug</a></p>
</div>

<p align="center">
  <img src="images/demo.gif" alt="XiaoBaPet demo: typing, listening to music, and night lamp pajamas" width="520" />
</p>

> **Unofficial Free Fan Project · Strictly Non-Commercial & No Resale**: This project is completely free, non-commercial, and intended solely for personal desktop companionship and educational exchange. Source code is licensed under MIT; Hachiware / Chiikawa character IP and the 15 embedded animated GIF assets belong to **Nagano** and their respective rights holders. Commercial use, paid distribution, or resale is strictly prohibited. See [LICENSE](LICENSE) and [NOTICE](NOTICE).

## Highlights

- **Windows and macOS** share 15 animated GIFs with 384 frames. Run the portable Windows EXE or drag the unzipped Mac app into Applications. Neither requires Java.
- **100% Offline & Privacy-First**: Never records typed text, makes zero network requests, and uploads no data. Source code is completely open and verified by GitHub Actions.
- **Frameless Soft-Edge Mini-Scenes**: Plays GIFs through a tight squircle Gaussian feather mask with **5 causal transition curtains** (`steam`, `notes`, `page`, `dim`, `glow`) and pre-decoded peak switching so only one Hachiware appears at a time.
- **Live Keyboard & Mouse Sync + Airborne Drag**: Dual paws tap in sync with glowing keycaps; dragging switches to a dangling-feet airborne pose with a landing bounce.
- **Auto Headphones & Music Surprises**: Monitors local playback peaks; after ~3.5s idle with audio playing, Hachiware holds a phone wearing headphones. After **50–70s** quiet while listening, it plays a random sway / sing / guitar surprise (or click the pet to trigger one manually).
- **Floating Quick Bar & Instant Triggers**: Hover near Hachiware for a smooth fading capsule (`Tease`, `Meal`, `Music`, `Pomodoro`); double-click, middle-click, or press `Ctrl + Alt + P` for random actions anytime.
- **Mealtime Weights & Night Lamp Mode**: 2× eating weight during `07:00–09:00`, `11:00–12:50`, `17:30–19:00`, and `21:00–23:00`; switches to pajamas and a warm lamp from `22:00` to `05:30` local time (unlocking the night-only spook GIF).
- **Easter Eggs & Calm Cadence**: ~1 min (`50–70s`) random idle actions, anti-back-to-back guard before `120s` `long_idle`, `150s` drowsy, `180s` sleep; rub head for **2.5s** for the Chiikawa hug egg, or hit `100 / 500 / 1000` keys, finish a Pomodoro, or type `888` for a thank-you bow.
- **Low Resource Usage**: Single-frame one-shot vs 68-frame LRU loop cache split, 30 FPS quiet listening, 15 FPS quiet idle, 1:1 nearest copy for `300×300` frames, cached `NoteFont`, and steady-GIF duplicate-frame render skip (~65.2% skipped on `eat_noodle` at 30 FPS).

| Typing | Music Mode | Night Lamp (22:00) |
| :---: | :---: | :---: |
| ![Typing](images/typing.png) | ![Music](images/music.png) | ![Night](images/night.png) |

## macOS

Requires macOS 14.2 or later. Check **About This Mac** and download [Apple silicon](https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-arm64.zip) or [Intel](https://github.com/deko17x/XiaoBaPet/releases/download/mac-v1.0.1/XiaoBaPet-osx-x64.zip). Both ZIPs include .NET. Verify the checksum against [SHA256SUMS-mac.txt](https://github.com/deko17x/XiaoBaPet/releases/tag/mac-v1.0.1), unzip, and drag XiaoBaPet.app into Applications.

The app is ad hoc signed without a Developer ID or Apple notarization. If Gatekeeper cannot verify the developer, first try opening the app. Only if you trust the download, go to **System Settings → Privacy & Security → Open Anyway** and confirm. Stop if macOS reports malware or damage. [Apple instructions](https://support.apple.com/guide/mac-help/mh40616/mac)

Allow Input Monitoring and restart for global typing, mouse reactions and hotkeys. Use Option for Alt. Music reactions need system audio recording permission. The app computes peak levels in memory and never saves or uploads audio. Click the menu bar icon to hide or show the pet. Right-click to disable click-through, change login settings or quit. Settings live in `~/Library/Application Support/XiaoBaPet/settings.ini`.

To build on the target Mac, install the .NET 10 SDK and Xcode Command Line Tools, then run `bash macos/build.sh` at the repository root. The tested ZIP goes into `macos/bin/`.

## Windows Quick Start

1. Download `XiaoBaPet.exe` from **[Releases](https://github.com/deko17x/XiaoBaPet/releases/latest)** (Assets). Optionally verify its checksum against `SHA256SUMS.txt`.
2. Put it in a permanent folder and double-click to run.
3. **Controls**: Left-drag to move (airborne dangling pose), scroll wheel or hold right-drag up/down to resize, hover near Hachiware for the quick bar, rub the head for 2.5s for hearts & hug egg, double-click/middle-click/`Ctrl + Alt + P` for random actions, and press `Ctrl + Alt + H` to toggle click-through.
4. **Recording reminder**: Keycaps highlight as you type — exit from the tray icon before screen-sharing or entering sensitive information.

## Quick Controls

On Mac, use `Control + Option` in place of `Ctrl + Alt`. Enable Input Monitoring and restart XiaoBaPet to use global shortcuts.

| Input | Action |
| --- | --- |
| Left-drag | Move the pet (airborne dangling feet + landing rebound) |
| Scroll wheel / hold right-click drag | Resize smoothly |
| Hover near pet | Show floating quick bar (Tease / Meal / Music / Pomodoro) |
| Move cursor gently across head | Spawn hearts & rub progress meter (2.5s hug easter egg) |
| Single left-click (while listening) | Play a random sway / sing / guitar surprise |
| Double-click / middle-click / `Ctrl + Alt + P` | Trigger random action (`Ctrl + Alt + P` works in click-through) |
| Type `888` | Trigger thank-you bow easter egg |
| Right-click pet | Menu (actions, themes, Pomodoro, quick bar toggle, settings) |
| `Ctrl + Alt + H` | Toggle click-through |
| Click / right-click the Windows tray or Mac menu bar icon | Show or hide / auto-hide, launch at login, exit |

## Privacy

**Zero keylogging, zero network access, zero telemetry.**

Keyboard and mouse events drive animation and aggregate counters in memory. Music mode uses playback peaks and saves no audio. Exit before screen sharing or entering passwords to avoid displaying highlighted keys. Preferences and totals are stored in `%LOCALAPPDATA%\XiaoBaPet\settings.ini` on Windows and `~/Library/Application Support/XiaoBaPet/settings.ini` on Mac. See [SECURITY.md](SECURITY.md).

## FAQ

<details>
<summary><b>Typing or music reactions missing on Mac?</b></summary>

Check Input Monitoring and system audio recording permissions in System Settings → Privacy &amp; Security. Quit from the menu bar and reopen the app. If it persists, include your macOS version, chip and reproduction steps in a bug report.
</details>

<details>
<summary><b>How is this different from Shimeji desktop pets?</b></summary>
<br />
XiaoBaPet ships as a portable EXE on Windows and a self-contained app on Mac. Both support typing, music, Pomodoro timers and 15 GIF mini-scenes without installing Java.
</details>

<details>
<summary><b>Windows SmartScreen ("Windows protected your PC") or antivirus warning?</b></summary>
<br />
This is an unsigned personal open-source utility that uses global input hooks for animations, so SmartScreen or heuristic scanners may flag the first launch. After verifying you downloaded from this repository's <b>Releases</b> and matching <code>SHA256SUMS.txt</code>, click <b>More info → Run anyway</b>, or build from source yourself with <code>.\build.ps1</code>.
</details>

<details>
<summary><b>Headphones don't appear when music is playing?</b></summary>
<br />
Make sure music detection is enabled in the right-click menu, audible sound is playing on the default output device, and leave keyboard/mouse idle for ~3.5 seconds after the current animation finishes. After 50–70s quiet a music surprise GIF plays automatically, or click the pet / quick bar button to trigger one immediately.
</details>

<details>
<summary><b>Can't click or find the pet?</b></summary>
<br />
Toggle click-through with <code>Ctrl + Alt + H</code> on Windows or <code>Control + Option + H</code> on Mac. You can also right-click the tray or menu bar icon to disable click-through. Click the icon to restore the window.
</details>

<details>
<summary><b>Crash or right-click menu error?</b></summary>
<br />
<a href="https://github.com/deko17x/XiaoBaPet/issues/new?template=01-bug-report.yml">Report the issue</a> with the OS and app versions and steps to reproduce. On Mac, include the chip type and relevant permissions. On Windows, check <code>%TEMP%\xiaoba_fatal.txt</code> or <code>%TEMP%\xiaoba_menu_error.txt</code>. Redact personal information.
</details>

<details>
<summary><b>How to uninstall?</b></summary>
<br />
Disable launch at login and quit. Delete <code>XiaoBaPet.exe</code> on Windows or move <code>XiaoBaPet.app</code> to the Trash on Mac. See Privacy above for the settings paths.
</details>

<details>
<summary><b>macOS / Linux / mobile support?</b></summary>
<br />
Windows 10/11 and macOS 14.2 or later are supported. Linux and mobile are unavailable.
</details>

## Build from Source

For Mac, see [macOS](#macos) and the [contributing guide](CONTRIBUTING.md).

In Windows PowerShell at the repository root:

```powershell
.\build.ps1
.\verify.ps1
```

It automatically locates the `.NET Framework 4.x` C# compiler (`Framework64`, falling back to `Framework`), builds `XiaoBaPet.exe` (x86), and runs the regression suite (`verify.ps1`). See [CONTRIBUTING.md](CONTRIBUTING.md), [CHANGELOG.md](CHANGELOG.md), and [SECURITY.md](SECURITY.md).

## Support ⭐

If Hachiware kept you company while typing, listening to music, or working late, please consider leaving a **⭐ Star** at the top right — it really helps keep the project going! 🐾

## License & Copyright Disclaimer

- **Source code**: **MIT License** ([LICENSE](LICENSE)).
- **Character IP & embedded GIF assets**: Hachiware / Chiikawa designs, names, trademarks, icons, and the **15 embedded animated GIF assets** belong to **Nagano** and their respective rights holders. The MIT License applies **ONLY** to the original source code and grants NO rights or redistribution license over the characters or embedded GIFs.
- **Strictly Non-Commercial & No Resale**: This is an unofficial, completely free fan project for personal companionship and educational exchange. **Any commercial use, paid distribution, bundling for sale, or resale is strictly prohibited.**
- **Takedown Commitment**: Rights holders may open an [Issue](https://github.com/deko17x/XiaoBaPet/issues) requesting removal or replacement of any embedded asset, and it will be addressed promptly. See full bilingual terms in [NOTICE](NOTICE).
