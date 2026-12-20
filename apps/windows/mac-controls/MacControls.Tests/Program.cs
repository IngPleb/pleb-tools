using System.Text.Json;
using PlebTools.MacControls;

if (args.Contains("--installed", StringComparer.OrdinalIgnoreCase))
{
    bool swappedModifierLayout = args.Contains("--swapped-layout", StringComparer.OrdinalIgnoreCase);
    HookIntegrationChecks.RunInstalled(swappedModifierLayout);
    Console.WriteLine("PASS installed Mac Controls edits a real Windows text control");
    return 0;
}

if (args.Contains("--installed-copilot", StringComparer.OrdinalIgnoreCase))
{
    HookIntegrationChecks.RunInstalledCopilot();
    Console.WriteLine("PASS installed Mac Controls maps the Copilot macro to held Right Win");
    return 0;
}

if (args.Contains("--installed-app-expose", StringComparer.OrdinalIgnoreCase))
{
    HookIntegrationChecks.RunInstalledAppExpose();
    Console.WriteLine("PASS Copilot tap acts as Right Win and its measured chord activates installed App Expose");
    return 0;
}

if (args.Contains("--copilot-integration", StringComparer.OrdinalIgnoreCase))
{
    HookIntegrationChecks.RunCopilot();
    Console.WriteLine("PASS repeating Copilot macro maps to a balanced held Right Win");
    return 0;
}

if (args.Contains("--installed-symbols", StringComparer.OrdinalIgnoreCase))
{
    bool swappedModifierLayout = args.Contains("--swapped-layout", StringComparer.OrdinalIgnoreCase);
    HookIntegrationChecks.RunInstalledSymbols(swappedModifierLayout);
    Console.WriteLine("PASS installed Mac Controls owns personal mappings and the Unicode symbol layer");
    return 0;
}

if (args.Contains("--integration", StringComparer.OrdinalIgnoreCase))
{
    HookIntegrationChecks.Run();
    Console.WriteLine("PASS low-level hook edits a real Windows text control");
    return 0;
}

var tests = new (string Name, Action Run)[]
{
    ("Screenshot uses physical Left Win in either layout and press order", Screenshot),
    ("Screenshot ignores Right Shift and balances short writes", ScreenshotEdges),
    ("Rejected key-ups retry without keeping a layer active", RetryFailedReleases),
    ("Recovery clears missing key-ups in either layout", RecoverMissingUps),
    ("Reset releases forwarded Shift and respects physical Ctrl", ResetOwnership),
    ("Short input writes release temporary Ctrl", ShortInputWrite),
    ("Hook thread starts, dispatches and stops on one thread", HookThreadLifecycle),
    ("Command Left maps to line start", CommandLeftMapsToLineStart),
    ("Command Right maps to line end", CommandRightMapsToLineEnd),
    ("Command Up maps to document start", CommandUpMapsToDocumentStart),
    ("Command Down maps to document end", CommandDownMapsToDocumentEnd),
    ("Command Backspace deletes to line start", CommandBackspaceDeletesToLineStart),
    ("Command Shift Backspace preserves held Shift", CommandShiftBackspacePreservesShift),
    ("Command Right Shift preserves the correct Shift side", CommandRightShiftPreservesSide),
    ("Option Left maps to previous word", OptionLeftMapsToPreviousWord),
    ("Option Right maps to next word", OptionRightMapsToNextWord),
    ("Option Up maps to previous paragraph", OptionUpMapsToPreviousParagraph),
    ("Option Down maps to next paragraph", OptionDownMapsToNextParagraph),
    ("Option Backspace maps to previous-word deletion", OptionBackspaceMapsToWordDeletion),
    ("Unrelated keys have no translation", UnrelatedKeysHaveNoTranslation),
    ("PowerToys overlap is detected", PowerToysOverlapIsDetected),
    ("PowerToys app-specific overlap is detected", PowerToysAppSpecificOverlapIsDetected),
    ("Malformed PowerToys settings fail closed", MalformedPowerToysSettingsFailClosed),
    ("Unrelated PowerToys mappings are accepted", UnrelatedPowerToysMappingsAreAccepted),
    ("Owned personal key mappings are deterministic", OwnedPersonalKeyMappingsAreDeterministic),
    ("Printable Option chords use the owned Unicode symbol map", PrintableOptionChordsUseSymbolMap),
    ("Unmapped printable Option chords remain ordinary shortcuts", UnmappedOptionChordsRemainOrdinaryShortcuts),
};

