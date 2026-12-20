using System.Runtime.InteropServices;

namespace PlebTools.MacControls;

/// <summary>
/// Maps physical Left Win to Left Ctrl and translates only the requested
/// Command/Option text-editing chords. Right-side modifiers remain untouched.
/// </summary>
internal sealed class MacKeyboardHook : IDisposable
{
    private const int LowLevelKeyboardHook = 13;
    private const int KeyDown = 0x0100;
    private const int KeyUp = 0x0101;
    private const int SystemKeyDown = 0x0104;
    private const int SystemKeyUp = 0x0105;
    private const uint KeyboardInput = 1;
    private const uint ExtendedKey = 0x0001;
    private const uint KeyUpFlag = 0x0002;
    private const uint UnicodeKey = 0x0004;
    internal static readonly nuint ReplayMarker = 0x4D414343;
    private static readonly IReadOnlyDictionary<ushort, ushort> OwnedKeyMappings =
        new Dictionary<ushort, ushort>
        {
            [VirtualKeys.Y] = VirtualKeys.Z,
            [VirtualKeys.Z] = VirtualKeys.Y,
            [VirtualKeys.Oem5] = VirtualKeys.Oem102,
        };
    private static readonly IReadOnlyDictionary<ushort, string> OwnedLeftAltTextShortcuts =
        new Dictionary<ushort, string>
        {
            [VirtualKeys.J] = "'",
            [0x30] = ")",
            [0x31] = "!",
            [0x32] = "@",
            [0x33] = "#",
            [0x34] = "$",
            [0x35] = "%",
            [0x36] = "^",
            [0x37] = "&",
            [0x38] = "*",
            [0x39] = "(",
            [0x45] = "€",
            [0xBA] = ";",
            [0xBB] = "=",
            [0xBC] = "<",
            [0xBD] = "-",
            [0xBE] = ">",
            [0xBF] = "/",
            [0xC0] = "`",
            [0xDB] = "[",
            [0xDC] = "\\",
            [0xDD] = "]",
            [0xDE] = "¤",
            [0xE2] = "ß",
        };

    private readonly NativeMethods.LowLevelKeyboardProc _callback;
    private readonly HashSet<ushort> _suppressedActionKeys = [];
    private readonly IReadOnlyDictionary<ushort, string> _leftAltTextShortcuts;
    private readonly ushort _commandKey;
    private readonly ushort _optionKey;
    private readonly ushort? _copilotKey;
    private readonly Func<IReadOnlyList<KeyboardStroke>, int>? _write;
    private readonly HashSet<ushort> _pendingReleases = [];
    private readonly System.Windows.Forms.Timer _retry = new() { Interval = 150 };
    private long? _lastEscapeUp;
    private nint _hook;
    private bool _commandDown;
    private bool _passthroughCommandUntilReleased;
    private bool _mappedControlDown;
    private bool _optionDown;
    private bool _passthroughOptionUntilReleased;
    private bool _optionForwarded;
    private bool _optionShortcutUsed;
    private bool _rightAltDown;
    private bool _leftControlDown;
    private bool _rightControlDown;
    private bool _rightWindowsDown;
    private bool _copilotKeyDown;
    private bool _copilotRightWindowsDown;
    private bool _pendingCopilotShift;
    private bool _forwardedShift;
    private bool _leftShiftDown;
    private bool _rightShiftDown;
    private bool _disposed;
    private long _observedEventCount;
    private long _translatedActionCount;

    internal long ObservedEventCount => Interlocked.Read(ref _observedEventCount);
    internal long TranslatedActionCount => Interlocked.Read(ref _translatedActionCount);
    internal static ushort RemapOwnedKey(ushort key) =>
        OwnedKeyMappings.TryGetValue(key, out ushort mapped) ? mapped : key;

    internal static bool TryGetOwnedLeftAltText(ushort key, out string text) =>
        OwnedLeftAltTextShortcuts.TryGetValue(key, out text!);

