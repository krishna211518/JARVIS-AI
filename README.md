# KR-X JARVIS — Personal AI Assistant

A mobile-friendly, futuristic personal assistant interface for Web, Android and Windows.

## Current foundation
- Existing JARVIS-AI interface and browser voice/chat flows are preserved.
- Product identity updated to **KR-X JARVIS**.
- Added a user-controlled Normal / Danger visual theme toggle (display-only; it does not trigger emergency or security actions).
- Existing secure Cloudflare Worker gateway source and health endpoint are retained.
- Added a redesigned responsive three-column command studio with a live system overview strip, central holographic assistant stage, active browser skills, chat composer, and status panels.
- Existing chat, browser voice, local notes, timer, memory controls and gateway health checks remain wired into the interface.

## Current deployment status
The repository contains a configured Worker endpoint in the frontend. A successful live AI response still depends on the deployed Worker, its Workers AI binding, account availability and a passing `/api/health` check. Do not treat the UI status alone as proof that model requests work.

## Platform plan
1. Web/PWA: stabilize responsive layout, chat, voice input/output and installability.
2. Shared assistant layer: keep chat, settings and command contracts platform-neutral.
3. Android: native Kotlin Activity + local WebView wrapper; device actions use Android system APIs and explicit Android permissions.
4. Windows: .NET 8 WinForms + WebView2 wrapper; device actions use Windows Core Audio, WMI where supported, and workstation APIs.
5. QA: test real devices, browser compatibility, offline/error states and privacy controls.

## Safety and privacy
- Never put API keys, passwords, tokens or private data in frontend code or a public repository.
- Visual Danger Mode is a theme only, not a real-world emergency feature.
- Device actions must be limited, transparent, permission-gated and confirmed before consequential changes.
- Ask a parent/guardian to review account setup and any billing or usage terms before enabling paid services.

## Run locally
Open `index.html` in a modern browser. Microphone support generally requires HTTPS or localhost and browser permission.


## Per-device control foundation
- The interface detects the current browser platform and exposes a **This Device · Control** panel.
- Web-safe actions control only media elements embedded in the current page and the page's fullscreen state. They do not change operating-system volume, brightness, Bluetooth, installed apps, or lock state.
- Native Windows/Android control is intentionally capability-based. A separately installed, signed companion must expose `window.KRXDeviceBridge` with `getCapabilities()`, `requestPermission(action)`, and `execute(action, payload)`. The UI checks the advertised capability and permission before dispatching an action.
- Native action identifiers currently recognized by the command router: `system.volume.up`, `system.volume.down`, `system.volume.mute`, `system.brightness.up`, `system.brightness.down`, and `system.lock`. These are **contracts only** until a platform companion implements and tests them; the browser does not pretend they succeeded.
- Example local commands: “play media”, “pause media”, “mute media”, “increase media volume”, “volume up”, “increase brightness”, and “lock screen”. Native commands return an unavailable message unless a compatible companion is installed.
- Never expose an unrestricted shell/command execution endpoint. Each native action must be allowlisted, permission-checked, logged locally, and require confirmation for consequential operations.

## Remaining platform implementation
1. Android companion: Capacitor native plugin with Android runtime permissions and only supported Android APIs.
2. Windows companion: Tauri native commands with a strict allowlist and Windows capability checks.
3. Build, sign, install and test each package on real hardware before advertising system-level controls as available.


## Device-control safety contract (updated)
- The UI exposes system volume, brightness and lock controls, but they remain unavailable in browser mode until a native companion is installed.
- The web layer accepts only six fixed native action IDs and fails closed unless the companion implements `getCapabilities()`, `requestPermission(action)`, and `execute(action, payload)`.
- Locking requires a separate confirmation prompt. The native companion must independently enforce the same allowlist and permissions; frontend checks are not a security boundary.
- No arbitrary shell commands, scripts, unrestricted app launches or background surveillance are exposed.


## Native application projects
- Android companion source: `native/android`. It bundles the assistant UI and provides allowlisted Android media volume, brightness and device-lock actions behind Android permissions.
- Windows companion source: `native/windows`. It bundles the assistant UI in WebView2 and provides allowlisted Windows master volume, supported monitor brightness (WMI/DDC support varies by device), and workstation lock.
- Both native shells expose the same `KRXDeviceBridge` contract and reject unknown action identifiers. Neither app accepts arbitrary shell commands.
- These projects are source implementations only at this stage. Build, install and physical-device validation are still required before calling either package production-ready.
