using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

// The RS50: a live picture above its settings, which the wheel keeps and gives back, its buttons' bindings, and its axes. Its motor can
// hurt a hand, so nothing is sent unless the user changes something, once a slider is let go, and it's read back
// (docs/research/rs50.md, section 5).
class DirectDrivePage : DevicePage
{
    const int SettingsView = 0, BindingsView = 1, CalibrationView = 2, PictureHeight = 168;
    // How far from straight ahead the wheel may be, in degrees to a side, when its range gets smaller.
    const int StraightDegrees = 15;
    const string Warning = "The motor is strong, and the wheel can turn by itself when a setting changes. Let go of it, and keep hands, hair "
        + "and loose things away from it until it's still. Begin with a low strength: this screen hasn't been tried on a real RS50 yet.";

    // As last read, null before.
    DirectDriveState state;
    // What the user changed that isn't written yet, Unknown for the rest.
    readonly int[] wanted = Nothing();
    // The profiles saved to a backup since the wheel was last read for the screen, on the queue: it may be changed on its own meanwhile.
    readonly HashSet<int> backedUp = new HashSet<int>();
    int openView;
    // unheard: the listener ended; unread: the settings couldn't be read. The next scan that finds the wheel tries again.
    bool loading, shown, unheard, unread, everRead, centering, busy;
    // Changes on their way to the wheel: until they're done, state isn't what it will have.
    int sending;
    // Current's last answer, while the wheel's settings aren't known.
    string currentText = "";
    // The window while this page shows in it, null otherwise.
    Form window;

    readonly WheelPicture picture;
    readonly SegmentedPicker viewPick;
    readonly List<Control>[] viewParts = { new List<Control>(), new List<Control>(), new List<Control>() };
    readonly int[] viewHeights = new int[3];
    readonly Dropdown profilePick, effectPick;
    readonly Slider[] sliders = new Slider[DirectDriveSetting.Count];
    readonly Label[] sliderValues = new Label[DirectDriveSetting.Count];
    readonly Toggle[] toggles = new Toggle[DirectDriveSetting.Count];
    readonly RowText[] texts = new RowText[DirectDriveSetting.Count];
    readonly RowText profileText, lightsText, centerText;
    readonly FlatButton lightsButton, resetButton, centerButton, cancelButton, backupsButton;
    readonly ButtonRows buttonRows;
    readonly WheelButtons buttons;
    // From the keyboard or the mouse's wheel, sent once the steps stop.
    readonly Timer sendWait = new Timer { Interval = 400 };
    readonly Timer liveTimer = new Timer { Interval = 33 };

    // The last state, from the listener's thread; displayed is the one the screen shows.
    volatile WheelState latest = DirectDriveInput.AtRest();
    WheelState displayed;
    readonly ShownButtons shownButtons = new ShownButtons(DirectDriveInput.Names.Length);
    long displayedDown;
    readonly Stopwatch clock = Stopwatch.StartNew();
    volatile bool heard;
    WheelListener listener;
    readonly WheelSeen seen = new WheelSeen(DirectDriveInput.Layout);

    static readonly string[] Effects =
        { "Inside out", "Outside in", "Right to left", "Left to right", "Custom 1", "Custom 2", "Custom 3", "Custom 4", "Custom 5" };

    internal override bool Busy { get { return sendWait.Enabled || base.Busy; } }

    string ButtonsName { get { return "wheelbuttons." + found.SettingsKey; } }

    static int[] Nothing() { return Enumerable.Repeat(DirectDriveState.Unknown, DirectDriveSetting.Count).ToArray(); }

