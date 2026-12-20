using System.Drawing;

namespace PlebTools.MacControls;

/// <summary>
/// Owns the keyboard hook and notification-area lifecycle.
/// </summary>
internal sealed class MacControlsContext : ApplicationContext
{
    private readonly MacKeyboardHook _keyboardHook;
    private readonly HookThread _worker;
    private readonly NotifyIcon _trayIcon;
    private readonly ToolStripMenuItem _enabledItem;
    private readonly bool _swapLeftWinAlt;
    private bool _enabled = true;

    public MacControlsContext(bool swapLeftWinAlt = false)
    {
        _swapLeftWinAlt = swapLeftWinAlt;
        PowerToysConflictReport conflicts = PowerToysConflictDetector.Detect();
        if (conflicts.Conflicts.Count > 0)
        {
            string details = string.Join(Environment.NewLine, conflicts.Conflicts.Select(item => $"- {item}"));
            throw new InvalidOperationException(
                $"PowerToys still owns keyboard mappings that overlap Mac Controls:{Environment.NewLine}{Environment.NewLine}" +
                $"{details}{Environment.NewLine}{Environment.NewLine}" +
                "Run install.ps1 -Apply from the Mac Controls folder. It backs up the active PowerToys profile and removes only the overlapping entries.");
        }

        _keyboardHook = swapLeftWinAlt
            ? new MacKeyboardHook(commandKey: VirtualKeys.LeftAlt, optionKey: VirtualKeys.LeftWindows)
            : new MacKeyboardHook();
        _enabledItem = new ToolStripMenuItem("Enabled")
        {
            Checked = true,
            CheckOnClick = true,
        };
        _enabledItem.CheckedChanged += (_, _) => SetEnabled(_enabledItem.Checked);

        var menu = new ContextMenuStrip();
        menu.Items.Add(_enabledItem);
        menu.Items.Add("Reset modifiers", null, (_, _) => ResetModifiers());
        menu.Items.Add("Shortcut reference", null, (_, _) => ShowShortcutReference());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitThread());

        _trayIcon = new NotifyIcon
        {
            Text = "Mac Controls: enabled",
            Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!) ?? SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true,
        };
        _trayIcon.DoubleClick += (_, _) => ShowShortcutReference();

        // Install the global hook only after every fallible tray/UI object has
        // been created, so a constructor failure cannot leave an orphaned hook.
        try
        {
            _worker = new HookThread(_keyboardHook.Start, _keyboardHook.Dispose, _keyboardHook.ResetModifiers);
        }
        catch
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            throw;
        }
    }

    private void ResetModifiers()
    {
        if (_enabled) _worker.Invoke(_keyboardHook.ResetModifiers);
    }

    private void SetEnabled(bool enabled)
    {
        if (_enabled == enabled)
        {
            return;
        }

        _enabled = enabled;
        if (enabled)
        {
            bool started = false;
            _worker.Invoke(() => started = _keyboardHook.Start());
            if (!started)
            {
                _enabled = false;
                _enabledItem.Checked = false;
                MessageBox.Show(
                    "The keyboard hook could not be re-enabled.",
                    "Mac Controls",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        else
        {
            _worker.Invoke(_keyboardHook.Stop);
        }

        _trayIcon.Text = _enabled ? "Mac Controls: enabled" : "Mac Controls: suspended";
    }

    private void ShowShortcutReference()
    {
        string commandKey = _swapLeftWinAlt ? "Left Alt" : "Left Win";
        string optionKey = _swapLeftWinAlt ? "Left Win" : "Left Alt";
        MessageBox.Show(
            "Left Win + Left Shift + Č (4): capture part of the screen\n\n" +
            $"{commandKey} behaves like Command (Ctrl for ordinary shortcuts).\n\n" +
            $"{commandKey} + Left/Right: start/end of line\n" +
            $"{commandKey} + Up/Down: start/end of document\n" +
            $"{commandKey} + Backspace: delete to start of line\n\n" +
            $"{optionKey} + arrows: move by word or paragraph\n" +
            $"{optionKey} + Backspace: delete previous word\n\n" +
            $"{optionKey} + mapped symbol key: use the personal Unicode symbol layer\n" +
            $"Other {optionKey} chords: normal Windows Alt shortcuts\n" +
            $"{optionKey} + J: insert an apostrophe\n\n" +
            "Y/Z and the OEM layout key use the existing personal swaps.\n\n" +
            "Hold Shift with any navigation shortcut to extend the selection.\n" +
            "Tap Escape twice to reset stuck modifiers.",
            "Mac Controls shortcuts",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    protected override void ExitThreadCore()
    {
        _enabled = false;
        _worker.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        base.ExitThreadCore();
    }
}
