using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

// The wheel turned as it is, the three pedals and every button, lit while it's down.
class WheelPicture : DrawnControl
{
    const int Columns = 6;
    // WheelState.Names, short enough for the picture.
    static readonly string[] Labels =
    {
        "Cross", "Square", "Circle", "Triangle", "Paddle R", "Paddle L", "R2", "L2", "Share", "Options", "R3", "L3",
        "1", "2", "3", "4", "5", "6", "R", "+", "−", "Dial R", "Dial L", "Enter", "PS", "Up", "Right", "Down", "Left"
    };
    // As they stand on the floor.
    public static readonly int[] Pedals = { WheelState.Clutch, WheelState.Brake, WheelState.Accelerator };

    WheelState state = WheelState.AtRest();
    int buttonsDown;
    AxisRange[] ranges = Enumerable.Range(0, WheelState.Axes).Select(AxisRange.Whole).ToArray();
    int degrees = WheelSettings.MaxRange;
    bool known;
    int lights;
    // The rev lights' colours, from the outer pair to the inner one.
    static readonly Color[] LightColors = { Color.LimeGreen, Color.LimeGreen, Color.Orange, Color.Orange, Color.Red };

    // The rev lights the test has lit, as WheelProtocol.SetLights takes them.
    public int Lights { set { lights = value; Invalidate(); } }

    public WheelPicture()
    {
        TabStop = false;
        Cursor = Cursors.Default;
        AccessibleRole = AccessibleRole.Graphic;
        AccessibleName = "Wheel and pedals";
    }

    // reading: whether the state comes from the wheel; without it, only the outlines. shownDown: the buttons to light (ShownButtons).
    public void Display(WheelState newState, int shownDown, AxisRange[] calibration, int rotation, bool reading)
    {
        state = newState;
        buttonsDown = shownDown;
        ranges = calibration;
        degrees = rotation;
        known = reading;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = Begin(e);
        if (Height < 20) return;
        float size = Math.Min(Height - 24 * DpiScale, Width * 0.27f);
        double turned = ranges[WheelState.Steering].Turned(state.Values[WheelState.Steering]) * degrees / 2;
        DrawWheel(graphics, new RectangleF(DpiScale, DpiScale, size, size), (float)turned);
        var small = Ui.Get(8.25f, Ui.Regular);
        var centered = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
        Ui.Draw(graphics, known ? Math.Round(turned) + "°" : "–", small, new RectangleF(0, Height - 18 * DpiScale, size, 18 * DpiScale),
            Theme.Text, centered);

        float left = size + 20 * DpiScale, pedalWidth = 34 * DpiScale, gap = 12 * DpiScale;
        float tall = Height - 40 * DpiScale;
        foreach (int axis in Pedals)
        {
            double pressed = known ? ranges[axis].Pressed(state.Values[axis]) : 0;
            var bar = new RectangleF(left + 0.5f, 18 * DpiScale + 0.5f, pedalWidth - 1, Math.Max(1, tall));
            Ui.Fill(graphics, bar, 4 * DpiScale, Theme.Track, Theme.Track);
            if (pressed > 0)
            {
                float filled = (float)(bar.Height * pressed);
                Ui.Fill(graphics, new RectangleF(bar.X, bar.Bottom - filled, bar.Width, filled), 4 * DpiScale, Theme.Accent, Theme.Accent);
            }
            Ui.Draw(graphics, known ? Math.Round(100 * pressed) + "%" : "–", small,
                new RectangleF(left - gap / 2, 0, pedalWidth + gap, 16 * DpiScale),
                Theme.Text, centered);
            Ui.Draw(graphics, axis == WheelState.Accelerator ? "Gas" : WheelState.AxisNames[axis], small,
                new RectangleF(left - gap / 2, Height - 18 * DpiScale, pedalWidth + gap, 18 * DpiScale), Theme.Dim, centered);
            left += pedalWidth + gap;
        }

        left += 4 * DpiScale;
        int rows = (WheelState.Order.Length + Columns - 1) / Columns;
        float space = 5 * DpiScale, width = (Width - left - space * (Columns - 1)) / Columns,
            height = (Height - 2 * DpiScale - space * (rows - 1)) / rows;
        for (int place = 0; place < WheelState.Order.Length; place++)
        {
            int button = WheelState.Order[place];
            bool down = known && (buttonsDown >> button & 1) != 0;
            var bounds = new RectangleF(left + place % Columns * (width + space) + 0.5f, place / Columns * (height + space) + 0.5f,
                width - 1, height - 1);
            Ui.Fill(graphics, bounds, 4 * DpiScale, down ? Theme.Accent : Theme.Card, down ? Theme.Accent : Theme.Border);
            Ui.Draw(graphics, Labels[button], small, bounds, down ? Theme.OnAccent : Theme.Dim, centered);
        }
    }

