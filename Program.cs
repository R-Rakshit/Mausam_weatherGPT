using System.Diagnostics;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MausamApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

class MainForm : Form
{
    readonly WebView2 web = new WebView2();

    public MainForm()
    {
        Text = "Mausam";
        ClientSize = new Size(480, 900);
        MinimumSize = new Size(380, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(10, 45, 120);
        try { Icon = new Icon(Path.Combine(AppContext.BaseDirectory, "mausam.ico")); } catch { }
        web.Dock = DockStyle.Fill;
        Controls.Add(web);
        Load += async (s, e) => await InitAsync();
    }

    async Task InitAsync()
    {
        try
        {
            var data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mausam");
            var env = await CoreWebView2Environment.CreateAsync(null, data,
                new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required"));
            await web.EnsureCoreWebView2Async(env);
            var c = web.CoreWebView2;
            c.PermissionRequested += (s, e) =>
            {
                if (e.PermissionKind == CoreWebView2PermissionKind.Geolocation)
                    e.State = CoreWebView2PermissionState.Allow;
            };
            c.NewWindowRequested += (s, e) =>
            {
                e.Handled = true;
                Process.Start(new ProcessStartInfo(e.Uri) { UseShellExecute = true });
            };
            c.Settings.AreDevToolsEnabled = false;
            c.SetVirtualHostNameToFolderMapping("mausam.test", Path.Combine(AppContext.BaseDirectory, "www"),
                CoreWebView2HostResourceAccessKind.Allow);
            c.Navigate("https://mausam.test/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not start Mausam.\n\nInstall the Microsoft Edge WebView2 Runtime from:\nhttps://developer.microsoft.com/microsoft-edge/webview2\n\n" + ex.Message,
                "Mausam", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }
}
