<div align="center">
  <img src="images/icon.png" width="96" alt="XiaoBaPet" />
  <h1>XiaoBaPet · 小八桌宠</h1>
  <p>A Windows and macOS desktop pet featuring Hachiware — typing, music listening, 15 built-in GIF mini-scenes, Pomodoro &amp; night lamp mode.</p>

  <p><a href="README.md">简体中文</a> | English</p>

  <p>
    <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows%20%7C%20macOS-0078D6?style=flat-square" />
    <img alt="Size" src="https://img.shields.io/badge/Windows-~4.5%20MB%20Portable-2EA44F?style=flat-square" />
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest"><img alt="Release" src="https://img.shields.io/github/v/release/deko17x/XiaoBaPet?style=flat-square&label=Release" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/deko17x/XiaoBaPet/total?style=flat-square&label=Downloads" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml"><img alt="CI" src="https://img.shields.io/github/actions/workflow/status/deko17x/XiaoBaPet/verify.yml?branch=main&style=flat-square&label=CI" /></a>
    <a href="LICENSE"><img alt="License" src="https://img.shields.io/github/license/deko17x/XiaoBaPet?style=flat-square" /></a>
  </p>

  <p>
    <a href="#macos">Download for Mac</a> · ⬇️ <b><a href="https://github.com/deko17x/XiaoBaPet/releases/latest/download/XiaoBaPet.exe">Download latest XiaoBaPet.exe</a></b> ·
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest">Releases &amp; SHA-256</a> ·
    <a href="#faq">SmartScreen &amp; FAQ</a>
  </p>
</div>

<p align="center">
  <img src="images/demo.gif" alt="XiaoBaPet demo: typing, listening to music, and night lamp pajamas" width="520" />
</p>

> **Unofficial Free Fan Project · Strictly Non-Commercial & No Resale**: This project is completely free, non-commercial, and intended solely for personal desktop companionship and educational exchange. Source code is licensed under MIT; Hachiware / Chiikawa character IP and the 15 embedded animated GIF assets belong to **Nagano** and their respective rights holders. Commercial use, paid distribution, or resale is strictly prohibited. See [LICENSE](LICENSE) and [NOTICE](NOTICE).

## Highlights

- **Windows ~4.5 MB Single Portable Executable**: Bundles 15 pre-resized `300×300` original animated GIFs (all 384 frames preserved). No installer, no Java runtime required — runs directly on Windows 10/11 with built-in `.NET Framework 4.x`.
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

### Quick Controls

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
| Left / right-click tray icon | Show or hide / auto-hide, startup, exit |

## Privacy

**Zero keylogging, zero network access, zero telemetry.**

Global keyboard/mouse hooks are used solely in-memory to animate paws and highlight keycaps (the `888` easter egg keeps only a counter and timestamp in memory); Windows audio detection reads only the local playback device's peak meter. `%LOCALAPPDATA%\XiaoBaPet\settings.ini` stores only UI preferences, date, and aggregate key/click counts. See [SECURITY.md](SECURITY.md) for the security policy.

## FAQ

<details>
<summary><b>How is this different from Shimeji desktop pets?</b></summary>
<br />
Traditional Shimeji packs usually require extracting large folders and installing a Java runtime. XiaoBaPet is a <b>~4.5 MB single portable executable</b> (no Java needed) focused on desk companionship — live typing/mouse sync, 15 frameless soft-edge GIF mini-scenes, headphones for music, night lamp pajamas, floating quick bar, and Pomodoro/break reminders — with 100% open, offline code.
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
Press <code>Ctrl + Alt + H</code> to disable click-through, or use the tray icon (left-click to show/hide, right-click for settings and exit).
</details>

<details>
<summary><b>Crash or right-click menu error?</b></summary>
<br />
<code>v1.0.1</code> fixes the x86 high-bit <code>HMENU</code> crash in <code>AddSub</code>. For any unexpected error, check <code>%TEMP%\xiaoba_fatal.txt</code> and <code>%TEMP%\xiaoba_menu_error.txt</code> and attach their content (after masking personal paths) when opening an Issue.
</details>

<details>
<summary><b>How to uninstall?</b></summary>
<br />
Disable auto-start, exit from the tray icon, and delete <code>XiaoBaPet.exe</code> (plus <code>%LOCALAPPDATA%\XiaoBaPet</code> if you want to remove saved preferences).
</details>

<details>
<summary><b>macOS / Linux / mobile support?</b></summary>
<br />
Windows 10/11 and macOS 14.2 or later are supported. Linux and mobile are unavailable.
</details>

## Build from Source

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