int failures = 0;
foreach ((string name, Action run) in tests)
{
    try
    {
        run();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {name}: {exception.Message}");
    }
}

return failures == 0 ? 0 : 1;

static void CommandLeftMapsToLineStart()
{
    AssertSequence(
        KeyboardSequence.ForCommand(VirtualKeys.Left, heldShiftKey: null),
        KeyboardStroke.Up(VirtualKeys.LeftControl),
        KeyboardStroke.Down(VirtualKeys.Home),
        KeyboardStroke.Up(VirtualKeys.Home),
        KeyboardStroke.Down(VirtualKeys.LeftControl));
}

static void CommandRightMapsToLineEnd()
{
    AssertSequence(
        KeyboardSequence.ForCommand(VirtualKeys.Right, heldShiftKey: null),
        KeyboardStroke.Up(VirtualKeys.LeftControl),
        KeyboardStroke.Down(VirtualKeys.End),
        KeyboardStroke.Up(VirtualKeys.End),
        KeyboardStroke.Down(VirtualKeys.LeftControl));
}

static void CommandUpMapsToDocumentStart()
{
    AssertSequence(
        KeyboardSequence.ForCommand(VirtualKeys.Up, heldShiftKey: null),
        KeyboardStroke.Down(VirtualKeys.Home),
        KeyboardStroke.Up(VirtualKeys.Home));
}

static void CommandDownMapsToDocumentEnd()
{
    AssertSequence(
        KeyboardSequence.ForCommand(VirtualKeys.Down, VirtualKeys.LeftShift),
        KeyboardStroke.Down(VirtualKeys.LeftShift),
        KeyboardStroke.Down(VirtualKeys.End),
        KeyboardStroke.Up(VirtualKeys.End));
}

static void CommandBackspaceDeletesToLineStart()
{
    AssertSequence(
        KeyboardSequence.ForCommand(VirtualKeys.Backspace, heldShiftKey: null),
        KeyboardStroke.Up(VirtualKeys.LeftControl),
        KeyboardStroke.Down(VirtualKeys.LeftShift),
        KeyboardStroke.Down(VirtualKeys.Home),
        KeyboardStroke.Up(VirtualKeys.Home),
        KeyboardStroke.Up(VirtualKeys.LeftShift),
        KeyboardStroke.Down(VirtualKeys.Backspace),
        KeyboardStroke.Up(VirtualKeys.Backspace),
        KeyboardStroke.Down(VirtualKeys.LeftControl));
}

static void CommandShiftBackspacePreservesShift()
{
    IReadOnlyList<KeyboardStroke> sequence =
        KeyboardSequence.ForCommand(VirtualKeys.Backspace, VirtualKeys.LeftShift);
    Assert(sequence.Count(stroke => stroke == KeyboardStroke.Down(VirtualKeys.LeftShift)) == 1,
        "The sequence did not reassert held Shift exactly once.");
    Assert(!sequence.Any(stroke => stroke == KeyboardStroke.Up(VirtualKeys.LeftShift)),
        "The synchronous sequence released physical Shift.");
}

static void CommandRightShiftPreservesSide()
{
    IReadOnlyList<KeyboardStroke> sequence =
        KeyboardSequence.ForCommand(VirtualKeys.Left, VirtualKeys.RightShift);
    Assert(sequence.Any(stroke => stroke == KeyboardStroke.Down(VirtualKeys.RightShift)),
        "The sequence did not reassert Right Shift.");
    Assert(!sequence.Any(stroke => stroke.VirtualKey == VirtualKeys.LeftShift),
        "The sequence introduced Left Shift while only Right Shift was held.");
    Assert(!sequence.Any(stroke => stroke == KeyboardStroke.Up(VirtualKeys.RightShift)),
        "The synchronous sequence released physical Right Shift.");
}

static void OptionLeftMapsToPreviousWord()
{
    AssertSequence(
        KeyboardSequence.ForOption(VirtualKeys.Left),
        KeyboardStroke.Down(VirtualKeys.RightControl),
        KeyboardStroke.Down(VirtualKeys.Left),
        KeyboardStroke.Up(VirtualKeys.Left),
        KeyboardStroke.Up(VirtualKeys.RightControl));
}

static void OptionRightMapsToNextWord()
{
    AssertOptionAction(VirtualKeys.Right);
}

static void OptionUpMapsToPreviousParagraph()
{
    AssertOptionAction(VirtualKeys.Up);
}

static void OptionDownMapsToNextParagraph()
{
    AssertOptionAction(VirtualKeys.Down);
}