    void DrawWheel(Graphics graphics, RectangleF bounds, float turned)
    {
        float rim = bounds.Width * 0.1f, radius = bounds.Width / 2 - rim / 2, hub = bounds.Width * 0.2f;
        var before = graphics.Save();
        graphics.TranslateTransform(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
        graphics.RotateTransform(turned);
        using (var pen = new Pen(Theme.KeyOff, rim)) graphics.DrawEllipse(pen, -radius, -radius, 2 * radius, 2 * radius);
        using (var pen = new Pen(Theme.KeyOff, rim * 1.2f))
        {
            graphics.DrawLine(pen, -radius, 0, radius, 0);
            graphics.DrawLine(pen, 0, 0, 0, radius);
        }
        using (var brush = new SolidBrush(Theme.KeyOff)) graphics.FillEllipse(brush, -hub, -hub, 2 * hub, 2 * hub);
        // Ten rev lights between the hub and the rim: each bit lights a pair, the outer one first.
        float light = bounds.Width * 0.045f, arc = bounds.Width * 0.3f;
        for (int place = 0; place < 2 * LightColors.Length; place++)
        {
            int pair = Math.Min(place, 2 * LightColors.Length - 1 - place);
            double angle = (place - 4.5) * 10 * Math.PI / 180;
            using (var brush = new SolidBrush((lights >> pair & 1) != 0 ? LightColors[pair] : Theme.KeyOff))
                graphics.FillEllipse(brush, (float)(arc * Math.Sin(angle)) - light / 2, (float)(-arc * Math.Cos(angle)) - light / 2, light, light);
        }
        // The mark at the top of the rim.
        using (var pen = new Pen(Theme.Accent, rim)) graphics.DrawArc(pen, -radius, -radius, 2 * radius, 2 * radius, -95, 10);
        graphics.Restore(before);
    }
}

// The G29: a live picture above all three views; its range and spring, its buttons' bindings, and Windows' calibration.
class WheelPage : DevicePage
{
    const int SettingsView = 0, BindingsView = 1, CalibrationView = 2, PictureHeight = 168, NotePadding = 14;
    // Replaced, never changed: the device's queue reads it too.
    volatile WheelSettings settings;
    // What the wheel was sent last, on the queue.
    int sentRange, sentSpring = -1;
    // Opened has just sent the settings, so the read that opened the connection doesn't again.
    bool justOpened;
    // Loaded picks the last preset again, which isn't the user turning the spring on.
    bool restoringPreset;
    int sequence, openView;
    bool loading, ready, shown, unheard;
    // A slider's value in a drag not yet let go, null outside one.
    WheelSettings dragged;
    // Whether the spring may be sent: the user set it, or springWait has passed since the wheel was found.
    volatile bool springReady;
    // On the queue: the wheel may still have a spring G-Lite sent, on a connection since lost. Off is then sent without the wait.
    bool springLeftOn;
    // Just plugged in, the wheel turns by itself to find its ends. How long that takes on a real one isn't measured.
    readonly Timer springWait = new Timer { Interval = Manual ? 50 : 5000 };
    readonly Timer debounce = new Timer { Interval = 120 }, liveTimer = new Timer { Interval = 33 };

    internal override bool Busy { get { return debounce.Enabled || springWait.Enabled || sensitivityWait.Enabled || base.Busy; } }

    readonly WheelPicture picture;
    readonly SegmentedPicker viewPick;
    readonly List<Control>[] viewParts = { new List<Control>(), new List<Control>(), new List<Control>() };
    readonly int[] viewHeights = new int[3];
    readonly RowText rangeText, springText, forceText, lightsText, resetText, newText, backText;
    readonly Slider range, force;
    readonly Toggle springToggle;
    readonly Label rangeValue, forceValue;
    readonly FlatButton lightsButton, resetButton, calibrateButton, backButton;
    readonly ButtonRows buttonRows;
    readonly WheelButtons buttons;