    public MacKeyboardHook(
        ushort commandKey = VirtualKeys.LeftWindows,
        ushort optionKey = VirtualKeys.LeftAlt,
        IReadOnlyDictionary<ushort, string>? leftAltTextShortcuts = null,
        ushort? copilotKey = VirtualKeys.F23,
        Func<IReadOnlyList<KeyboardStroke>, int>? write = null)
    {
        _commandKey = commandKey;
        _optionKey = optionKey;
        _leftAltTextShortcuts = leftAltTextShortcuts ?? OwnedLeftAltTextShortcuts;
        _copilotKey = copilotKey;
        _callback = HandleKeyboardEvent;
        _write = write;
        _retry.Tick += (_, _) => RetryReleases();
    }

    public bool Start()
    {
        if (_hook != nint.Zero)
        {
            return true;
        }

        RefreshPhysicalModifierState();
        _passthroughCommandUntilReleased = IsPhysicalKeyDown(_commandKey);
        _passthroughOptionUntilReleased = IsPhysicalKeyDown(_optionKey);
        RetryReleases();
        _hook = NativeMethods.SetWindowsHookEx(LowLevelKeyboardHook, _callback, nint.Zero, 0);
        return _hook != nint.Zero;
    }

    public void Stop()
    {
        ResetModifiers();
        if (_hook != nint.Zero)
        {
            NativeMethods.UnhookWindowsHookEx(_hook);
            _hook = nint.Zero;
        }

        RetryReleases();
    }

    // A session change can swallow a physical key-up. Release only keys we own.
    internal void ResetModifiers()
    {
        ReleaseCopilotRightWindows();
        ReleaseMappedControl();
        ReleaseForwardedOption();
        if (_forwardedShift)
        {
            SendRelease(VirtualKeys.LeftShift);
            _forwardedShift = false;
        }
        ResetState();
        _lastEscapeUp = null;
    }

    private nint HandleKeyboardEvent(int code, nint message, nint data)
    {
        if (code < 0)
        {
            return NativeMethods.CallNextHookEx(_hook, code, message, data);
        }

        NativeMethods.KBDLLHOOKSTRUCT keyboard =
            Marshal.PtrToStructure<NativeMethods.KBDLLHOOKSTRUCT>(data);
        if (keyboard.ExtraInfo == ReplayMarker || keyboard.ExtraInfo == HookThread.AppExposeReplayMarker ||
            keyboard.ExtraInfo == HookThread.ScreenshotMarker)
        {
            return NativeMethods.CallNextHookEx(_hook, code, message, data);
        }

        Interlocked.Increment(ref _observedEventCount);
        int eventMessage = message.ToInt32();
        bool isDown = eventMessage is KeyDown or SystemKeyDown;
        bool isUp = eventMessage is KeyUp or SystemKeyUp;
        if (!isDown && !isUp)
        {
            return NativeMethods.CallNextHookEx(_hook, code, message, data);
        }

        return ProcessKey((ushort)keyboard.VirtualKey, isDown)
            ? 1
            : NativeMethods.CallNextHookEx(_hook, code, message, data);
    }

