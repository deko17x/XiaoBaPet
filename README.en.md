<div align="center">
  <img src="images/icon.png" width="96" alt="XiaoBaPet" />
  <h1>XiaoBaPet · 小八桌宠</h1>
  <p>A tiny 266 KB single-file Windows desktop pet featuring Hachiware — typing, music listening, Pomodoro &amp; night lamp mode.</p>

  <p><a href="README.md">简体中文</a> | English</p>

  <p>
    <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?style=flat-square" />
    <img alt="Size" src="https://img.shields.io/badge/Size-~266%20KB%20Portable-2EA44F?style=flat-square" />
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest"><img alt="Release" src="https://img.shields.io/github/v/release/deko17x/XiaoBaPet?style=flat-square&label=Release" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/deko17x/XiaoBaPet/total?style=flat-square&label=Downloads" /></a>
    <a href="https://github.com/deko17x/XiaoBaPet/actions/workflows/verify.yml"><img alt="CI" src="https://img.shields.io/github/actions/workflow/status/deko17x/XiaoBaPet/verify.yml?branch=main&style=flat-square&label=CI" /></a>
    <a href="LICENSE"><img alt="License" src="https://img.shields.io/github/license/deko17x/XiaoBaPet?style=flat-square" /></a>
  </p>

  <p>
    ⬇️ <b><a href="https://github.com/deko17x/XiaoBaPet/releases/latest/download/XiaoBaPet.exe">Download latest XiaoBaPet.exe</a></b> ·
    <a href="https://github.com/deko17x/XiaoBaPet/releases/latest">Releases &amp; SHA-256</a> ·
    <a href="#faq">SmartScreen &amp; FAQ</a>
  </p>
</div>

<p align="center">
  <img src="images/demo.gif" alt="XiaoBaPet demo: typing, listening to music, and night lamp pajamas" width="520" />
</p>

> **Unofficial Fan Project** — free and non-commercial. Code is licensed under MIT; character IP rights belong to Nagano and respective rights holders. See [LICENSE](LICENSE) and [NOTICE](NOTICE).

## Highlights

- **~266 KB Single Portable Executable**: No installer, no Java runtime required — runs directly on Windows 10/11 with built-in `.NET Framework 4.x`.
- **100% Offline & Privacy-First**: Never records typed text, makes zero network requests, and uploads no data. Source code is completely open and verified by GitHub Actions.
- **Live Keyboard & Mouse Sync**: Dual paws tap in sync with glowing keycaps; mouse movements are mirrored too.
- **Auto Headphones for Music**: Monitors local WASAPI output peak; after ~3.5s of idle keyboard/mouse with audio playing, Hachiware puts on headphones and holds a phone.
- **Night Lamp Mode**: Automatically switches to pajamas and turns on a warm desk lamp from `22:00` to `05:30` local time (or lock it on via menu).
- **Pomodoro & Break Reminders**: 25/5 Pomodoro, 45/10 deep focus, and a default 45-minute active break reminder (stretch + tea or ramen).
- **Low Resource Usage**: Cached desk keyboard rendering, 20 FPS idle cap, even lower FPS while asleep, full-screen auto-hide, and click-through toggle (`Ctrl + Alt + H`).

| Typing | Music Mode | Night Lamp (22:00) |
| :---: | :---: | :---: |
| ![Typing](images/typing.png) | ![Music](images/music.png) | ![Night](images/night.png) |

## Quick Start