    public DirectDrivePage(FoundDevice found, Hidpp fake) : base(found, fake, found.ShortName, "wheel", "profile." + found.SettingsKey + ".")
    {
        buttons = new WheelButtons(DirectDriveInput.Names.Length, Settings.Get(ButtonsName),
            (binding, down) => { if (down) BindingInput.Press(binding); else BindingInput.Release(binding); });
        sendWait.Tick += (s, e) => { if (!sliders.Any(slider => slider != null && slider.Dragging)) SendWanted(); };
        liveTimer.Tick += (s, e) => ShowLive();
        backupsButton = BackupsButton("wheel");
        backupsButton.Click += (s, e) => ShowBackups();

        picture = Ui.Add(this, new WheelPicture(DirectDriveInput.Layout), 20, BodyTop, Rows.Width, PictureHeight);
        var sheet = UseBody(BodyTop + PictureHeight + PictureGap).Sheet;
        viewPick = Ui.Add(this, new SegmentedPicker { Items = new[] { "Settings", "Bindings", "Calibration" }, AccessibleName = "View" },
            636 - 228, 72, 228, 32);
        viewPick.Picked += ShowView;

        const int rowHeight = Ui.RowHeight;
        int top = 0;
        Label heading;
        var clear = Rows.Section(sheet, "Keep clear of the wheel", ref top, new RoundedBox(), Rows.NoteHeight(Warning) + 8, out heading);
        Rows.Note(clear, 8, Warning);
        viewParts[SettingsView].AddRange(new Control[] { heading, clear });

        var wheel = Rows.Section(sheet, "Wheel", ref top, new RoundedBox(), 7 * rowHeight, out heading);
        viewParts[SettingsView].AddRange(new Control[] { heading, wheel });
        profileText = Rows.Row(wheel, 0, "Wheel's profile", "");
        profilePick = Rows.Dropdown(wheel, 0, "Wheel's profile");
        profilePick.Picked += PickProfile;
        AddSlider(wheel, 1, DirectDriveSetting.Range, DirectDriveSetting.MostRange, 10);
        AddSlider(wheel, 2, DirectDriveSetting.Strength, DirectDriveSetting.MostStrength, 1);
        AddSlider(wheel, 3, DirectDriveSetting.Damping, 100, 5);
        AddToggle(wheel, 4, DirectDriveSetting.AutomaticFilter);
        AddSlider(wheel, 5, DirectDriveSetting.Filter, DirectDriveSetting.MostFilter, 1);
        AddSlider(wheel, 6, DirectDriveSetting.TrueForce, 100, 5);

        var pedals = Rows.Section(sheet, "Pedals", ref top, new RoundedBox(), 2 * rowHeight, out heading);
        viewParts[SettingsView].AddRange(new Control[] { heading, pedals });
        AddSlider(pedals, 0, DirectDriveSetting.BrakeForce, 100, 5);
        AddToggle(pedals, 1, DirectDriveSetting.CombinedPedals);

        var lights = Rows.Section(sheet, "Rev lights", ref top, new RoundedBox(), 3 * rowHeight, out heading);
        viewParts[SettingsView].AddRange(new Control[] { heading, lights });
        texts[DirectDriveSetting.LightEffect] = Rows.Row(lights, 0, "Effect", "");
        effectPick = Rows.Dropdown(lights, 0, "Effect");
        effectPick.Items.AddRange(Effects);
        effectPick.Picked += place => Change(DirectDriveSetting.LightEffect, place + 1);
        AddSlider(lights, 1, DirectDriveSetting.Brightness, 100, 5);
        lightsText = Rows.Row(lights, 2 * rowHeight, "All ten lights", "");
        lightsButton = Rows.Button(lights, 2 * rowHeight, "Test", "Test the rev lights");
        lightsButton.Click += (s, e) => TestLights();
        viewHeights[SettingsView] = top;

        top = 0;
        int count = DirectDriveInput.Names.Length;
        var buttonsBox = Rows.Section(sheet, "Buttons", ref top, new RoundedBox(), (count + 1) * rowHeight, out heading);
        // The hint on the title's line, at its right.
        buttonRows = new ButtonRows(buttonsBox, WheelButtons.Actions, Value(sheet, 120, 0, Rows.Width - 100), false, count);
        buttonRows.Assigned += (button, binding) =>
        {
            buttons.Bound[button] = binding;
            KeepButtons();
            LogUserAction(DirectDriveInput.Names[button] + ": "
                + (binding.SequenceEqual(G510Keys.Unbound) ? "Default" : Bindings.Describe(binding)));
        };
        resetButton = Rows.Button(buttonsBox, count * rowHeight, "Reset", "Reset the buttons");
        resetButton.Click += (s, e) =>
        {
            buttonRows.Recording = -1;
            for (int button = 0; button < count; button++) buttons.Bound[button] = (byte[])G510Keys.Unbound.Clone();
            KeepButtons();
            LogUserAction("Buttons reset");
        };
        viewParts[BindingsView].AddRange(new Control[] { heading, buttonsBox, buttonRows.Hint });
        viewHeights[BindingsView] = top;

        top = 0;
        var axes = Rows.Section(sheet, "Sensitivity", ref top, new RoundedBox(), DirectDriveSetting.SensitivityAxes * rowHeight, out heading);
        viewParts[CalibrationView].AddRange(new Control[] { heading, axes });
        var axisOrder = new[] { WheelState.Steering, WheelState.Clutch, WheelState.Brake, WheelState.Accelerator };
        for (int place = 0; place < axisOrder.Length; place++)
            AddSlider(axes, place, DirectDriveSetting.Sensitivity + axisOrder[place], 100, AxisRange.SensitivityStep);
        var center = Rows.Section(sheet, "Center", ref top, new RoundedBox(), rowHeight, out heading);
        viewParts[CalibrationView].AddRange(new Control[] { heading, center });
        centerText = Rows.Row(center, 0, "Straight ahead", "");
        centerButton = Rows.Button(center, 0, "Set center", "Set the center");
        centerButton.Click += (s, e) => { if (centering) SetCenter(); else StartCentering(); };
        cancelButton = Rows.Button(center, 0, "Cancel", "Keep the center");
        cancelButton.Left -= Rows.ButtonWidth + 8;
        cancelButton.Click += (s, e) => { StopCentering(); ClearStatus(); };
        viewHeights[CalibrationView] = top;
        RefreshControls();
    }

