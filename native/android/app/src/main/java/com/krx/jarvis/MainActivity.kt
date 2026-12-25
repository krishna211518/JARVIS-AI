package com.krx.jarvis

import android.app.Activity
import android.app.admin.DevicePolicyManager
import android.content.ComponentName
import android.content.Context
import android.content.Intent
import android.media.AudioManager
import android.net.Uri
import android.os.Bundle
import android.provider.Settings
import android.webkit.JavascriptInterface
import android.webkit.WebChromeClient
import android.webkit.WebView
import android.webkit.WebViewClient
import org.json.JSONArray
import org.json.JSONObject

class MainActivity : Activity() {
    private lateinit var webView: WebView
    private val adminComponent by lazy { ComponentName(this, JarvisDeviceAdminReceiver::class.java) }
    private val allowed = setOf(
        "system.volume.up", "system.volume.down", "system.volume.mute",
        "system.brightness.up", "system.brightness.down", "system.lock"
    )

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        webView = WebView(this)
        webView.settings.javaScriptEnabled = true
        webView.settings.domStorageEnabled = true
        webView.settings.allowFileAccess = false
        webView.settings.allowContentAccess = false
        webView.settings.allowFileAccessFromFileURLs = false
        webView.settings.allowUniversalAccessFromFileURLs = false
        webView.webViewClient = object : WebViewClient() {
            override fun shouldOverrideUrlLoading(view: WebView?, url: String?): Boolean {
                val uri = url?.let { Uri.parse(it) } ?: return true
                return uri.scheme != "https" || uri.host != "krishna211518.github.io"
            }
        }
        webView.webChromeClient = WebChromeClient()
        webView.addJavascriptInterface(AndroidDeviceBridge(this), "KRXDeviceBridge")
        setContentView(webView)
        val html = assets.open("index.html").bufferedReader().use { it.readText() }
        // Use the approved GitHub Pages origin so the existing Cloudflare Worker CORS policy applies.
        webView.loadDataWithBaseURL(
            "https://krishna211518.github.io/JARVIS-AI/",
            html,
            "text/html",
            "UTF-8",
            null
        )
    }

    inner class AndroidDeviceBridge(private val context: Context) {
        @JavascriptInterface
        fun getCapabilities(): String = JSONArray(allowed.toList()).toString()

        @JavascriptInterface
        fun requestPermission(action: String): Boolean {
            if (action !in allowed) return false
            return when (action) {
                "system.brightness.up", "system.brightness.down" -> {
                    if (Settings.System.canWrite(context)) true else {
                        runOnUiThread {
                            val intent = Intent(Settings.ACTION_MANAGE_WRITE_SETTINGS).apply {
                                data = Uri.parse("package:" + packageName)
                            }
                            startActivity(intent)
                        }
                        false
                    }
                }
                "system.lock" -> {
                    val dpm = getSystemService(DEVICE_POLICY_SERVICE) as DevicePolicyManager
                    if (dpm.isAdminActive(adminComponent)) true else {
                        runOnUiThread {
                            val intent = Intent(DevicePolicyManager.ACTION_ADD_DEVICE_ADMIN).apply {
                                putExtra(DevicePolicyManager.EXTRA_DEVICE_ADMIN, adminComponent)
                                putExtra(DevicePolicyManager.EXTRA_ADD_EXPLANATION,
                                    "Enable only if you want KR-X JARVIS to lock this device when you explicitly ask.")
                            }
                            startActivity(intent)
                        }
                        false
                    }
                }
                else -> true
            }
        }

        @JavascriptInterface
        fun execute(action: String, payload: String): String {
            if (action !in allowed) return response(false, "Blocked: action is not allowed.")
            return try {
                when (action) {
                    "system.volume.up", "system.volume.down", "system.volume.mute" -> {
                        val audio = getSystemService(AUDIO_SERVICE) as AudioManager
                        val direction = when (action) {
                            "system.volume.up" -> AudioManager.ADJUST_RAISE
                            "system.volume.down" -> AudioManager.ADJUST_LOWER
                            else -> AudioManager.ADJUST_MUTE
                        }
                        audio.adjustStreamVolume(AudioManager.STREAM_MUSIC, direction, AudioManager.FLAG_SHOW_UI)
                        response(true, "Android media volume command sent.")
                    }
                    "system.brightness.up", "system.brightness.down" -> {
                        if (!Settings.System.canWrite(context)) return response(false, "Allow Modify System Settings, then repeat the command.")
                        val current = Settings.System.getInt(contentResolver, Settings.System.SCREEN_BRIGHTNESS, 128)
                        Settings.System.putInt(contentResolver, Settings.System.SCREEN_BRIGHTNESS_MODE, Settings.System.SCREEN_BRIGHTNESS_MODE_MANUAL)
                        val delta = if (action.endsWith(".up")) 25 else -25
                        val updated = (current + delta).coerceIn(10, 255)
                        val saved = Settings.System.putInt(contentResolver, Settings.System.SCREEN_BRIGHTNESS, updated)
                        response(saved, if (saved) "Android screen brightness updated." else "Android rejected the brightness change.")
                    }
                    "system.lock" -> {
                        val dpm = getSystemService(DEVICE_POLICY_SERVICE) as DevicePolicyManager
                        if (!dpm.isAdminActive(adminComponent)) return response(false, "Activate device-admin permission, then repeat.")
                        dpm.lockNow()
                        response(true, "Android device lock requested.")
                    }
                    else -> response(false, "Unsupported action.")
                }
            } catch (error: Exception) {
                response(false, "Android action failed: " + (error.message ?: "unknown error"))
            }
        }

        private fun response(ok: Boolean, message: String) =
            JSONObject().put("ok", ok).put("message", message).toString()
    }

    @Deprecated("Deprecated in Android API")
    override fun onBackPressed() {
        if (::webView.isInitialized && webView.canGoBack()) webView.goBack() else super.onBackPressed()
    }
}