1. Download `XiaoBaPet.exe` from **[Releases](https://github.com/deko17x/XiaoBaPet/releases/latest)** (Assets). Optionally verify its checksum against `SHA256SUMS.txt`.
2. Put it in a permanent folder and double-click to run.
3. **Controls**: Left-drag to move, scroll wheel (or hold right-click and drag up/down) to resize, move the cursor gently over the head for hearts, right-click for themes/accessories/Pomodoro, and press `Ctrl + Alt + H` to toggle click-through.
4. **Recording reminder**: Keycaps highlight as you type — exit from the tray icon before screen-sharing or entering sensitive information.

### Quick Controls

| Input | Action |
| --- | --- |
| Left-drag | Move the pet |
| Scroll wheel / hold right-click drag | Resize smoothly |
| Move cursor gently across head | Pet head &amp; spawn hearts |
| Right-click pet | Menu (actions, themes, Pomodoro, settings) |
| `Ctrl + Alt + H` | Toggle click-through |
| Left / right-click tray icon | Show or hide / auto-hide, startup, exit |

## Privacy

**Zero keylogging, zero network access, zero telemetry.**

Global keyboard/mouse hooks are used solely in-memory to animate paws and highlight keycaps; audio detection reads only the local playback device's peak meter. `%LOCALAPPDATA%\XiaoBaPet\settings.ini` stores only UI preferences, date, and aggregate key/click counts. See [SECURITY.md](SECURITY.md) for the security policy.

## FAQ

<details>
<summary><b>How is this different from Shimeji desktop pets?</b></summary>
<br />
Traditional Shimeji packs usually require extracting large folders and installing a Java runtime. XiaoBaPet is a <b>~266 KB single portable executable</b> (no Java needed) focused on desk companionship — live typing/mouse sync, headphones for music, night lamp pajamas, and Pomodoro/break reminders — with 100% open, offline code.
</details>

<details>
<summary><b>Windows SmartScreen ("Windows protected your PC") or antivirus warning?</b></summary>
<br />
This is an unsigned personal open-source utility that uses global input hooks for animations, so SmartScreen or heuristic scanners may flag the first launch. After verifying you downloaded from this repository's <b>Releases</b> and matching <code>SHA256SUMS.txt</code>, click <b>More info → Run anyway</b>, or build from source yourself with <code>.\build.ps1</code>.
</details>

<details>
<summary><b>Headphones don't appear when music is playing?</b></summary>
<br />
Make sure music detection is enabled in the right-click menu, audible sound is playing on the default output device, and leave keyboard/mouse idle for ~3.5 seconds after the current animation finishes.
</details>

<details>
<summary><b>Can't click or find the pet?</b></summary>
<br />
Press <code>Ctrl + Alt + H</code> to disable click-through, or use the tray icon (left-click to show/hide, right-click for settings and exit).
</details>

<details>
<summary><b>Crash or fails to launch?</b></summary>
<br />
Check <code>%TEMP%\xiaoba_fatal.txt</code> and attach its content (after masking personal paths) when opening an Issue.
</details>

<details>
<summary><b>How to uninstall?</b></summary>
<br />
Disable auto-start, exit from the tray icon, and delete <code>XiaoBaPet.exe</code> (plus <code>%LOCALAPPDATA%\XiaoBaPet</code> if you want to remove saved preferences).
</details>

<details>
<summary><b>macOS / Linux / mobile support?</b></summary>
<br />
Windows 10/11 only at the moment (relies on <code>.NET Framework 4.x</code> and Win32 APIs).
</details>

## Build from Source

In Windows PowerShell at the repository root:

```powershell
.\build.ps1
```

It automatically locates the `.NET Framework 4.x` C# compiler (`Framework64`, falling back to `Framework`) and builds `XiaoBaPet.exe` (x86). See [CONTRIBUTING.md](CONTRIBUTING.md), [CHANGELOG.md](CHANGELOG.md), and [SECURITY.md](SECURITY.md).

## Support ⭐

If Hachiware kept you company while typing, listening to music, or working late, please consider leaving a **⭐ Star** at the top right — it really helps keep the project going! 🐾

## License & Copyright Notice

- Source code: **MIT License** ([LICENSE](LICENSE)).
- Hachiware / Chiikawa IP belongs to **Nagano** and respective rights holders. This is a free, unofficial fan project ([NOTICE](NOTICE)).