    void AddSlider(Control box, int row, int setting, int most, int step)
    {
        string name = DirectDriveSetting.All[setting].Name;
        texts[setting] = Rows.Row(box, row * Ui.RowHeight, name.Replace(" sensitivity", ""), "");
        var slider = sliders[setting] = Rows.Slider(box, row * Ui.RowHeight, name, out sliderValues[setting]);
        slider.Max = most;
        slider.Stops = Stops(setting == DirectDriveSetting.Range ? DirectDriveSetting.LeastRange
            : setting == DirectDriveSetting.Strength ? DirectDriveSetting.LeastStrength : setting == DirectDriveSetting.Filter ? 1 : 0, most, step);
        slider.Changed += (s, e) =>
        {
            if (loading || state == null) return;
            wanted[setting] = slider.Value;
            ShowValues();
            sendWait.Stop();
            if (!slider.Dragging) sendWait.Start();
        };
        slider.Released += (s, e) =>
        {
            // Cut off with the button still down (Alt+Tab, minimized): the value it was at isn't one the user chose.
            if ((MouseButtons & MouseButtons.Left) != 0) { wanted[setting] = DirectDriveState.Unknown; RefreshControls(); return; }
            // A custom curve shows at 50: a click there asks for it.
            if (state != null && state.Values[setting] == DirectDriveState.Custom && wanted[setting] == DirectDriveState.Unknown)
                wanted[setting] = slider.Value;
            SendWanted();
        };
    }

    static int[] Stops(int least, int most, int step) { return Enumerable.Range(0, (most - least) / step + 1).Select(place => least + place * step).ToArray(); }

    void AddToggle(Control box, int row, int setting)
    {
        string name = DirectDriveSetting.All[setting].Name;
        texts[setting] = Rows.Row(box, row * Ui.RowHeight, name, "");
        var toggle = toggles[setting] = Rows.Toggle(box, row * Ui.RowHeight, name);
        toggle.Changed += () => Change(setting, toggle.Checked ? 1 : 0);
    }

    // Only the buttons: the wheel keeps its settings, so a scan that finds it sends none.
    protected override bool SendsAgain { get { return buttons.Any; } }