static void OptionBackspaceMapsToWordDeletion()
{
    IReadOnlyList<KeyboardStroke> sequence = KeyboardSequence.ForOption(VirtualKeys.Backspace);
    Assert(sequence.Any(stroke => stroke == KeyboardStroke.Down(VirtualKeys.Backspace)),
        "The sequence did not press Backspace.");
    Assert(sequence.First() == KeyboardStroke.Down(VirtualKeys.RightControl),
        "The sequence did not establish the word-navigation modifier.");
}

static void AssertOptionAction(ushort action)
{
    AssertSequence(
        KeyboardSequence.ForOption(action),
        KeyboardStroke.Down(VirtualKeys.RightControl),
        KeyboardStroke.Down(action),
        KeyboardStroke.Up(action),
        KeyboardStroke.Up(VirtualKeys.RightControl));
}

static void UnrelatedKeysHaveNoTranslation()
{
    Assert(KeyboardSequence.ForCommand(0x43, heldShiftKey: null).Count == 0,
        "Command+C was unexpectedly translated instead of using the modifier remap.");
    Assert(KeyboardSequence.ForOption(0x43).Count == 0,
        "Option+C was unexpectedly translated.");
}

static void PowerToysOverlapIsDetected()
{
    WithPowerToysConfiguration(
        """
        {
          "remapKeys": {"inProcess": [
            {"originalKeys": "91", "newRemapKeys": "162"},
            {"originalKeys": "164", "newRemapKeys": "91"}
          ]},
          "remapShortcuts": {"global": [{"originalKeys": "164;37", "newRemapKeys": "163;37"}]}
        }
        """,
        report => Assert(report.Conflicts.Count == 3, $"Expected 3 conflicts, got {report.Conflicts.Count}."));
}

static void UnrelatedPowerToysMappingsAreAccepted()
{
    WithPowerToysConfiguration(
        """
        {
          "remapKeys": {"inProcess": [{"originalKeys": "65", "newRemapKeys": "66"}]},
          "remapShortcuts": {"global": []},
          "remapShortcutsToText": {"global": [{"originalKeys": "18;75", "unicodeText": "x"}]}
        }
        """,
        report =>
        {
            Assert(report.Conflicts.Count == 0, "Unrelated mappings were reported as conflicts.");
            Assert(report.LeftAltTextShortcuts.TryGetValue(75, out string? text) && text == "x",
                "The preserved Left Alt text shortcut was not loaded.");
        });
}

static void OwnedPersonalKeyMappingsAreDeterministic()
{
    Assert(MacKeyboardHook.RemapOwnedKey(VirtualKeys.Y) == VirtualKeys.Z, "Y did not map to Z.");
    Assert(MacKeyboardHook.RemapOwnedKey(VirtualKeys.Z) == VirtualKeys.Y, "Z did not map to Y.");
    Assert(MacKeyboardHook.RemapOwnedKey(VirtualKeys.Oem5) == VirtualKeys.Oem102,
        "OEM 5 did not map to OEM 102.");
    Assert(MacKeyboardHook.RemapOwnedKey(0x41) == 0x41, "An unrelated key was remapped.");
}

static void PrintableOptionChordsUseSymbolMap()
{
    Assert(MacKeyboardHook.TryGetOwnedLeftAltText(0x37, out string ampersand) && ampersand == "&",
        "Option+7 did not map to an ampersand.");
    Assert(MacKeyboardHook.TryGetOwnedLeftAltText(0x32, out string atSign) && atSign == "@",
        "Option+2 did not map to an at sign.");
    Assert(MacKeyboardHook.TryGetOwnedLeftAltText(0x45, out string euro) && euro == "€",
        "Option+E did not map to a euro sign.");
}

static void UnmappedOptionChordsRemainOrdinaryShortcuts()
{
    Assert(!MacKeyboardHook.TryGetOwnedLeftAltText(0x58, out _),
        "Option+X was unexpectedly captured by the Unicode symbol layer.");
    Assert(!MacKeyboardHook.TryGetOwnedLeftAltText(VirtualKeys.Z, out _),
        "Option+Z was unexpectedly captured by the Unicode symbol layer.");
}

static void PowerToysAppSpecificOverlapIsDetected()
{
    WithPowerToysConfiguration(
        """
        {
          "remapKeys": {"inProcess": []},
          "remapShortcuts": {
            "global": [],
            "appSpecific": [{"originalKeys": "164;39", "newRemapKeys": "163;39", "targetApp": "notepad"}]
          }
        }
        """,
        report => Assert(report.Conflicts.Count == 1,
            $"Expected 1 app-specific conflict, got {report.Conflicts.Count}."));
}

