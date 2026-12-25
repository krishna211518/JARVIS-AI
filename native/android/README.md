# KR-X JARVIS — Android companion

This project wraps the existing assistant UI in a local Android WebView and exposes a narrow JavaScript bridge.

## Native actions implemented in source
- Media-stream volume up/down/mute through Android AudioManager.
- Screen brightness up/down through the special Modify System Settings permission.
- Device lock through Android Device Administrator. The user must explicitly activate this permission.

## Build
1. Open `native/android` in Android Studio.
2. Use JDK 17 and allow Gradle sync to download the Android Gradle Plugin.
3. Build > Build APK(s), then install the debug APK on a test Android device.
4. Test each action. Device-admin access and Modify System Settings can be revoked in Android Settings.

No release signing key or production APK is included.

## Permission behavior
- Brightness opens Android's system settings page; repeat the command after granting access.
- Lock opens Android's Device Administrator activation screen; repeat the command after activation.
- Lock requires an additional confirmation in the web UI.
- Native code independently enforces the fixed action allowlist. No arbitrary shell command, arbitrary app launch, remote control or background monitoring API is exposed.

## Limitations
- Source has not yet been compiled or tested on physical hardware in this environment.
- Microphone behavior inside Android WebView still needs a separate permission and device test.
- Windows native companion is a separate pending implementation.


The repository includes an Android GitHub Actions build workflow. Check its latest run before relying on a generated APK; CI status can differ from source-level review.