    internal bool ProcessKey(ushort key, bool isDown)
    {
        bool isUp = !isDown;
        if (key == 0x1B) // Two separate Escape taps, never auto-repeat.
        {
            long now = Environment.TickCount64;
            if (isDown && _lastEscapeUp is long previous && now - previous <= 600)
                ResetModifiers();
            _lastEscapeUp = isUp ? now : null;
        }
        else if (isDown)
        {
            _lastEscapeUp = null;
        }

        if (key == _commandKey)
        {
            if (_passthroughCommandUntilReleased)
            {
                if (isUp)
                {
                    _passthroughCommandUntilReleased = false;
                }

                return false;
            }

            if (isDown && !_commandDown)
            {
                _commandDown = true;
                PressMappedControl();
            }
            else if (isUp)
            {
                _commandDown = false;
                ReleaseMappedControl();
                TryReleaseCopilotRightWindows();
            }

            return true;
        }

        if (key == _optionKey)
        {
            if (_passthroughOptionUntilReleased)
            {
                if (isUp)
                {
                    _passthroughOptionUntilReleased = false;
                }

                return false;
            }

            if (isDown)
            {
                if (!_optionDown)
                {
                    _optionDown = true;
                    _optionForwarded = false;
                    _optionShortcutUsed = false;
                }

                return true;
            }

            if (isUp && _optionDown)
            {
                bool wasForwarded = _optionForwarded;
                if (!wasForwarded && !_optionShortcutUsed)
                {
                    ReplayOptionPress();
                }

                ReleaseForwardedOption();
                ResetOptionState();
                TryReleaseCopilotRightWindows();
                return true;
            }

            if (isUp)
            {
                // Left Alt-down is always suppressed while this hook owns it,
                // so its physical key-up must never balance a synthetic down.
                ReleaseForwardedOption();
                return true;
            }
        }

        if (isUp && _suppressedActionKeys.Remove(key))
        {
            return true;
        }

        if (_copilotKey is not null && key == VirtualKeys.LeftShift)
        {
            if (isDown && (_pendingCopilotShift || _copilotKeyDown))
            {
                // The Zephyrus repeats the full LWin+LShift+F23 down sequence
                // while Copilot is held. Keep every repeated Shift-down owned.
                return true;
            }

            if (isDown && !_leftShiftDown && (_commandDown || _optionDown))
            {
                _leftShiftDown = true;
                _pendingCopilotShift = true;
                return true;
            }

            if (isUp && _pendingCopilotShift)
            {
                _leftShiftDown = false;
                _pendingCopilotShift = false;
                TryReleaseCopilotRightWindows();
                return true;
            }
        }

        if (_copilotKey is ushort copilotKey && key == copilotKey)
        {
            return HandleCopilotKey(isDown, isUp);
        }

        if (key == VirtualKeys.CzechCaronC && isDown)
        {
            if (_suppressedActionKeys.Contains(key)) return true;
            if (TryScreenshot())
            {
                _suppressedActionKeys.Add(key);
                return true;
            }
        }

        if (isDown && _pendingCopilotShift && !_copilotKeyDown)
        {
            if (!Send([KeyboardStroke.Down(VirtualKeys.LeftShift)]))
            {
                return false;
            }
            _pendingCopilotShift = false;
            _forwardedShift = true;
        }

        if (_copilotKeyDown)
        {
            // The macro's leading LWin is still tracked as Command/Option until
            // its physical key-up arrives. Real keys pressed while Copilot is
            // held must bypass those layers and travel under synthetic RWin.
            return false;
        }

        UpdatePhysicalModifierState(key, isDown);
        if (isDown && TryTranslateAction(key))
        {
            _suppressedActionKeys.Add(key);
            return true;
        }

        if (_optionDown && isDown && !_optionForwarded && !IsShiftKey(key))
        {
            if (_leftAltTextShortcuts.TryGetValue(key, out string? text) && SendText(text))
            {
                _optionShortcutUsed = true;
                _suppressedActionKeys.Add(key);
                return true;
            }

            // Only explicitly owned symbol chords bypass Alt. Every other
            // chord must remain a normal Windows Left Alt shortcut, including
            // printable combinations such as Alt+X and Alt+Z. Never forward
            // Right Alt here: Windows models AltGr as a coupled Ctrl+Alt state.
            _optionForwarded = Send([KeyboardStroke.Down(VirtualKeys.LeftAlt)]);
        }

        ushort remappedKey = RemapOwnedKey(key);
        if (remappedKey != key)
        {
            return Send([isDown ? KeyboardStroke.Down(remappedKey) : KeyboardStroke.Up(remappedKey)]);
        }

        return false;
    }

