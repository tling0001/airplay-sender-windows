# AirPlay Windows

Native Windows desktop AirPlay sender built with WinUI 3. This repository contains the AirPlay Windows app shell and CI configuration. The protocol implementation is based on [WinPlay](https://github.com/dineshdhotrad/WinPlay), licensed GPL-3.0-or-later.

## Build

Every push and pull request runs a Windows GitHub Actions build using .NET 8. The workflow checks out the pinned upstream WinPlay source revision, overlays the AirPlay Windows WinUI shell, builds x64 and ARM64, runs the protocol unit tests, and uploads build outputs.

To build locally on Windows with the .NET 8 SDK:

```powershell
git clone https://github.com/tling0001/airplay-sender-windows
cd airplay-sender-windows
.scripts\build.ps1
```

## Features

- AirPlay receiver discovery
- AirPlay audio streaming and per-device volume
- Apple TV screen mirroring
- PIN pairing and DPAPI-protected pairing credentials
- Native WinUI 3 main window and system-tray access

## Licensing

GPL-3.0-or-later. See [LICENSE](LICENSE) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). AirPlay Windows is independent and is not affiliated with Apple Inc.
