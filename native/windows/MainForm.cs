using Microsoft.Web.WebView2.Core;

namespace KRX.JARVIS.Windows;

public sealed class MainForm : Form
{
    private readonly Microsoft.Web.WebView2.WinForms.WebView2 browser = new() { Dock = DockStyle.Fill };

    public MainForm()
    {
        Text = "KR-X JARVIS";
        Width = 1440;
        Height = 920;
        MinimumSize = new Size(900, 650);
        BackColor = Color.FromArgb(3, 8, 17);
        Controls.Add(browser);
        Load += InitializeAssistant;
    }

    private async void InitializeAssistant(object? sender, EventArgs e)
    {
        try
        {
            await browser.EnsureCoreWebView2Async();
            var core = browser.CoreWebView2;
            core.Settings.AreHostObjectsAllowed = true;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.AddHostObjectToScript("nativeBridge", new WindowsDeviceBridge());
            await core.AddScriptToExecuteOnDocumentCreatedAsync(@"
                (() => {
                  const host = () => window.chrome?.webview?.hostObjects?.sync?.nativeBridge;
                  Object.defineProperty(window, 'KRXDeviceBridge', {
                    configurable: false,
                    value: {
                      getCapabilities: () => host().getCapabilities(),
                      requestPermission: action => host().requestPermission(action),
                      execute: (action, payload) => host().execute(action, JSON.stringify(payload || {}))
                    }
                  });
                })();");
            var assets = Path.Combine(AppContext.BaseDirectory, "Assets");
            core.SetVirtualHostNameToFolderMapping("krishna211518.github.io", assets, CoreWebView2HostResourceAccessKind.DenyCors);
            core.NavigationStarting += (_, args) =>
            {
                if (!Uri.TryCreate(args.Uri, UriKind.Absolute, out var uri) ||
                    !string.Equals(uri.Host, "krishna211518.github.io", StringComparison.OrdinalIgnoreCase) ||
                    uri.Scheme != Uri.UriSchemeHttps)
                    args.Cancel = true;
            };
            browser.Source = new Uri("https://krishna211518.github.io/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show("KR-X JARVIS could not initialize its local assistant UI.\n\n" + ex.Message,
                "Startup error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