    private bool TryScreenshot()
    {
        bool winIsCommand = _commandKey == VirtualKeys.LeftWindows && _commandDown && !_optionDown;
        bool winIsOption = _optionKey == VirtualKeys.LeftWindows && _optionDown && !_commandDown;
        if ((!winIsCommand && !winIsOption) || !_leftShiftDown || _rightShiftDown ||
            _leftControlDown || _rightControlDown || _rightAltDown || _rightWindowsDown ||
            _copilotKeyDown || _copilotRightWindowsDown || _optionForwarded)
            return false;

        // Leave an already visible Shift held. If still waiting for a possible
        // Copilot macro, balance Shift inside the batch and swallow its real up.
        var chord = new List<KeyboardStroke>(8);
        if (_mappedControlDown) chord.Add(KeyboardStroke.Up(VirtualKeys.LeftControl));
        chord.Add(KeyboardStroke.Down(VirtualKeys.RightWindows));
        if (_pendingCopilotShift) chord.Add(KeyboardStroke.Down(VirtualKeys.LeftShift));
        chord.Add(KeyboardStroke.Down(VirtualKeys.S));
        chord.Add(KeyboardStroke.Up(VirtualKeys.S));
        if (_pendingCopilotShift) chord.Add(KeyboardStroke.Up(VirtualKeys.LeftShift));
        chord.Add(KeyboardStroke.Up(VirtualKeys.RightWindows));
        if (_mappedControlDown) chord.Add(KeyboardStroke.Down(VirtualKeys.LeftControl));

        if (!Send(chord, HookThread.ScreenshotMarker)) return false;
        if (winIsOption) _optionShortcutUsed = true;
        return true;
    }

    private bool TryTranslateAction(ushort key)
    {
        if (!VirtualKeys.IsEditingAction(key))
        {
            return false;
        }

        bool conflictingControl = _leftControlDown || _rightControlDown;
        if (_commandDown && _mappedControlDown && !_optionDown && !_rightAltDown && !_rightWindowsDown && !conflictingControl)
        {
            if (Send(KeyboardSequence.ForCommand(key, HeldShiftKey())))
            {
                Interlocked.Increment(ref _translatedActionCount);
                return true;
            }

            return false;
        }

        if (_optionDown && !_optionForwarded && !_commandDown && !_rightAltDown && !_rightWindowsDown && !conflictingControl)
        {
            if (Send(KeyboardSequence.ForOption(key, HeldShiftKey())))
            {
                _optionShortcutUsed = true;
                Interlocked.Increment(ref _translatedActionCount);
                return true;
            }

            return false;
        }

        return false;
    }

    private ushort? HeldShiftKey()
    {
        if (_leftShiftDown)
        {
            return VirtualKeys.LeftShift;
        }

        return _rightShiftDown ? VirtualKeys.RightShift : null;
    }

    private bool HandleCopilotKey(bool isDown, bool isUp)
    {
        if (isDown && !_copilotKeyDown)
        {
            _copilotKeyDown = true;

            // This Zephyrus emits LWin + LShift + F23 and repeats all three
            // key-down events while the physical Copilot key is held. Replace
            // that entire macro with a held Right Win so Copilot can be used as
            // a real modifier, including with App Expose's punctuation key.
            if (_commandDown)
            {
                ReleaseMappedControl();
            }
            if (_optionDown)
            {
                _optionShortcutUsed = true;
            }

            _copilotRightWindowsDown = Send([KeyboardStroke.Down(VirtualKeys.RightWindows)]);
            return true;
        }

        if (isUp)
        {
            _copilotKeyDown = false;
            TryReleaseCopilotRightWindows();
            return true;
        }

        return true;
    }