static void MalformedPowerToysSettingsFailClosed()
{
    string directory = Path.Combine(Path.GetTempPath(), $"mac-controls-tests-{Guid.NewGuid():N}");
    Directory.CreateDirectory(directory);
    try
    {
        File.WriteAllText(Path.Combine(directory, "settings.json"), "not json");
        PowerToysConflictReport report = PowerToysConflictDetector.Detect(directory);
        Assert(report.Conflicts.Count == 1, "Malformed settings did not produce a blocking conflict.");
    }
    finally
    {
        Directory.Delete(directory, recursive: true);
    }
}

static void WithPowerToysConfiguration(string configuration, Action<PowerToysConflictReport> assertion)
{
    string directory = Path.Combine(Path.GetTempPath(), $"mac-controls-tests-{Guid.NewGuid():N}");
    Directory.CreateDirectory(directory);
    try
    {
        File.WriteAllText(
            Path.Combine(directory, "settings.json"),
            JsonSerializer.Serialize(new
            {
                properties = new
                {
                    activeConfiguration = new { value = "default" },
                },
            }));
        File.WriteAllText(Path.Combine(directory, "default.json"), configuration);
        assertion(PowerToysConflictDetector.Detect(directory));
    }
    finally
    {
        Directory.Delete(directory, recursive: true);
    }
}

