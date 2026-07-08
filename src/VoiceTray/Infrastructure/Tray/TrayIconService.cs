using System.Drawing;
using System.Windows.Forms;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using VoiceTray.Contracts.Tray;

namespace VoiceTray.Infrastructure.Tray;

public sealed class TrayIconService(ILogger<TrayIconService> logger) : ITrayIconService
{
    private readonly Dispatcher _dispatcher = Dispatcher.CurrentDispatcher;
    private NotifyIcon? _notifyIcon;

    public event EventHandler? OpenRequested;

    public event EventHandler? StartRequested;

    public event EventHandler? StopRequested;

    public event EventHandler? SettingsRequested;

    public event EventHandler? ExitRequested;

    public void Initialize()
    {
        _notifyIcon = new NotifyIcon
        {
            Icon = GetApplicationIcon(),
            Text = "VoiceTray",
            Visible = true,
            ContextMenuStrip = BuildContextMenu()
        };

        _notifyIcon.DoubleClick += (_, _) => RaiseOnDispatcher(OpenRequested);
        logger.LogInformation("Tray icon initialized.");
    }

    private static Icon GetApplicationIcon()
        => Icon.ExtractAssociatedIcon(Environment.ProcessPath ?? System.Windows.Forms.Application.ExecutablePath) ?? SystemIcons.Application;

    public void Dispose()
    {
        if (_notifyIcon is null)
        {
            return;
        }

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _notifyIcon = null;
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Open", null, (_, _) => RaiseOnDispatcher(OpenRequested));
        menu.Items.Add("Start Dictation", null, (_, _) => RaiseOnDispatcher(StartRequested));
        menu.Items.Add("Stop Dictation", null, (_, _) => RaiseOnDispatcher(StopRequested));
        menu.Items.Add("Settings", null, (_, _) => RaiseOnDispatcher(SettingsRequested));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => RaiseOnDispatcher(ExitRequested));
        return menu;
    }

    private void RaiseOnDispatcher(EventHandler? handler)
    {
        if (handler is null)
        {
            return;
        }

        if (_dispatcher.CheckAccess())
        {
            handler.Invoke(this, EventArgs.Empty);
            return;
        }

        _dispatcher.BeginInvoke(() => handler.Invoke(this, EventArgs.Empty));
    }
}