    private void UpdatePhysicalModifierState(ushort key, bool isDown)
    {
        // A physical press takes ownership from any delayed synthetic up.
        if (key is VirtualKeys.LeftControl or VirtualKeys.RightControl or VirtualKeys.RightWindows
            or VirtualKeys.LeftShift or VirtualKeys.RightShift)
            _pendingReleases.Remove(key);
        switch (key)
        {
            case VirtualKeys.RightAlt:
                _rightAltDown = isDown;
                break;
            case VirtualKeys.LeftControl:
                _leftControlDown = isDown;
                break;
            case VirtualKeys.RightControl:
                _rightControlDown = isDown;
                break;
            case VirtualKeys.RightWindows:
                _rightWindowsDown = isDown;
                break;
            case VirtualKeys.LeftShift:
                if (!isDown) _forwardedShift = false;
                _leftShiftDown = isDown;
                break;
            case VirtualKeys.RightShift:
                _rightShiftDown = isDown;
                break;
        }
    }

    private void PressMappedControl()
    {
        if (!_mappedControlDown)
        {
            _mappedControlDown = Send([KeyboardStroke.Down(VirtualKeys.LeftControl)]);
        }
    }

    private void ReleaseMappedControl()
    {
        if (_mappedControlDown)
        {
            if (_leftControlDown)
            {
                // The physical Ctrl key now owns the shared Windows modifier
                // state and its eventual physical key-up will release it.
                _mappedControlDown = false;
                return;
            }

            SendRelease(VirtualKeys.LeftControl);
            _mappedControlDown = false;
        }
    }

    private void ReleaseForwardedOption()
    {
        if (_optionForwarded)
        {
            SendRelease(VirtualKeys.LeftAlt);
            _optionForwarded = false;
        }
    }

    private void ReleaseCopilotRightWindows()
    {
        if (_copilotRightWindowsDown)
        {
            if (!_rightWindowsDown) SendRelease(VirtualKeys.RightWindows);
            _copilotRightWindowsDown = false;
        }
    }

    private void TryReleaseCopilotRightWindows()
    {
        if (_copilotKeyDown || _commandDown || _optionDown || _pendingCopilotShift)
        {
            return;
        }

        ReleaseCopilotRightWindows();
    }

    private void SendRelease(ushort key)
    {
        if (WriteInputs([KeyboardStroke.Up(key)], ReplayMarker) == 1)
        {
            _pendingReleases.Remove(key);
            return;
        }

        // SendInput can be rejected while crossing desktops. The physical
        // layer must end immediately even if Windows still owes us a key-up.
        _pendingReleases.Add(key);
        if (_hook != 0) _retry.Start();
    }

    internal void RetryReleases()
    {
        foreach (ushort key in _pendingReleases.ToArray())
            SendRelease(key);
        if (_pendingReleases.Count == 0) _retry.Stop();
    }

    private void RefreshPhysicalModifierState()
    {
        _leftControlDown = IsPhysicalKeyDown(VirtualKeys.LeftControl);
        _rightControlDown = IsPhysicalKeyDown(VirtualKeys.RightControl);
        _rightAltDown = IsPhysicalKeyDown(VirtualKeys.RightAlt);
        _rightWindowsDown = IsPhysicalKeyDown(VirtualKeys.RightWindows);
        _leftShiftDown = IsPhysicalKeyDown(VirtualKeys.LeftShift);
        _rightShiftDown = IsPhysicalKeyDown(VirtualKeys.RightShift);
    }

    private static bool IsPhysicalKeyDown(ushort key) =>
        (NativeMethods.GetAsyncKeyState(key) & 0x8000) != 0;

    private void ReplayOptionPress() =>
        Send([KeyboardStroke.Down(VirtualKeys.LeftAlt), KeyboardStroke.Up(VirtualKeys.LeftAlt)]);

    private void ResetOptionState()
    {
        _optionDown = false;
        _optionForwarded = false;
        _optionShortcutUsed = false;
    }

