# KR-X JARVIS — Windows companion

A Windows desktop shell for the existing assistant UI. It uses WebView2 with a virtual-host mapping on the existing GitHub Pages origin so the configured Cloudflare Worker CORS allowlist remains compatible and exposes only a fixed native bridge.

## Implemented in source
- Master audio volume up/down and mute through NAudio/Core Audio.
- Display brightness up/down through WMI where the monitor and driver expose WMI brightness methods.
- Workstation lock through the Windows LockWorkStation API.

## Build
- Windows 10/11
- .NET 8 SDK
- WebView2 Runtime (usually present on current Windows installations)

Open `KRX.JARVIS.Windows.csproj` in Visual Studio, restore NuGet packages, and build for x64. The assistant HTML is bundled under `Assets/index.html`.

## Security
- Only six fixed action identifiers are accepted.
- The WebView2 host object is exposed to the bundled local app origin; external navigation is cancelled.
- The process runs as the current user (`asInvoker`), not administrator.
- No arbitrary shell commands, script execution, process launching, or background monitoring are exposed.
- Lock requires the assistant UI's explicit confirmation prompt.

## Limitations
- Brightness is hardware/driver dependent. Many external displays do not expose WMI brightness controls.
- This source has not been compiled or tested on Windows hardware in this environment. Build and test before distributing.