    // The last state, from the listener's thread; displayed is the one the screen shows.
    volatile WheelState latest = WheelState.AtRest();
    WheelState displayed;
    readonly ShownButtons shownButtons = new ShownButtons();
    int displayedDown;
    readonly Stopwatch clock = Stopwatch.StartNew();
    volatile bool heard;
    WheelListener listener;
    readonly WheelSeen seen = new WheelSeen();

    readonly WindowsCalibration windows;
    // Windows' calibration of each axis, null where it isn't known; measuring while a new one is made.
    AxisRange[] calibrated = new AxisRange[WheelState.Axes];
    volatile WheelCalibration measuring;
    readonly Label[] axisValues = new Label[WheelState.Axes];
    // The pedals' sensitivity, by axis (none for the steering), and the calibrations it changed that aren't written yet.
    readonly Slider[] sensitivities = new Slider[WheelState.Axes];
    readonly Label[] sensitivityValues = new Label[WheelState.Axes];
    readonly RowText[] sensitivityTexts = new RowText[WheelState.Axes];
    readonly AxisRange[] edited = new AxisRange[WheelState.Axes];
    // From the keyboard or the mouse's wheel, written once the steps stop.
    readonly Timer sensitivityWait = new Timer { Interval = 300 };

    string SettingsName { get { return "wheel." + found.SettingsKey; } }
    string ButtonsName { get { return "wheelbuttons." + found.SettingsKey; } }