static void AssertSequence(IReadOnlyList<KeyboardStroke> actual, params KeyboardStroke[] expected)
{
    Assert(actual.SequenceEqual(expected),
        $"Expected [{string.Join(", ", expected)}], got [{string.Join(", ", actual)}].");
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void RetryFailedReleases()
{
    var output = new List<KeyboardStroke>();
    bool blocked = false;
    using var hook = new MacKeyboardHook(write: keys =>
    {
        if (blocked) return 0;
        output.AddRange(keys);
        return keys.Count;
    });
    hook.ProcessKey(VirtualKeys.LeftWindows, true);
    hook.ProcessKey(VirtualKeys.LeftAlt, true);
    hook.ProcessKey(0x58, true);
    blocked = true;
    hook.ProcessKey(VirtualKeys.LeftAlt, false);
    hook.ProcessKey(VirtualKeys.LeftWindows, false);
    blocked = false;
    Assert(!hook.ProcessKey(VirtualKeys.Left, true), "Editing layer stayed active");
    hook.RetryReleases();
    hook.RetryReleases();
    AssertSequence(output, KeyboardStroke.Down(VirtualKeys.LeftControl),
        KeyboardStroke.Down(VirtualKeys.LeftAlt), KeyboardStroke.Up(VirtualKeys.LeftAlt),
        KeyboardStroke.Up(VirtualKeys.LeftControl));
}

static void RecoverMissingUps()
{
    foreach (bool swapped in new[] { false, true })
    {
        ushort command = swapped ? VirtualKeys.LeftAlt : VirtualKeys.LeftWindows;
        ushort option = swapped ? VirtualKeys.LeftWindows : VirtualKeys.LeftAlt;
        var output = new List<KeyboardStroke>();
        using var hook = new MacKeyboardHook(command, option, write: keys =>
        {
            output.AddRange(keys);
            return keys.Count;
        });
        hook.ProcessKey(command, true);
        hook.ProcessKey(0x1B, true);
        hook.ProcessKey(0x1B, false);
        hook.ProcessKey(0x1B, true);
        Assert(!hook.ProcessKey(VirtualKeys.Left, true), "Command remained active");
        hook.ProcessKey(option, true);
        hook.ProcessKey(0x58, true);
        hook.ResetModifiers();
        Assert(!hook.ProcessKey(VirtualKeys.Right, true), "Option remained active");
        AssertSequence(output, KeyboardStroke.Down(VirtualKeys.LeftControl),
            KeyboardStroke.Up(VirtualKeys.LeftControl), KeyboardStroke.Down(VirtualKeys.LeftAlt),
            KeyboardStroke.Up(VirtualKeys.LeftAlt));
    }
}

static void ShortInputWrite()
{
    var output = new List<KeyboardStroke>();
    using var hook = new MacKeyboardHook(write: keys => { output.Add(keys[0]); return 1; });
    hook.ProcessKey(VirtualKeys.LeftAlt, true);
    hook.ProcessKey(VirtualKeys.Left, true);
    hook.ProcessKey(VirtualKeys.LeftAlt, false);
    AssertSequence(output, KeyboardStroke.Down(VirtualKeys.RightControl), KeyboardStroke.Up(VirtualKeys.RightControl));
}

static void HookThreadLifecycle()
{
    int started = 0, invoked = 0, stopped = 0;
    using (var worker = new PlebTools.HookThread(
        () => { started = Environment.CurrentManagedThreadId; return true; },
        () => stopped = Environment.CurrentManagedThreadId))
        worker.Invoke(() => invoked = Environment.CurrentManagedThreadId);
    Assert(started != Environment.CurrentManagedThreadId && started == invoked && invoked == stopped,
        "Hook lifecycle crossed threads");
}

static void ResetOwnership()
{
    var output = new List<KeyboardStroke>();
    using var hook = new MacKeyboardHook(write: keys => { output.AddRange(keys); return keys.Count; });
    hook.ProcessKey(VirtualKeys.LeftWindows, true);
    hook.ProcessKey(VirtualKeys.LeftShift, true);
    hook.ProcessKey(0x43, true);
    hook.ProcessKey(VirtualKeys.LeftControl, true);
    hook.ResetModifiers();
    AssertSequence(output, KeyboardStroke.Down(VirtualKeys.LeftControl),
        KeyboardStroke.Down(VirtualKeys.LeftShift), KeyboardStroke.Up(VirtualKeys.LeftShift));
}

static void Screenshot()
{
    foreach (bool swapped in new[] { false, true })
    foreach (bool shiftFirst in new[] { false, true })
    {
        var output = new List<KeyboardStroke>();
        using var hook = new MacKeyboardHook(
            swapped ? VirtualKeys.LeftAlt : VirtualKeys.LeftWindows,
            swapped ? VirtualKeys.LeftWindows : VirtualKeys.LeftAlt,
            write: keys => { output.AddRange(keys); return keys.Count; });
        if (shiftFirst) hook.ProcessKey(VirtualKeys.LeftShift, true);
        hook.ProcessKey(VirtualKeys.LeftWindows, true);
        if (!shiftFirst) hook.ProcessKey(VirtualKeys.LeftShift, true);
        Assert(hook.ProcessKey(0x34, true), "4 leaked");
        Assert(hook.ProcessKey(0x34, true), "Repeat leaked");
        hook.ProcessKey(VirtualKeys.LeftWindows, false);
        hook.ProcessKey(VirtualKeys.LeftShift, false);
        Assert(hook.ProcessKey(0x34, false), "4 release leaked");
        var expected = new List<KeyboardStroke>();
        if (!swapped) expected.AddRange([KeyboardStroke.Down(VirtualKeys.LeftControl), KeyboardStroke.Up(VirtualKeys.LeftControl)]);
        expected.Add(KeyboardStroke.Down(VirtualKeys.RightWindows));
        if (!shiftFirst) expected.Add(KeyboardStroke.Down(VirtualKeys.LeftShift));
        expected.AddRange([KeyboardStroke.Down(0x53), KeyboardStroke.Up(0x53)]);
        if (!shiftFirst) expected.Add(KeyboardStroke.Up(VirtualKeys.LeftShift));
        expected.Add(KeyboardStroke.Up(VirtualKeys.RightWindows));
        if (!swapped) expected.AddRange([KeyboardStroke.Down(VirtualKeys.LeftControl), KeyboardStroke.Up(VirtualKeys.LeftControl)]);
        AssertSequence(output, expected.ToArray());
    }
}

static void ScreenshotEdges()
{
    var output = new List<KeyboardStroke>();
    using var hook = new MacKeyboardHook(write: keys =>
    {
        int sent = Math.Min(3, keys.Count);
        output.AddRange(keys.Take(sent));
        return sent;
    });
    hook.ProcessKey(VirtualKeys.LeftWindows, true);
    hook.ProcessKey(VirtualKeys.RightShift, true);
    Assert(!hook.ProcessKey(0x34, true), "Right Shift triggered a screenshot");
    hook.ProcessKey(0x34, false);
    hook.ProcessKey(VirtualKeys.RightShift, false);
    hook.ProcessKey(VirtualKeys.LeftShift, true);
    hook.ProcessKey(0x34, true);
    AssertSequence(output, KeyboardStroke.Down(VirtualKeys.LeftControl), KeyboardStroke.Up(VirtualKeys.LeftControl),
        KeyboardStroke.Down(VirtualKeys.RightWindows), KeyboardStroke.Down(VirtualKeys.LeftShift),
        KeyboardStroke.Up(VirtualKeys.LeftShift), KeyboardStroke.Up(VirtualKeys.RightWindows));
}