    private bool Send(IReadOnlyList<KeyboardStroke> strokes, nuint? marker = null)
    {
        int sent = WriteInputs(strokes, marker ?? ReplayMarker);
        for (int i = 0; i < sent; i++)
            _pendingReleases.Remove(strokes[i].VirtualKey);
        if (sent == strokes.Count) return true;

        // A short write can strand the temporary Ctrl or Shift in an edit.
        // Balance the accepted prefix without replaying the editing action.
        for (int i = sent - 1; i >= 0; i--)
        {
            ushort key = strokes[i].VirtualKey;
            if (strokes[i].IsKeyUp || (key == HeldShiftKey() && !_pendingCopilotShift)) continue;
            if (!strokes.Take(sent).Skip(i + 1).Any(k => k.VirtualKey == key && k.IsKeyUp))
                SendRelease(key);
        }
        return sent > 0;
    }

    private int WriteInputs(IReadOnlyList<KeyboardStroke> strokes, nuint marker)
    {
        if (_write is not null) return _write(strokes);
        if (strokes.Count == 0)
        {
            return 0;
        }

        var inputs = new NativeMethods.INPUT[strokes.Count];
        for (int index = 0; index < strokes.Count; index++)
        {
            KeyboardStroke stroke = strokes[index];
            uint flags = stroke.IsKeyUp ? KeyUpFlag : 0;
            if (IsExtendedKey(stroke.VirtualKey))
            {
                flags |= ExtendedKey;
            }

            inputs[index] = KeyInput(stroke.VirtualKey, scanCode: 0, flags);
            inputs[index].Data.Keyboard.ExtraInfo = marker;
        }

        uint sent = NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<NativeMethods.INPUT>());
        return (int)sent;
    }

    private static bool SendText(string text)
    {
        var inputs = new NativeMethods.INPUT[text.Length * 2];
        for (int index = 0; index < text.Length; index++)
        {
            inputs[index * 2] = KeyInput(virtualKey: 0, scanCode: text[index], flags: UnicodeKey);
            inputs[(index * 2) + 1] = KeyInput(
                virtualKey: 0,
                scanCode: text[index],
                flags: UnicodeKey | KeyUpFlag);
        }

        uint sent = NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<NativeMethods.INPUT>());
        return sent == inputs.Length;
    }

    private static NativeMethods.INPUT KeyInput(ushort virtualKey, ushort scanCode, uint flags) => new()
    {
        Type = KeyboardInput,
        Data = new NativeMethods.INPUTUNION
        {
            Keyboard = new NativeMethods.KEYBDINPUT
            {
                VirtualKey = virtualKey,
                ScanCode = scanCode,
                Flags = flags,
                ExtraInfo = ReplayMarker,
            },
        },
    };

    private static bool IsExtendedKey(ushort key) => key is
        VirtualKeys.Home or VirtualKeys.End or VirtualKeys.Left or VirtualKeys.Right or
        VirtualKeys.Up or VirtualKeys.Down or VirtualKeys.RightControl or VirtualKeys.RightAlt or
        VirtualKeys.LeftWindows or VirtualKeys.RightWindows;

    private static bool IsShiftKey(ushort key) => key is
        VirtualKeys.Shift or VirtualKeys.LeftShift or VirtualKeys.RightShift;

    private void ResetState()
    {
        _commandDown = false;
        _passthroughCommandUntilReleased = false;
        _mappedControlDown = false;
        _optionDown = false;
        _passthroughOptionUntilReleased = false;
        _optionForwarded = false;
        _optionShortcutUsed = false;
        _rightAltDown = false;
        _leftControlDown = false;
        _rightControlDown = false;
        _rightWindowsDown = false;
        _copilotKeyDown = false;
        _copilotRightWindowsDown = false;
        _pendingCopilotShift = false;
        _leftShiftDown = false;
        _rightShiftDown = false;
        _suppressedActionKeys.Clear();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Stop();
        _retry.Dispose();
    }
}