    public WheelPage(FoundDevice found, Hidpp fake) : base(found, fake, found.ShortName, "wheel", "profile." + found.SettingsKey + ".")
    {
        windows = fake is FakeWheel ? ((FakeWheel)fake).Calibration : new WindowsCalibration(0xC24F);
        settings = WheelSettings.FromText(Settings.Get(SettingsName));
        buttons = new WheelButtons(Settings.Get(ButtonsName),
            (binding, down) => { if (down) BindingInput.Press(binding); else BindingInput.Release(binding); });
        debounce.Tick += (s, e) => { debounce.Stop(); Send(); };
        liveTimer.Tick += (s, e) => ShowLive();
        springWait.Tick += (s, e) =>
        {
            springWait.Stop();
            if (unheard) return;
            springReady = true;
            var want = settings;
            RunOnDevice(hidpp => Apply(hidpp, want));
        };

        sensitivityWait.Tick += (s, e) => WriteSensitivity();

        picture = Ui.Add(this, new WheelPicture(), 20, BodyTop, Rows.Width, PictureHeight);
        var sheet = UseBody(BodyTop + PictureHeight + PictureGap).Sheet;
        viewPick = Ui.Add(this, new SegmentedPicker { Items = new[] { "Settings", "Bindings", "Calibration" }, AccessibleName = "View" },
            636 - 228, 72, 228, 32);
        viewPick.Picked += ShowView;

        const int rowHeight = Ui.RowHeight;
        int top = 0;
        Label heading;
        var wheel = Rows.Section(sheet, "Wheel", ref top, new RoundedBox(), 4 * rowHeight, out heading);
        viewParts[SettingsView].AddRange(new Control[] { heading, wheel });
        rangeText = Rows.Row(wheel, 0, "Rotation range", "");
        range = Rows.Slider(wheel, 0, "Rotation range", out rangeValue);
        range.Max = WheelSettings.MaxRange;
        range.Stops = Enumerable.Range(4, 87).Select(tens => tens * 10).ToArray();
        range.Changed += (s, e) => Edit(new WheelSettings(range.Value, settings.Force, settings.SpringOn), range.Dragging);
        range.Released += (s, e) => LetGo();
        springText = Rows.Row(wheel, rowHeight, "Centering spring", "");
        springToggle = Rows.Toggle(wheel, rowHeight, "Centering spring");
        springToggle.Changed += () => Edit(new WheelSettings(settings.Range, settings.Force, springToggle.Checked), false);
        forceText = Rows.Row(wheel, 2 * rowHeight, "Centering spring force", "");
        force = Rows.Slider(wheel, 2 * rowHeight, "Centering spring force", out forceValue);
        // Off, it still says how strong the spring will be once it's turned on.
        force.ZeroWhenOff = false;
        force.Changed += (s, e) => Edit(new WheelSettings(settings.Range, force.Value, settings.SpringOn), force.Dragging);
        force.Released += (s, e) => LetGo();
        lightsText = Rows.Row(wheel, 3 * rowHeight, "Rev lights", "");
        lightsButton = Rows.Button(wheel, 3 * rowHeight, "Test", "Test the rev lights");
        lightsButton.Click += (s, e) => TestLights();
        viewHeights[SettingsView] = top;

        top = 0;
        int count = WheelState.Names.Length;
        var buttonsBox = Rows.Section(sheet, "Buttons", ref top, new RoundedBox(), (count + 1) * rowHeight, out heading);
        // The hint on the title's line, at its right.
        buttonRows = new ButtonRows(buttonsBox, WheelButtons.Actions, Value(sheet, 120, 0, Rows.Width - 100), false, count);
        buttonRows.Assigned += (button, binding) =>
        {
            buttons.Bound[button] = binding;
            KeepButtons();
            LogUserAction(WheelState.Names[button] + ": " + (binding.SequenceEqual(G510Keys.Unbound) ? "Default" : Bindings.Describe(binding)));
        };
        resetText = Rows.Row(buttonsBox, count * rowHeight, "All buttons", "Back to Default");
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
        var axes = Rows.Section(sheet, "Pedals and steering", ref top, new RoundedBox(), (WheelState.Axes + 2) * rowHeight, out heading);
        for (int axis = 0; axis < WheelState.Axes; axis++)
        {
            Rows.Row(axes, axis * rowHeight, WheelState.AxisNames[axis], "");
            axisValues[axis] = Ui.Text(axes, "", Rows.Width - Rows.Inset - 300, axis * rowHeight + Rows.TitleTop, () => Theme.Dim, 9.75f);
            axisValues[axis].AutoSize = false;
            axisValues[axis].Size = new Size(300, 20);
            axisValues[axis].TextAlign = ContentAlignment.TopRight;
        }
        newText = Rows.Row(axes, WheelState.Axes * rowHeight, "New calibration", "");
        calibrateButton = Rows.Button(axes, WheelState.Axes * rowHeight, "Start", "Calibrate");
        calibrateButton.Click += (s, e) => { if (measuring == null) StartMeasuring(); else SaveMeasured(); };
        backText = Rows.Row(axes, (WheelState.Axes + 1) * rowHeight, "", "");
        backButton = Rows.Button(axes, (WheelState.Axes + 1) * rowHeight, "Reset", "Calibration back");
        backButton.Click += (s, e) => { if (measuring != null) StopMeasuring(); else ResetCalibration(); };
        viewParts[CalibrationView].AddRange(new Control[] { heading, axes });
        var pedals = Rows.Section(sheet, "Pedal sensitivity", ref top, new RoundedBox(), WheelPicture.Pedals.Length * rowHeight, out heading);
        for (int place = 0; place < WheelPicture.Pedals.Length; place++)
        {
            int axis = WheelPicture.Pedals[place];
            sensitivityTexts[axis] = Rows.Row(pedals, place * rowHeight, WheelState.AxisNames[axis], "");
            var slider = sensitivities[axis] = Rows.Slider(pedals, place * rowHeight, WheelState.AxisNames[axis] + " sensitivity",
                out sensitivityValues[axis]);
            slider.ZeroWhenOff = false;
            slider.Stops = Enumerable.Range(0, 100 / AxisRange.SensitivityStep + 1).Select(step => step * AxisRange.SensitivityStep).ToArray();
            slider.Changed += (s, e) => EditSensitivity(axis);
            slider.Released += (s, e) => WriteSensitivity();
        }
        viewParts[CalibrationView].AddRange(new Control[] { heading, pedals });
        string windowsText = "Windows keeps the calibration, also without G-Lite, and applies it in games that use DirectInput. Other games "
            + "read the wheel themselves and don't follow it: calibrate in the game there.";
        var note = Rows.Section(sheet, "Where it applies", ref top, new RoundedBox(), Rows.NoteHeight(windowsText) + 2 * NotePadding,
            out heading);
        Rows.Note(note, NotePadding, windowsText);
        viewParts[CalibrationView].AddRange(new Control[] { heading, note });
        viewHeights[CalibrationView] = top;
        RefreshControls();
    }

    // The buttons too are listened to only once the wheel was read.
    protected override bool SendsAgain { get { return base.SendsAgain || buttons.Any; } }

    protected override bool ReopensWhenFound { get { return settings.Any; } }

