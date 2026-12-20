using Microsoft.Win32;
using System.Windows.Forms;

namespace PlebTools;

/// <summary>
/// Windows dispatches low-level keyboard events to the installing thread.
/// Keep its message loop independent of tray menus and WPF window capture.
/// </summary>
internal sealed class HookThread : IDisposable
{
    // A complete screenshot chord must bypass both hooks. App Exposé would
    // otherwise defer Right Win until after the S key had already arrived.
    internal const nuint ScreenshotMarker = 0x534E4950;
    // A replay of Copilot's synthetic Right Win must not look like a second
    // physical owner to Mac Controls, regardless of hook installation order.
    internal const nuint AppExposeReplayMarker = 0x415850;

    private readonly Thread _thread;
    private readonly TaskCompletionSource<Control> _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Control _dispatcher;
    private readonly Action? _reset;
    private volatile bool _disposed;

    internal HookThread(Func<bool> install, Action uninstall, Action? reset = null)
    {
        _reset = reset;
        _thread = new Thread(() =>
        {
            try
            {
                using var dispatcher = new Control();
                _ = dispatcher.Handle;
                dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        if (!install())
                            throw new InvalidOperationException("Windows could not install the keyboard hook.");
                        _ready.SetResult(dispatcher);
                    }
                    catch (Exception error)
                    {
                        _ready.SetException(error);
                        Application.ExitThread();
                    }
                });
                Application.Run();
            }
            catch (Exception error) when (_ready.TrySetException(error))
            {
                // Constructor observes startup errors on the calling thread.
            }
            finally
            {
                uninstall();
            }
        }) { IsBackground = true, Name = "Keyboard hook" };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        _dispatcher = _ready.Task.GetAwaiter().GetResult();
        SystemEvents.SessionSwitch += OnSessionSwitch;
        SystemEvents.PowerModeChanged += OnPowerModeChanged;
    }

    private void OnSessionSwitch(object sender, SessionSwitchEventArgs args)
    {
        if (args.Reason is SessionSwitchReason.SessionLock or SessionSwitchReason.SessionUnlock
            or SessionSwitchReason.RemoteConnect or SessionSwitchReason.RemoteDisconnect)
            ResetModifiers();
    }

    private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs args)
    {
        if (args.Mode is PowerModes.Suspend or PowerModes.Resume) ResetModifiers();
    }

    private void ResetModifiers()
    {
        if (!_disposed && _reset is not null) Invoke(_reset);
    }

    internal void Invoke(Action action) => _dispatcher.Invoke(action);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        SystemEvents.SessionSwitch -= OnSessionSwitch;
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        _dispatcher.BeginInvoke(Application.ExitThread);
        _thread.Join();
    }
}
