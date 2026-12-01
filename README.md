# AirPlay Windows

A native Windows desktop AirPlay sender built with WinUI 3. The app shell and Windows-specific integration live in this repository; the AirPlay protocol implementation is based on the pinned [WinPlay](https://github.com/dineshdhotrad/WinPlay) source revision and remains under GPL-3.0-or-later.

## Downloads

Successful pushes to `main` and manual workflow runs publish a GitHub Release containing separate x64 and ARM64 ZIP packages. Download the package matching your Windows device architecture, extract it, and launch `WinPlay.App.exe`. The packages are currently framework-dependent; install the .NET 8 Desktop Runtime if Windows reports that it is missing.

[GitHub Releases](https://github.com/tling0001/airplay-sender-windows/releases)

## Build

Every push and pull request runs Windows CI for x64 and ARM64. The workflow restores and builds the WinUI 3 app, runs the protocol-core unit tests on x64, and packages each architecture. Pull requests run validation but do not publish releases. Runs on the same branch are serialized to avoid competing release builds.

To build locally on Windows with the .NET 8 SDK and Windows App SDK prerequisites:

```powershell
git clone https://github.com/tling0001/airplay-sender-windows
cd airplay-sender-windows
.\scripts\build.ps1
```

## Included capabilities

- AirPlay receiver discovery on the local network
- AirPlay audio streaming and per-device volume controls
- Screen mirroring to Apple TV, compatible Mac AirPlay Receivers, and third-party TVs that advertise AirPlay screen support; HomePods and audio-only speakers remain excluded
- PIN pairing and DPAPI-protected pairing credentials
- Native WinUI 3 main window and system-tray access

## Licensing and attribution

GPL-3.0-or-later. See [LICENSE](LICENSE) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). AirPlay Windows is an independent community project and is not affiliated with Apple Inc.