    // The live picture is what the screen is for.
    protected override bool PictureNeeded { get { return true; } }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { shown = false; debounce.Dispose(); springWait.Dispose(); sensitivityWait.Dispose(); liveTimer.Dispose(); StopListening(); }
        base.Dispose(disposing);
    }

    public override void Shown()
    {
        shown = true;
        base.Shown();
        if (!Manual) liveTimer.Start();
    }

    public override void Hidden()
    {
        shown = false;
        liveTimer.Stop();
        buttonRows.Recording = -1;
        StopMeasuring();
        Listen();
        base.Hidden();
    }

    public override void Restyle() { RefreshControls(); }

    protected override string Current() { return settings.ToText(); }

    protected override void ApplyPreset(string text)
    {
        dragged = null;
        settings = WheelSettings.FromText(text);
        if (!restoringPreset) springReady = true;
        Changed(true);
    }

    // Without a preset there's nothing to go back to: the wheel can't be asked what it had.
    protected override void Revert() { }

    protected override void Lost() { sentRange = 0; sentSpring = -1; springReady = false; }

    protected override void Opened(Hidpp hidpp)
    {
        sentRange = 0;
        sentSpring = -1;
        springReady = false;
        if (settings.SpringOn && IsHandleCreated)
            BeginInvoke((Action)(() => { if (!IsDisposed) { springWait.Stop(); springWait.Start(); } }));
        Apply(hidpp, settings);
        justOpened = true;
    }

    // On the queue: only what differs from what was sent. A range not set after one was sent (a preset without one) is the wheel's
    // full range.
    void Apply(Hidpp hidpp, WheelSettings want)
    {
        int wantedRange = want.Range == 0 && sentRange > 0 ? WheelSettings.MaxRange : want.Range;
        if (wantedRange > 0 && wantedRange != sentRange) { WheelProtocol.SetRange(hidpp, wantedRange); sentRange = wantedRange; }
        int wantedSpring = want.SpringOn ? want.Force : 0;
        if (wantedSpring == sentSpring || (!springReady && (wantedSpring > 0 || !springLeftOn))) return;
        if (wantedSpring > 0) springLeftOn = true;
        WheelProtocol.SetSpring(hidpp, wantedSpring);
        sentSpring = wantedSpring;
        if (wantedSpring == 0) springLeftOn = false;
    }

    public override void Load()
    {
        debounce.Stop();
        ShowStatus("Reading the wheel…");
        bool reads = shown;
        var want = settings;
        AxisRange[] read = null;
        string problem = null;
        RunOnDevice(hidpp =>
        {
            // The range again when the screen opens: G HUB or a game may have set its own. Not the spring: a game may be running.
            if (!justOpened) sentRange = 0;
            Apply(hidpp, want);
            justOpened = false;
            // DirectInput is loaded only once the screen shows.
            if (!reads) return;
            try { read = windows.Read(); }
            catch (Exception ex) { problem = ex.Message; }
        }, () =>
        {
            ready = true;
            unheard = false;
            if (read != null) calibrated = read;
            if (problem != null) Log.Add(DeviceLabel, "error", problem);
            Listen();
            RefreshControls();
            restoringPreset = true;
            Loaded();
            restoringPreset = false;
        }, message =>
        {
            // The next scan that finds the wheel reads it again (SetFound).
            unheard = true;
            ShowStatus(message, true);
        });
    }

    protected override void ClearStatus() { ShowStatus(settings.Any ? "Set by G-Lite, not saved to the wheel" : ""); }

    void ShowView(int view)
    {
        openView = view;
        buttonRows.Recording = -1;
        StopMeasuring();
        RefreshControls();
    }

    void Edit(WheelSettings newSettings, bool dragging)
    {
        if (loading || !ready) return;
        // Saved and sent once let go: a spring that changes under the hands jerks the wheel, and a file written at each step makes
        // the slider lag.
        if (dragging) { dragged = newSettings; ShowValues(); return; }
        Take(newSettings);
        Changed(false);
    }

    void LetGo()
    {
        if (dragged == null) return;
        Take(dragged);
        dragged = null;
        Changed(true);
    }

    void Take(WheelSettings newSettings)
    {
        if (newSettings.Force != settings.Force || newSettings.SpringOn != settings.SpringOn) springReady = true;
        settings = newSettings;
    }

