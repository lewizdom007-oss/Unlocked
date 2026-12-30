# DarsUnlocker — Clean Launcher

A clean-room Windows 11 x64 launcher scaffold for starting locally installed phone-service utilities and running basic ADB device diagnostics.

## Features

- Configure executable paths for UnlockTool, TSM PRO, DFT PRO, ADB, Fastboot, and other locally installed tools.
- Launch a selected executable with optional command-line arguments.
- Run the read-only `adb devices -l` diagnostic.
- Save tool configuration locally in `%LOCALAPPDATA%\DarsUnlocker\tools.json`.
- Build a self-contained Windows x64 executable through GitHub Actions.

## Build locally

Requirements: Windows 10/11 x64 and .NET 8 SDK.

```powershell
dotnet restore .\DarsUnlocker\DarsUnlocker.csproj
dotnet build .\DarsUnlocker\DarsUnlocker.csproj -c Release
dotnet publish .\DarsUnlocker\DarsUnlocker.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:EnableCompressionInSingleFile=true
```

## Build with GitHub Actions

Open the **Actions** tab and run **Build DarsUnlocker** using **Run workflow**, or push a change under `DarsUnlocker/`. Download the `DarsUnlocker-win-x64` artifact from the completed workflow run.

## Security and scope

- Runs with the current user's privileges (`asInvoker`); it does not request administrator elevation automatically.
- No hidden startup entry, watchdog, scheduled task, telemetry, credential collection, DLL injection, or background network connection is implemented.
- ADB support is limited to the visible `adb devices -l` diagnostic.
- This project is a launcher, not a replacement for proprietary UnlockTool/TSM/DFT binaries. Those applications must be obtained from their legitimate publishers and configured locally.
- It does not implement FRP bypass, account removal, credential extraction, or firmware-security circumvention.

## Project layout

- `DarsUnlocker/` — WinForms application source.
- `DarsUnlocker/Models/` — tool configuration model.
- `DarsUnlocker/Services/` — settings, process launching, and ADB diagnostics.
- `.github/workflows/build.yml` — Windows x64 CI build.
