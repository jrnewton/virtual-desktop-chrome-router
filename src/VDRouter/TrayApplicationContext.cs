using System.Drawing;

namespace VDRouter;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly System.Windows.Forms.Timer _statusTimer;
    private readonly AppSettings _settings;
    private bool _isDefaultBrowser;

    public TrayApplicationContext()
    {
        _settings = AppSettings.Load();

        _trayIcon = new NotifyIcon
        {
            Icon = CreateIcon(true),
            Text = "VDRouter - Virtual Desktop Chrome Router",
            Visible = true,
            ContextMenuStrip = BuildContextMenu(),
        };

        _trayIcon.DoubleClick += (_, _) => OnOpenDefaultAppsSettings();

        // Periodically check if we're still the default browser
        _statusTimer = new System.Windows.Forms.Timer { Interval = 30000 };
        _statusTimer.Tick += (_, _) => UpdateStatus();
        _statusTimer.Start();

        UpdateStatus();
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();

        var statusItem = new ToolStripMenuItem("Status: checking...")
        {
            Name = "status",
            Enabled = false,
        };
        menu.Items.Add(statusItem);

        menu.Items.Add(new ToolStripSeparator());

        var registerItem = new ToolStripMenuItem("Register as Browser", null, (_, _) => OnRegister())
        {
            Name = "register",
        };
        menu.Items.Add(registerItem);

        var unregisterItem = new ToolStripMenuItem("Unregister", null, (_, _) => OnUnregister())
        {
            Name = "unregister",
        };
        menu.Items.Add(unregisterItem);

        var defaultItem = new ToolStripMenuItem("Set as Default Browser...", null,
            (_, _) => OnOpenDefaultAppsSettings())
        {
            Name = "setDefault",
        };
        menu.Items.Add(defaultItem);

        menu.Items.Add(new ToolStripSeparator());

        var startupItem = new ToolStripMenuItem("Run at Startup", null, (_, _) => OnToggleStartup())
        {
            Name = "startup",
            Checked = StartupManager.IsEnabled(),
        };
        menu.Items.Add(startupItem);

        menu.Items.Add(new ToolStripSeparator());

        var exitItem = new ToolStripMenuItem("Exit", null, (_, _) => OnExit());
        menu.Items.Add(exitItem);

        menu.Opening += (_, _) => RefreshMenuState(menu);

        return menu;
    }

    private void RefreshMenuState(ContextMenuStrip menu)
    {
        var isRegistered = BrowserRegistration.IsRegistered();
        _isDefaultBrowser = BrowserRegistration.IsDefaultBrowser();

        var statusItem = menu.Items["status"] as ToolStripMenuItem;
        if (statusItem != null)
        {
            if (!isRegistered)
                statusItem.Text = "Status: Not registered";
            else if (_isDefaultBrowser)
                statusItem.Text = "Status: Default browser (active)";
            else
                statusItem.Text = "Status: Registered (not default)";
        }

        var registerItem = menu.Items["register"];
        if (registerItem != null) registerItem.Enabled = !isRegistered;

        var unregisterItem = menu.Items["unregister"];
        if (unregisterItem != null) unregisterItem.Enabled = isRegistered;

        var startupItem = menu.Items["startup"] as ToolStripMenuItem;
        if (startupItem != null) startupItem.Checked = StartupManager.IsEnabled();
    }

    private void UpdateStatus()
    {
        var isRegistered = BrowserRegistration.IsRegistered();
        _isDefaultBrowser = isRegistered && BrowserRegistration.IsDefaultBrowser();

        _trayIcon.Icon = CreateIcon(_isDefaultBrowser || !isRegistered);

        if (isRegistered && !_isDefaultBrowser)
        {
            _trayIcon.Text = "VDRouter - Not set as default browser";
        }
        else
        {
            _trayIcon.Text = "VDRouter - Virtual Desktop Chrome Router";
        }
    }

    private void OnRegister()
    {
        var exePath = Application.ExecutablePath;
        BrowserRegistration.Register(exePath);
        UpdateStatus();
        _trayIcon.ShowBalloonTip(3000, "VDRouter",
            "Registered as a browser. Open Settings to set as default.",
            ToolTipIcon.Info);
    }

    private void OnUnregister()
    {
        BrowserRegistration.Unregister();
        StartupManager.Disable();
        UpdateStatus();
        _trayIcon.ShowBalloonTip(3000, "VDRouter",
            "Browser registration removed.",
            ToolTipIcon.Info);
    }

    private void OnOpenDefaultAppsSettings()
    {
        BrowserRegistration.OpenDefaultBrowserSettings();
    }

    private void OnToggleStartup()
    {
        if (StartupManager.IsEnabled())
        {
            StartupManager.Disable();
            _settings.RunAtStartup = false;
        }
        else
        {
            StartupManager.Enable();
            _settings.RunAtStartup = true;
        }
        _settings.Save();
    }

    private void OnExit()
    {
        _statusTimer.Stop();
        _trayIcon.Visible = false;
        Application.Exit();
    }

    private static Icon CreateIcon(bool normal)
    {
        // Create a simple programmatic icon - a colored circle
        var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            // Draw a circle
            var color = normal ? Color.FromArgb(66, 133, 244) : Color.FromArgb(234, 67, 53);
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, 2, 2, 28, 28);

            // Draw "V" letter
            using var pen = new Pen(Color.White, 3);
            g.DrawLine(pen, 8, 10, 16, 22);
            g.DrawLine(pen, 16, 22, 24, 10);

            if (!normal)
            {
                // Draw warning indicator (small yellow dot)
                using var warnBrush = new SolidBrush(Color.Yellow);
                g.FillEllipse(warnBrush, 20, 20, 10, 10);
            }
        }
        return Icon.FromHandle(bmp.GetHicon());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _statusTimer?.Dispose();
            _trayIcon?.Dispose();
        }
        base.Dispose(disposing);
    }
}