    void Changed(bool now)
    {
        sequence++;
        Settings.Set(SettingsName, settings.ToText());
        Edited();
        RefreshControls();
        // From the keyboard or the mouse's wheel, sent at most every 120 ms.
        if (now) { debounce.Stop(); Send(); }
        else if (!debounce.Enabled) debounce.Start();
    }

    void Send()
    {
        int startedAt = sequence;
        var want = settings;
        RunOnDevice(hidpp => { Apply(hidpp, want); justOpened = false; }, () => { if (startedAt == sequence) ClearStatus(); });
    }

    void TestLights()
    {
        lightsButton.Enabled = false;
        LogUserAction("Rev lights tested");
        RunOnDevice(hidpp =>
        {
            for (int count = 1; count <= 6; count++)
            {
                int lit = count <= 5 ? (1 << count) - 1 : 0;
                WheelProtocol.SetLights(hidpp, lit);
                if (IsHandleCreated) BeginInvoke((Action)(() => picture.Lights = lit));
                if (!Manual) Thread.Sleep(count == 5 ? 600 : 150);
            }
            justOpened = false;
        }, () => { ClearStatus(); RefreshControls(); }, message => { picture.Lights = 0; ShowStatus(message, true); RefreshControls(); });
    }

    void KeepButtons()
    {
        string text = buttons.ToText();
        if (text == "") Settings.Remove(ButtonsName); else Settings.Set(ButtonsName, text);
        Listen();
        RefreshControls();
    }

