using System.Drawing;
using System.Windows;

namespace PlebTools.AppExpose;

/// <summary>
/// Owns the global shortcut, notification-area lifecycle, and one active overview window.
/// </summary>
internal sealed class AppController : IDisposable
{
    private readonly RightWindowsMinusShortcut _shortcut;
    private readonly System.Windows.Forms.NotifyIcon _trayIcon;
    private readonly HookThread _worker;
    private OverviewWindow? _overview;

    public AppController()
    {
        _shortcut = new RightWindowsMinusShortcut();
        var dispatcher = System.Windows.Application.Current.Dispatcher;
        _shortcut.Pressed += () => dispatcher.BeginInvoke(ShowOverview);

        var menu = new System.Windows.Forms.ContextMenuStrip();
        menu.Items.Add("Show App Exposé    Right Win + -", null, (_, _) => ShowOverview());
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => System.Windows.Application.Current.Shutdown());

        _trayIcon = new System.Windows.Forms.NotifyIcon
        {
            Text = "App Exposé — Right Win + -",
            Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!) ?? SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true,
        };
        _trayIcon.DoubleClick += (_, _) => ShowOverview();
        try
        {
            _worker = new HookThread(_shortcut.Start, _shortcut.Dispose, _shortcut.ResetModifiers);
        }
        catch
        {
            _trayIcon.Dispose();
            throw;
        }
    }

    private void ShowOverview()
    {
        if (_overview is { IsVisible: true })
        {
            _overview.Close();
            return;
        }

        nint focusedWindow = NativeMethods.GetForegroundWindow();
        IReadOnlyList<AppWindow> windows = WindowDiscovery.FindSiblings(focusedWindow);
        if (windows.Count == 0)
        {
            return;
        }

        _overview = new OverviewWindow(windows, focusedWindow);
        _overview.Closed += (_, _) => _overview = null;
        _overview.Show();
        _overview.Activate();
    }

    public void Dispose()
    {
        _overview?.Close();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        _worker.Dispose();
    }
}