    // The live picture is what the screen is for.
    protected override bool PictureNeeded { get { return true; } }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            shown = false;
            if (window != null) window.Resize -= WindowResized;
            window = null;
            sendWait.Dispose();
            liveTimer.Dispose();
            StopListening();
        }
        base.Dispose(disposing);
    }

    public override void Shown()
    {
        window = FindForm();
        if (window != null) window.Resize += WindowResized;
        FollowWindow();
    }

    public override void Hidden()
    {
        if (window != null) window.Resize -= WindowResized;
        window = null;
        FollowWindow();
        base.Hidden();
    }

    void WindowResized(object sender, EventArgs e) { FollowWindow(); }

    // Settings and the logs cover the page without Hidden.
    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        FollowWindow();
    }

    // The wheel is read only while the page can be seen: listening to it, or keeping its HID++ open, next to a game can spoil its force
    // feedback (docs/research/rs50.md, section 5).
    void FollowWindow()
    {
        bool seenNow = window != null && Visible && window.WindowState != FormWindowState.Minimized;
        if (seenNow == shown || IsDisposed) return;
        shown = seenNow;
        if (shown)
        {
            if (!Manual) liveTimer.Start();
            Load();
            return;
        }
        liveTimer.Stop();
        buttonRows.Recording = -1;
        StopCentering();
        SendWanted();
        Listen();
        Disconnect();
    }

    public override void Restyle() { RefreshControls(); }

    // The settings a preset holds, as they are or are about to be.
    protected override string Current()
    {
        if (state != null) currentText = string.Join(",", Enumerable.Range(0, DirectDriveSetting.InPreset).Select(Now));
        return currentText;
    }

    int Now(int setting) { return wanted[setting] != DirectDriveState.Unknown ? wanted[setting] : state.Values[setting]; }

    // A preset picked before isn't sent again by itself: see ForgetPreset.
    protected override bool Matches(string text) { return true; }

    protected override void ApplyPreset(string text)
    {
        var values = text.Split(',').Select(int.Parse).ToArray();
        if (state == null || values.Length != DirectDriveSetting.InPreset) throw new FormatException();
        values.CopyTo(wanted, 0);
        SendWanted();
        RefreshControls();
    }

    // Without a preset, what the wheel had is in its backups.
    protected override void Revert() { }

    protected override bool Keepable { get { return state != null; } }

    // The preset picked last stays picked only if it's still what the wheel has.
    void ForgetPreset()
    {
        var kept = new Presets("profile." + found.SettingsKey + ".", found);
        string name = kept.Picked.Split('=')[0];
        if (name != "" && kept.Text(name) != Current()) kept.Picked = "";
    }

    public override void Load()
    {
        unheard = unread = false;
        // In the tray, only for the buttons' bindings.
        if (!shown) { Listen(); return; }
        ShowStatus("Reading the wheel…");
        DirectDriveState read = null;
        RunOnDevice(hidpp =>
        {
            backedUp.Clear();
            read = DirectDriveProtocol.Read(hidpp);
        }, () =>
        {
            state = read;
            if (!everRead) ForgetPreset();
            everRead = true;
            Listen();
            RefreshControls();
            Loaded();
        }, message =>
        {
            // The picture and the bindings work without its settings.
            Listen();
            unread = true;
            ForgetState();
            ShowStatus(message, true);
        });
    }

    // What the wheel has isn't known any more, and what was asked for is not sent later.
    void ForgetState()
    {
        state = null;
        Nothing().CopyTo(wanted, 0);
        RefreshControls();
    }

    protected override void ClearStatus()
    {
        // The sensitivities and the center aren't in the wheel's profiles.
        ShowStatus(state == null || openView == CalibrationView ? "" : state.Profile == 0 ? "Desktop profile" : "Changes are saved in the wheel's profile " + state.Profile);
    }

    void ShowView(int view)
    {
        openView = view;
        buttonRows.Recording = -1;
        StopCentering();
        RefreshControls();
        if (state != null) ClearStatus();
    }

    void Change(int setting, int value)
    {
        if (loading || state == null) return;
        wanted[setting] = value;
        SendWanted();
    }

    void SendWanted()
    {
        sendWait.Stop();
        if (state == null) { Nothing().CopyTo(wanted, 0); return; }
        var asked = (int[])wanted.Clone();
        for (int setting = 0; setting < asked.Length; setting++)
            if (sliders[setting] != null && sliders[setting].Dragging) asked[setting] = DirectDriveState.Unknown;
            else if (sending == 0 && asked[setting] == state.Values[setting]) asked[setting] = wanted[setting] = DirectDriveState.Unknown;
        if (asked.All(value => value == DirectDriveState.Unknown)) { RefreshControls(); return; }
        Edited();
        LogUserAction(string.Join(", ", Enumerable.Range(0, asked.Length).Where(setting => asked[setting] != DirectDriveState.Unknown)
            .Select(setting => DirectDriveSetting.All[setting].Name + " " + Describe(setting, asked[setting]))));
        int profile = state.Profile;
        string kept = null;
        Send((hidpp, now) =>
        {
            // Changed on its own screen: a write would be kept in a profile the user doesn't see here.
            if (now.Profile != profile) throw new RefusedException("The wheel changed to another profile, so nothing was sent. This is what it has now.");
            if (asked[DirectDriveSetting.Range] != DirectDriveState.Unknown
                && (now.Values[DirectDriveSetting.Range] == DirectDriveState.Unknown || asked[DirectDriveSetting.Range] < now.Values[DirectDriveSetting.Range]))
                NeedsStraight(hidpp, now);
            if (!backedUp.Contains(profile)) Backups.Save(found.SettingsKey, now.Backup(), DeviceLabel);
            backedUp.Add(profile);
            for (int setting = 0; setting < asked.Length; setting++)
                if (asked[setting] != DirectDriveState.Unknown && asked[setting] != now.Values[setting]) DirectDriveProtocol.Write(hidpp, now, setting, asked[setting]);
        }, asked, after =>
        {
            var others = Enumerable.Range(0, asked.Length)
                .Where(setting => asked[setting] != DirectDriveState.Unknown && after.Values[setting] != asked[setting])
                .Select(setting => DirectDriveSetting.All[setting].Name + " " + Describe(setting, after.Values[setting])).ToList();
            if (others.Count > 0) kept = "The wheel kept its own: " + string.Join(", ", others);
        }, () => kept);
    }

    // work on the queue with what the wheel has now, then everything read back whatever happened: a call it refused leaves the ones
    // before it done. asked is no longer wanted after, unless it changed again.
    void Send(Action<Hidpp, DirectDriveState> work, int[] asked, Action<DirectDriveState> check = null, Func<string> remark = null)
    {
        DirectDriveState read = null;
        var before = state;
        string problem = null;
        sending++;
        RunOnDevice(hidpp =>
        {
            var now = DirectDriveProtocol.Read(hidpp, before);
            try { work(hidpp, now); }
            catch (HidppError ex) { problem = ex.Message; }
            catch (RefusedException ex) { problem = ex.Message; }
            catch (NotSupportedException ex) { problem = ex.Message; }
            read = DirectDriveProtocol.Read(hidpp, now);
            if (check != null && problem == null) check(read);
        }, () =>
        {
            sending--;
            // Meanwhile the wheel went away, or was read again.
            if (state == null) return;
            state = read;
            Forget(asked);
            RefreshControls();
            // A refusal leaves something else than the preset picked.
            Edited();
            string note = problem ?? (remark == null ? null : remark());
            if (note == null) ClearStatus(); else ShowStatus(note, true);
        }, message =>
        {
            sending--;
            if (state == null) return;
            // It may have taken the change without saying so: read again.
            ForgetState();
            Note = message + " This is what the wheel has now.";
            Load();
        });
    }

    void Forget(int[] asked)
    {
        for (int setting = 0; setting < asked.Length; setting++) if (wanted[setting] == asked[setting]) wanted[setting] = DirectDriveState.Unknown;
    }

    // On the queue, before the range can get smaller: past its new end, the wheel would be pushed back. A sensitivity makes what the
    // steering says up to 1.8 times off, which still leaves room; with a curve that isn't G-Lite's, it can't be told.
    void NeedsStraight(Hidpp hidpp, DirectDriveState now)
    {
        if (Demo && !Manual) return;
        int sensitivity = DirectDriveProtocol.SteeringSensitivity(hidpp, now);
        if (sensitivity == DirectDriveState.Unknown)
            throw new RefusedException("The wheel doesn't give the steering's curve, so G-Lite can't tell where it is. Change this on the wheel's own screen.");
        now.Values[DirectDriveSetting.Sensitivity] = sensitivity;
        if (sensitivity == DirectDriveState.Custom)
            throw new RefusedException("Set the steering's sensitivity in Calibration first: with its curve now, G-Lite can't tell where the wheel is.");
        if (!heard) throw new RefusedException("Turn the wheel a little and back to straight ahead, let go, then try again: G-Lite doesn't know where it is yet.");
        int range = now.Values[DirectDriveSetting.Range] == DirectDriveState.Unknown ? DirectDriveSetting.MostRange : now.Values[DirectDriveSetting.Range];
        if (Math.Abs(Turned(latest, range)) > StraightDegrees)
            throw new RefusedException("Turn the wheel straight ahead and let go, then try again: the range may get smaller than where it is now.");
    }

    static double Turned(WheelState wheelState, int range) { return (wheelState.Values[WheelState.Steering] - 0x8000) / 32768.0 * range / 2; }

    void PickProfile(int profile)
    {
        if (loading || state == null) return;
        SendWanted();
        if (sending == 0 && profile == state.Profile) return;
        LogUserAction("Wheel's profile " + profile);
        Send((hidpp, now) =>
        {
            if (now.Profile == profile) return;
            // Its range isn't known before it's on, and may be smaller.
            NeedsStraight(hidpp, now);
            DirectDriveProtocol.SetProfile(hidpp, profile);
            if (!Manual) Thread.Sleep(200);
        }, Nothing(), null, null);
    }

    void ShowBackups()
    {
        BackupMenu(backupsButton, found.SettingsKey, null, null, entry =>
        {
            int profile = DirectDriveState.BackupProfile(entry);
            var values = DirectDriveState.FromBackup(entry);
            return (profile == 0 ? "desktop" : "profile " + profile) + ", " + Describe(DirectDriveSetting.Range, values[DirectDriveSetting.Range])
                + ", " + Describe(DirectDriveSetting.Strength, values[DirectDriveSetting.Strength]);
        }, entry => state != null && DirectDriveState.BackupProfile(entry) == state.Profile, entry =>
        {
            // The menu may have been open while the wheel changed.
            if (state == null || DirectDriveState.BackupProfile(entry) != state.Profile) return;
            LogUserAction("Backup restored, of " + When(entry));
            DirectDriveState.FromBackup(entry).CopyTo(wanted, 0);
            SendWanted();
        });
    }

    void TestLights()
    {
        busy = true;
        RefreshControls();
        LogUserAction("Rev lights tested");
        int effect = state.Values[DirectDriveSetting.LightEffect];
        Action finished = () => { busy = false; picture.Lights = 0; RefreshControls(); };
        RunOnDevice(hidpp =>
        {
            for (int step = 1; step <= DirectDriveProtocol.LightCount + 1; step++)
            {
                int level = step <= DirectDriveProtocol.LightCount ? step : 0;
                DirectDriveProtocol.SetLights(hidpp, level);
                if (IsHandleCreated) BeginInvoke((Action)(() => picture.Lights = Lit(effect, level)));
                if (!Manual) Thread.Sleep(level == DirectDriveProtocol.LightCount ? 600 : 100);
            }
        }, () => { finished(); ClearStatus(); }, message => { finished(); ShowError(message); });
    }

    // Which lights an effect lights first, for the picture: bit 0 is the one at the left.
    static int Lit(int effect, int level)
    {
        const int count = DirectDriveProtocol.LightCount;
        Func<int, double> fromMiddle = place => Math.Abs(place - (count - 1) / 2.0);
        return Enumerable.Range(0, count)
            .OrderBy(place => effect == 1 ? fromMiddle(place) : effect == 2 ? -fromMiddle(place) : effect == 3 ? -place : place)
            .Take(level).Sum(place => 1 << place);
    }

    void StartCentering()
    {
        centering = true;
        RefreshControls();
        ShowStatus("Hold the wheel straight ahead and still, then press Confirm.", true);
    }

    void StopCentering()
    {
        if (!centering) return;
        centering = false;
        RefreshControls();
    }

    void SetCenter()
    {
        centering = false;
        busy = true;
        RefreshControls();
        LogUserAction("Center set");
        RunOnDevice(hidpp =>
        {
            using (var motor = ((RacingHidpp)hidpp).Behind(DirectDriveProtocol.Motor))
            {
                int before = DirectDriveProtocol.SetCenter(motor, () => { if (!Manual) Thread.Sleep(300); });
                Log.Add(DeviceLabel, "found", "the center before was " + before.ToString("X4"));
            }
        }, () => { busy = false; RefreshControls(); ShowStatus("Center set, and kept by the wheel"); },
            message => { busy = false; RefreshControls(); ShowError(message); });
    }

    void KeepButtons()
    {
        string text = buttons.ToText();
        if (text == "") Settings.Remove(ButtonsName); else Settings.Set(ButtonsName, text);
        Listen();
        RefreshControls();
    }

    // In the tray too when a button has something to send.
    void Listen()
    {
        bool needed = !unheard && !Demo && (shown || buttons.Any);
        if (!needed) { StopListening(); return; }
        if (listener != null) return;
        // Where the wheel was before says nothing now.
        heard = false;
        try
        {
            listener = new WheelListener(found.Path, DirectDriveInput.Layout, Received,
                why => { if (IsHandleCreated) BeginInvoke((Action)(() => Unheard(why))); }, seen.AddUnknown);
            Log.Add(DeviceLabel, "found", "listening to the wheel");
        }
        catch (IOException ex) { Log.Add(DeviceLabel, "error", ex.Message); }
    }

    void StopListening()
    {
        if (listener != null) listener.Dispose();
        listener = null;
        heard = false;
        buttons.ReleaseAll();
    }

    // On the listener's thread.
    internal void Received(WheelState newState)
    {
        latest = newState;
        shownButtons.Update(newState.Down, clock.ElapsedMilliseconds);
        heard = true;
        seen.Add(newState);
        buttons.Update(newState.Down);
    }

    // The wheel went away: a scan which finds it again reads it.
    void Unheard(string why)
    {
        if (IsDisposed) return;
        Log.Add(DeviceLabel, "found", "stopped listening to the wheel: " + why);
        unheard = true;
        StopListening();
        StopCentering();
        ForgetState();
        Disconnect();
        ShowStatus("The wheel stopped answering. Is it plugged in?", true);
    }

    public override void SetFound(FoundDevice device)
    {
        base.SetFound(device);
        if (unheard || unread) Load();
    }

    internal void ShowLive()
    {
        if (IsDisposed) return;
        // The demo's wheel moves by itself.
        if (Demo && !Manual) Received(FakeRs50.Moving(DateTime.UtcNow));
        long down = shownButtons.At(clock.ElapsedMilliseconds);
        if (latest == displayed && down == displayedDown) return;
        bool buttonsChanged = displayed == null || displayedDown != down;
        displayed = latest;
        displayedDown = down;
        ShowPicture();
        if (openView == BindingsView && buttonsChanged && buttonRows.Recording < 0) ShowButtons();
    }

    void ShowPicture()
    {
        var shownState = displayed ?? latest;
        int range = state == null || state.Values[DirectDriveSetting.Range] == DirectDriveState.Unknown ? 900 : state.Values[DirectDriveSetting.Range];
        picture.Display(Turned(shownState, range),
            DirectDriveInput.Layout.Pedals.Select(axis => shownState.Values[axis] / 65535.0).ToArray(), displayedDown, heard);
    }

    void ShowButtons()
    {
        long down = heard ? displayedDown : 0;
        buttonRows.Pressed = down == 0 ? -1 : DirectDriveInput.Order.First(button => (down >> button & 1) != 0);
        buttonRows.Show(DirectDriveInput.Names, buttons.Bound, true, "", DirectDriveInput.Order);
    }

    void RefreshControls()
    {
        loading = true;
        for (int view = 0; view < viewParts.Length; view++)
            foreach (var control in viewParts[view]) control.Visible = view == openView;
        FitBody(viewHeights[openView]);
        viewPick.Index = openView;
        viewPick.Invalidate();

        bool ready = state != null && !busy;
        if (state != null)
        {
            var names = Enumerable.Range(0, state.Profiles + 1).Select(profile => profile == 0 ? "Desktop" : "Profile " + profile).ToList();
            if (!names.SequenceEqual(profilePick.Items)) { profilePick.Items.Clear(); profilePick.Items.AddRange(names); }
            var range = sliders[DirectDriveSetting.Range];
            if (range.Max != state.MostRange || range.Stops[0] != state.LeastRange)
            {
                range.Max = state.MostRange;
                range.Stops = Stops(state.LeastRange, state.MostRange, 10);
            }
        }
        profilePick.Index = state == null ? -1 : state.Profile;
        profilePick.Enabled = ready;
        profileText.Enable(ready);
        for (int setting = 0; setting < DirectDriveSetting.Count; setting++)
        {
            int value = state == null ? DirectDriveState.Unknown : Now(setting);
            bool usable = ready && value != DirectDriveState.Unknown
                && (setting != DirectDriveSetting.Filter || Now(DirectDriveSetting.AutomaticFilter) != 1)
                // The wheel takes it in its desktop profile only.
                && (setting != DirectDriveSetting.CombinedPedals || state.Profile == 0);
            texts[setting].Enable(usable);
            if (toggles[setting] != null)
            {
                toggles[setting].Enabled = usable;
                if (toggles[setting].Checked != (value == 1)) toggles[setting].Checked = value == 1;
            }
            if (sliders[setting] == null) continue;
            sliders[setting].Enabled = usable;
            sliders[setting].ZeroWhenOff = value == DirectDriveState.Unknown;
            if (!sliders[setting].Dragging) sliders[setting].Value = value == DirectDriveState.Custom ? AxisRange.Linear : Math.Max(0, value);
            sliders[setting].Invalidate();
        }
        int effect = state == null ? DirectDriveState.Unknown : Now(DirectDriveSetting.LightEffect);
        effectPick.Index = effect >= 1 && effect <= Effects.Length ? effect - 1 : -1;
        effectPick.Enabled = ready && effect != DirectDriveState.Unknown;
        lightsText.Enable(ready);
        lightsButton.Enabled = ready;
        backupsButton.Enabled = state != null;
        ShowValues();

        centerText.Enable(ready);
        centerButton.Enabled = ready;
        centerButton.Text = centering ? "Confirm" : "Set center";
        centerButton.Style = centering ? ButtonStyle.Primary : ButtonStyle.Normal;
        cancelButton.Visible = centering && openView == CalibrationView;
        resetButton.Enabled = buttons.Any;
        if (openView == BindingsView) ShowButtons();
        ShowPicture();
        loading = false;
    }

    void ShowValues()
    {
        for (int setting = 0; setting < DirectDriveSetting.Count; setting++)
            if (sliderValues[setting] != null)
                sliderValues[setting].Text = state == null || Now(setting) == DirectDriveState.Unknown ? "" : Describe(setting, Now(setting));
    }

    static string Describe(int setting, int value)
    {
        if (value == DirectDriveState.Unknown) return "unknown";
        switch (setting)
        {
            case DirectDriveSetting.Range: return value + "°";
            case DirectDriveSetting.Strength: return value / 10 + "." + value % 10 + " Nm";
            case DirectDriveSetting.Filter: return value.ToString();
            case DirectDriveSetting.AutomaticFilter: case DirectDriveSetting.CombinedPedals: return value == 1 ? "on" : "off";
            case DirectDriveSetting.LightEffect: return value >= 1 && value <= Effects.Length ? Effects[value - 1] : value.ToString();
            default: return setting >= DirectDriveSetting.Sensitivity ? value == DirectDriveState.Custom ? "Custom" : value.ToString() : value + "%";
        }
    }

    // Off the UI thread.
    protected override string MoreReport()
    {
        // Not what the user did: it can hold a preset's name.
        var lines = Log.Read().Where(line => (line.Who == DeviceLabel || line.Who == "Wheel") && line.Kind != "you").ToList();
        var read = state;
        return "\r\nReceived\r\n" + seen.Report()
            + "\r\nShown\r\n" + (read == null ? "the settings weren't read\r\n" : "profile " + read.Profile + " of " + read.Profiles + "\r\n"
                + string.Concat(read.Values.Select((value, setting) => DirectDriveSetting.All[setting].Name + "=" + Describe(setting, value) + "\r\n")))
            + "\r\nLog" + (Log.On ? "" : " (off)") + "\r\n"
            + string.Concat(lines.Skip(Math.Max(0, lines.Count - 60))
                .Select(line => (line.Time + " " + line.Kind + " " + line.Text + " " + line.Result).TrimEnd() + "\r\n"));
    }
}
