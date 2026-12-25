using System.Management;
using System.Runtime.InteropServices;
using System.Text.Json;
using NAudio.CoreAudioApi;

namespace KRX.JARVIS.Windows;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDual)]
public sealed class WindowsDeviceBridge
{
    private static readonly HashSet<string> Allowed = new(StringComparer.Ordinal)
    {
        "system.volume.up", "system.volume.down", "system.volume.mute",
        "system.brightness.up", "system.brightness.down", "system.lock"
    };

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool LockWorkStation();

    public string getCapabilities() => JsonSerializer.Serialize(Allowed);

    public bool requestPermission(string action)
    {
        if (!Allowed.Contains(action)) return false;
        if (action.StartsWith("system.brightness.", StringComparison.Ordinal))
            return TryReadBrightness(out _);
        return true;
    }

    public string execute(string action, string payload)
    {
        if (!Allowed.Contains(action)) return Result(false, "Blocked: action is not allowlisted.");
        try
        {
            return action switch
            {
                "system.volume.up" => ChangeVolume(0.05f),
                "system.volume.down" => ChangeVolume(-0.05f),
                "system.volume.mute" => ToggleMute(),
                "system.brightness.up" => ChangeBrightness(10),
                "system.brightness.down" => ChangeBrightness(-10),
                "system.lock" => LockWorkStation()
                    ? Result(true, "Windows workstation lock requested.")
                    : Result(false, "Windows refused the workstation lock request."),
                _ => Result(false, "Unsupported action.")
            };
        }
        catch (Exception ex)
        {
            return Result(false, "Windows action failed: " + ex.Message);
        }
    }

    private static string ChangeVolume(float delta)
    {
        using var enumerator = new MMDeviceEnumerator();
        using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        var endpoint = device.AudioEndpointVolume;
        endpoint.Mute = false;
        endpoint.MasterVolumeLevelScalar = Math.Clamp(endpoint.MasterVolumeLevelScalar + delta, 0f, 1f);
        return Result(true, "Windows master volume updated to " +
            Math.Round(endpoint.MasterVolumeLevelScalar * 100) + "%.");
    }

    private static string ToggleMute()
    {
        using var enumerator = new MMDeviceEnumerator();
        using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        device.AudioEndpointVolume.Mute = !device.AudioEndpointVolume.Mute;
        return Result(true, device.AudioEndpointVolume.Mute ? "Windows audio muted." : "Windows audio unmuted.");
    }

    private static bool TryReadBrightness(out byte brightness)
    {
        brightness = 0;
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM WmiMonitorBrightness");
            using var results = searcher.Get();
            foreach (ManagementObject item in results)
            {
                brightness = Convert.ToByte(item["CurrentBrightness"]);
                item.Dispose();
                return true;
            }
        }
        catch { }
        return false;
    }

    private static string ChangeBrightness(int delta)
    {
        if (!TryReadBrightness(out var current))
            return Result(false, "This display does not expose brightness through Windows WMI. External monitor support varies.");
        var next = (byte)Math.Clamp(current + delta, 0, 100);
        using var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM WmiMonitorBrightnessMethods");
        using var results = searcher.Get();
        foreach (ManagementObject method in results)
        {
            using (method)
            {
                var args = method.GetMethodParameters("WmiSetBrightness");
                args["Timeout"] = (uint)1;
                args["Brightness"] = next;
                using var output = method.InvokeMethod("WmiSetBrightness", args, null);
                var code = Convert.ToUInt32(output?["ReturnValue"] ?? 1u);
                return code == 0
                    ? Result(true, "Windows display brightness updated to " + next + "%.")
                    : Result(false, "Monitor rejected the brightness request (WMI code " + code + ").");
            }
        }
        return Result(false, "No brightness-capable monitor was found.");
    }

    private static string Result(bool ok, string message) =>
        JsonSerializer.Serialize(new { ok, message });
}
