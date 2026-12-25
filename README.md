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
3. Android: package the web experience with Capacitor; request microphone and other permissions only when needed.
4. Windows: package with Tauri; add native integrations behind explicit permissions and confirmations.
5. QA: test real devices, browser compatibility, offline/error states and privacy controls.

## Safety and privacy
- Never put API keys, passwords, tokens or private data in frontend code or a public repository.
- Visual Danger Mode is a theme only, not a real-world emergency feature.
- Device actions must be limited, transparent, permission-gated and confirmed before consequential changes.
- Ask a parent/guardian to review account setup and any billing or usage terms before enabling paid services.

## Run locally
Open `index.html` in a modern browser. Microphone support generally requires HTTPS or localhost and browser permission.