    // The reports are read while the screen shows, and in the tray only when a button has something to send.
    void Listen()
    {
        bool needed = ready && !unheard && !Demo && (shown || buttons.Any);
        if (!needed) { StopListening(); return; }
        if (listener != null) return;
        try
        {
            listener = new WheelListener(found.Path, Received, why => { if (IsHandleCreated) BeginInvoke((Action)(() => Unheard(why))); }, seen.AddUnknown);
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
    internal void Received(WheelState state)
    {
        latest = state;
        shownButtons.Update(state.Down, clock.ElapsedMilliseconds);
        heard = true;
        seen.Add(state);
        buttons.Update(state.Down);
        // Every state, not only those the screen shows: a pedal's end may last less than a frame.
        var calibration = measuring;
        if (calibration != null) lock (calibration) calibration.Add(state);
    }

    // The wheel went away. Its connection is dropped too, so that a scan which finds it again opens one and sends the settings.
    void Unheard(string why)
    {
        if (unheard || IsDisposed) return;
        Log.Add(DeviceLabel, "found", "stopped listening to the wheel: " + why);
        unheard = true;
        StopListening();
        StopMeasuring();
        RunOnDevice(hidpp => { throw new IOException("The wheel stopped answering. Is it plugged in?"); });
    }

    public override void SetFound(FoundDevice device)
    {
        bool again = unheard;
        base.SetFound(device);
        if (again) Load();
    }

    internal void ShowLive()
    {
        if (IsDisposed) return;
        // The demo's wheel moves by itself.
        if (Demo && !Manual) Received(FakeWheel.Moving(DateTime.UtcNow));
        int down = shownButtons.At(clock.ElapsedMilliseconds);
        if (latest == displayed && down == displayedDown) return;
        bool buttonsChanged = displayed == null || displayedDown != down;
        displayed = latest;
        displayedDown = down;
        ShowPicture();
        if (openView == CalibrationView) RefreshCalibration();
        if (openView != BindingsView || !buttonsChanged || buttonRows.Recording >= 0) return;
        ShowButtons();
    }

    void ShowPicture()
    {
        picture.Display(displayed ?? latest, displayedDown,
            Enumerable.Range(0, WheelState.Axes).Select(axis => edited[axis] ?? calibrated[axis])
                .Select((axisRange, axis) => axisRange == null || axisRange.Max <= axisRange.Min ? AxisRange.Whole(axis) : axisRange).ToArray(),
            settings.Range > 0 ? settings.Range : WheelSettings.MaxRange, heard);
    }

    void ShowButtons()
    {
        int down = heard ? displayedDown : 0;
        buttonRows.Pressed = down == 0 ? -1 : WheelState.Order.First(button => (down >> button & 1) != 0);
        buttonRows.Show(WheelState.Names, buttons.Bound, true,
            "Sent by G-Lite while it runs, along with the wheel's own button", WheelState.Order);
    }

    void RefreshControls()
    {
        loading = true;
        for (int view = 0; view < viewParts.Length; view++)
            foreach (var control in viewParts[view]) control.Visible = view == openView;
        FitBody(viewHeights[openView]);
        viewPick.Index = openView;
        viewPick.Invalidate();
        foreach (var row in new[] { rangeText, springText, lightsText }) row.Enable(ready);
        range.Enabled = springToggle.Enabled = lightsButton.Enabled = ready;
        forceText.Enable(ready && settings.SpringOn);
        force.Enabled = ready && settings.SpringOn;
        if (springToggle.Checked != settings.SpringOn) springToggle.Checked = settings.SpringOn;
        if (!range.Dragging) range.Value = settings.Range > 0 ? settings.Range : WheelSettings.MaxRange;
        range.Invalidate();
        if (!force.Dragging) force.Value = settings.Force;
        force.Invalidate();
        ShowValues();
        resetButton.Enabled = buttons.Any;
        if (openView == BindingsView) ShowButtons();
        RefreshCalibration();
        ShowPicture();
        loading = false;
    }

    void ShowValues()
    {
        var values = dragged ?? settings;
        rangeValue.Text = values.Range > 0 ? values.Range + "°" : "Not set";
        forceValue.Text = values.Force + "%";
    }

    void RefreshCalibration()
    {
        bool known = calibrated.Any(axis => axis != null);
        for (int axis = 0; axis < WheelState.Axes; axis++)
        {
            string text;
            if (measuring != null && calibrated[axis] != null)
            {
                AxisRange result;
                lock (measuring) result = measuring.Result(axis);
                text = result != null ? "Ready: " + Describe(axis, result)
                    : axis == WheelState.Steering ? "Turn it left and right, then hold it straight" : "Press it all the way, then let go";
            }
            else text = calibrated[axis] == null ? "–"
                : axis != WheelState.Steering && calibrated[axis].SameEnds(AxisRange.Whole(axis)) ? "Not calibrated"
                : calibrated[axis].Near(AxisRange.Whole(axis)) ? "Not calibrated" : Describe(axis, calibrated[axis]);
            if (axisValues[axis].Text != text) axisValues[axis].Text = text;
        }
        foreach (int axis in WheelPicture.Pedals) RefreshSensitivity(axis);
        newText.Hint.Text = measuring != null ? "Only what's ready is saved"
            : ready && !known ? "Windows didn't give its calibration of this wheel (see Logs)"
            : "Press each pedal once first: until then it may read wrong";
        calibrateButton.Text = measuring != null ? "Save" : "Start";
        calibrateButton.Style = measuring != null ? ButtonStyle.Primary : ButtonStyle.Normal;
        calibrateButton.Enabled = ready && known && (measuring == null || Measured().Any(axis => axis != null));
        backText.Title.Text = measuring != null ? "Keep the calibration as it was" : "Without calibration";
        backText.Hint.Text = measuring != null ? "" : "The values as the wheel sends them";
        backButton.Text = measuring != null ? "Cancel" : "Reset";
        backButton.Enabled = measuring != null || (ready
            && Enumerable.Range(0, WheelState.Axes).Any(axis => calibrated[axis] != null && !calibrated[axis].Near(AxisRange.Whole(axis))));
    }

    void RefreshSensitivity(int axis)
    {
        var axisRange = edited[axis] ?? calibrated[axis];
        var slider = sensitivities[axis];
        bool usable = ready && measuring == null && axisRange != null && axisRange.Max > axisRange.Min;
        sensitivityTexts[axis].Enable(usable);
        slider.Enabled = usable;
        int sensitivity = axisRange == null ? AxisRange.Linear : axisRange.Sensitivity;
        if (!slider.Dragging && slider.Value != sensitivity) { slider.Value = sensitivity; slider.Invalidate(); }
        string text = axisRange == null ? "" : sensitivity.ToString();
        if (sensitivityValues[axis].Text != text) sensitivityValues[axis].Text = text;
    }

    void EditSensitivity(int axis)
    {
        var axisRange = edited[axis] ?? calibrated[axis];
        if (axisRange == null) return;
        edited[axis] = axisRange.WithSensitivity(sensitivities[axis].Value);
        RefreshSensitivity(axis);
        ShowPicture();
        sensitivityWait.Stop();
        if (!sensitivities[axis].Dragging) sensitivityWait.Start();
    }

    void WriteSensitivity()
    {
        sensitivityWait.Stop();
        var ranges = (AxisRange[])edited.Clone();
        if (ranges.All(axisRange => axisRange == null)) return;
        LogUserAction("Pedal sensitivity: " + string.Join(", ", WheelPicture.Pedals.Where(axis => ranges[axis] != null)
            .Select(axis => WheelState.AxisNames[axis] + " " + ranges[axis].Sensitivity)));
        WriteCalibration(ranges, "Sensitivity saved in Windows. Restart a game that's running.");
    }

    static string Describe(int axis, AxisRange calibration)
    {
        return axis == WheelState.Steering
            ? "center moved by " + ((calibration.Center - 0x8000) / 327.68).ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture) + "%"
            : "from " + calibration.Max + " (up) to " + calibration.Min + " (pressed)";
    }

    // Null too for an axis Windows doesn't list: it can't be written.
    AxisRange[] Measured()
    {
        lock (measuring)
            return Enumerable.Range(0, WheelState.Axes).Select(axis => calibrated[axis] == null ? null : measuring.Result(axis)).ToArray();
    }

    // Off the UI thread.
    protected override string MoreReport()
    {
        string axes;
        try { axes = windows.Report(); }
        catch (Exception ex) { axes = ex.Message + "\r\n"; }
        // Not what the user did: it can hold a preset's name.
        var lines = Log.Read().Where(line => (line.Who == DeviceLabel || line.Who == "Wheel") && line.Kind != "you").ToList();
        return "\r\nWindows' axes (DirectInput)\r\n" + axes
            + "\r\nReceived\r\n" + seen.Report()
            + "\r\nSet=" + settings.ToText() + (settings.SpringOn && !springReady ? ", spring not sent yet" : "") + "\r\n\r\nLog" + (Log.On ? "" : " (off)") + "\r\n"
            + string.Concat(lines.Skip(Math.Max(0, lines.Count - 40))
                .Select(line => (line.Time + " " + line.Kind + " " + line.Text + " " + line.Result).TrimEnd() + "\r\n"));
    }

    void StartMeasuring()
    {
        var calibration = new WheelCalibration();
        if (heard) calibration.Add(latest);
        measuring = calibration;
        LogUserAction("Calibration started");
        RefreshCalibration();
    }

    void StopMeasuring()
    {
        if (measuring == null) return;
        measuring = null;
        RefreshCalibration();
    }

    void SaveMeasured()
    {
        var ranges = Measured();
        measuring = null;
        foreach (int axis in WheelPicture.Pedals)
            if (ranges[axis] != null) ranges[axis] = ranges[axis].WithSensitivity((edited[axis] ?? calibrated[axis]).Sensitivity);
        LogUserAction("Calibration saved: " + string.Join(", ", Enumerable.Range(0, WheelState.Axes).Where(axis => ranges[axis] != null)
            .Select(axis => WheelState.AxisNames[axis] + " " + Describe(axis, ranges[axis]))));
        WriteCalibration(ranges, "Calibration saved in Windows. Restart a game that's running.");
    }

    void ResetCalibration()
    {
        LogUserAction("Calibration reset");
        WriteCalibration(Enumerable.Range(0, WheelState.Axes)
            .Select(axis => calibrated[axis] == null ? null : AxisRange.Whole(axis)).ToArray(),
            "Calibration reset in Windows. Restart a game that's running.");
    }

    void WriteCalibration(AxisRange[] ranges, string doneText)
    {
        calibrateButton.Enabled = backButton.Enabled = false;
        AxisRange[] read = null;
        // A sensitivity changed meanwhile builds on these ends, not the old ones, and stays for its own write.
        for (int axis = 0; axis < ranges.Length; axis++) edited[axis] = ranges[axis] ?? edited[axis];
        var editedBefore = (AxisRange[])edited.Clone();
        Action forget = () =>
        {
            for (int axis = 0; axis < edited.Length; axis++) if (edited[axis] == editedBefore[axis]) edited[axis] = null;
        };
        Action<string> failed = message => { forget(); RefreshControls(); ShowError(message); };
        RunOnDevice(hidpp =>
        {
            windows.Write(ranges);
            read = windows.Read();
        }, () => { calibrated = read; forget(); RefreshControls(); ShowStatus(doneText); }, failed);
    }
}
