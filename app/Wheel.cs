using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

// What differs from one wheel to another in what it sends: its buttons and axes, where the picture shows them, and its input report.
class WheelLayout
{
    // Labels are the names, short enough for the picture. Pedals are the axes shown as bars, as they stand on the floor.
    public string[] Names, Labels, AxisNames;
    public int[] Order, Pedals;
    // Null for a report that isn't the wheel's.
    public Func<byte[], int, WheelState> Decode;
    // The bytes of a report that Decode reads: one that differs only past them says nothing new.
    public int Used;

    public static readonly WheelLayout G29 = new WheelLayout
    {
        Names = WheelState.Names, AxisNames = WheelState.AxisNames, Order = WheelState.Order, Decode = WheelState.Decode, Used = 10,
        Pedals = new[] { WheelState.Clutch, WheelState.Brake, WheelState.Accelerator },
        Labels = new[]
        {
            "Cross", "Square", "Circle", "Triangle", "Paddle R", "Paddle L", "R2", "L2", "Share", "Options", "R3", "L3",
            "1", "2", "3", "4", "5", "6", "R", "+", "−", "Dial R", "Dial L", "Enter", "PS", "Up", "Right", "Down", "Left"
        }
    };
}

// What the G29 (C24F) says in one input report (docs/research/g29.md): the axes as sent, the buttons and the D-pad's directions as bits.
class WheelState
{
    public const int Steering = 0, Accelerator = 1, Brake = 2, Clutch = 3, Axes = 4, ButtonCount = 25;
    public static readonly string[] AxisNames = { "Steering", "Accelerator", "Brake", "Clutch" };

    // Bit order is the report's, which G HUB numbers from 1; then the D-pad's four directions.
    public static readonly string[] Names =
    {
        "Cross", "Square", "Circle", "Triangle", "Right paddle", "Left paddle", "R2", "L2", "Share", "Options", "R3", "L3",
        "Gear 1", "Gear 2", "Gear 3", "Gear 4", "Gear 5", "Gear 6", "Reverse", "+", "−", "Dial right", "Dial left", "Enter", "PS",
        "D-pad up", "D-pad right", "D-pad down", "D-pad left"
    };

    // Where each stands in the picture and in the Bindings view.
    public static readonly int[] Order =
        { 25, 27, 28, 26, 5, 4, 0, 1, 2, 3, 7, 6, 11, 10, 8, 9, 24, 23, 19, 20, 22, 21, 12, 13, 14, 15, 16, 17, 18 };

    public int[] Values = new int[Axes];
    public long Down;
    // The report as it came, for the device report.
    public byte[] Raw = new byte[0];

    public static int Full(int axis) { return axis == Steering ? 0xFFFF : 0xFF; }

    // Centred, the pedals up.
    public static WheelState AtRest()
    {
        var state = new WheelState();
        state.Values[Steering] = 0x8000;
        for (int axis = Accelerator; axis < Axes; axis++) state.Values[axis] = 0xFF;
        return state;
    }

    // Windows puts the report id, 0, in front. Null for another report.
    public static WheelState Decode(byte[] report, int length)
    {
        if (length < 10 || report[0] != 0) return null;
        var state = new WheelState
        {
            Down = report[1] >> 4 | report[2] << 4 | report[3] << 12 | (report[4] & 0x1F) << 20 | Directions(report[1] & 0x0F) << ButtonCount
        };
        state.Values[Steering] = report[5] | report[6] << 8;
        state.Values[Accelerator] = report[7];
        state.Values[Brake] = report[8];
        state.Values[Clutch] = report[9];
        state.Raw = report.Take(length).ToArray();
        return state;
    }

    // The D-pad's four directions as bits, from its position: 0 is up, then clockwise, 8 and more released. A diagonal is two directions.
    public static int Directions(int hat)
    {
        int bits = 0;
        for (int direction = 0; direction < 4 && hat < 8; direction++)
            if (hat == direction * 2 || hat == direction * 2 + 1 || hat == (direction * 2 + 7) % 8) bits |= 1 << direction;
        return bits;
    }
}

// The rotation range, 0 until it's set, and the centering spring: the wheel can't be asked for them.
class WheelSettings
{
    // The spring's force is G HUB's default until it's set.
    public const int MinRange = 40, MaxRange = 900, DefaultForce = 10;
    const string On = "on";
    public readonly int Range;
    public readonly bool SpringOn;
    // -1 until it's set.
    readonly int force;

    public WheelSettings(int range, int springForce, bool springOn)
    {
        // Never outside: a G29 demo calls 924 "possibly damaging" (docs/research/g29.md).
        Range = range <= 0 ? 0 : Math.Max(MinRange, Math.Min(MaxRange, range));
        SpringOn = springOn;
        // 0.1.27-beta had no switch: 0 was its off.
        force = springForce < 0 || (springForce == 0 && !springOn) ? -1 : Math.Max(1, Math.Min(100, springForce));
    }

    public int Force { get { return force < 0 ? DefaultForce : force; } }

    public bool Any { get { return Range > 0 || SpringOn; } }

    // Without "on", as 0.1.27-beta wrote it, the spring is off.
    public string ToText() { return Any || force >= 0 ? Range + "," + force + (SpringOn ? "," + On : "") : ""; }

    public static WheelSettings FromText(string text)
    {
        var parts = (text ?? "").Split(',');
        int range = 0, springForce = -1;
        return parts.Length >= 2 && int.TryParse(parts[0], out range) && int.TryParse(parts[1], out springForce)
            ? new WheelSettings(range, springForce, parts.Length > 2 && parts[2] == On) : new WheelSettings(0, -1, false);
    }
}

// The commands of Logitech's older wheels, 7 bytes in an output report (hid-lg4ff, facts only; docs/research/g29.md).
static class WheelProtocol
{
    public static void SetRange(Hidpp hidpp, int degrees)
    {
        degrees = Math.Max(WheelSettings.MinRange, Math.Min(WheelSettings.MaxRange, degrees));
        hidpp.SetOutput(0, 0xF8, 0x81, (byte)degrees, (byte)(degrees >> 8), 0, 0, 0);
    }

    // The five rev lights, bit 0 the first to light.
    public static void SetLights(Hidpp hidpp, int mask) { hidpp.SetOutput(0, 0xF8, 0x12, (byte)(mask & 0x1F), 0, 0, 0, 0); }

    // Linux's autocenter: up to two thirds, slope and strength grow at one rate, then at another.
    public static void SetSpring(Hidpp hidpp, int percent)
    {
        if (percent <= 0) { hidpp.SetOutput(0, 0xF5, 0, 0, 0, 0, 0, 0); return; }
        const int bend = 0xAAAA;
        int force = Math.Min(100, percent) * 0xFFFF / 100, low = Math.Min(force, bend), high = force - low;
        byte slope = (byte)((12 * low + 6 * high) / 2 / bend), strength = (byte)((128 * low + 255 * high) / bend);
        hidpp.SetOutput(0, 0xFE, 0x0D, slope, slope, strength, 0, 0);
        hidpp.SetOutput(0, 0x14, 0, 0, 0, 0, 0, 0);
    }

    // From compatibility or PS4 mode to PC mode: the wheel leaves and comes back as C24F, until it's unplugged. In PS4 mode (C260)
    // the same commands go in output report 30.
    public static void SwitchToPcMode(Hidpp hidpp, bool fromPs4)
    {
        byte id = (byte)(fromPs4 ? 0x30 : 0x00);
        hidpp.SetOutput(id, 0xF8, 0x0A, 0, 0, 0, 0, 0);
        hidpp.SetOutput(id, 0xF8, 0x09, 0x05, 0x01, 0x01, 0, 0);
    }
}

// An axis's calibration as Windows keeps it: the values, as the wheel sends them, that count as one end, the middle and the other end.
class AxisRange
{
    public readonly int Min, Center, Max;

    public AxisRange(int min, int center, int max) { Min = min; Center = center; Max = max; }

    public static AxisRange Whole(int axis) { return Pedal(0, WheelState.Full(axis)); }

    // Windows makes the middle half of the output: halfway for a linear pedal, nearer to where it's up (max) for one that reacts
    // sooner. From a tenth of the travel to nine tenths, so neither side is empty.
    public static AxisRange Pedal(int min, int max, int sensitivity = Linear)
    {
        return new AxisRange(min, min + ((max - min) * (100 + 8 * sensitivity) + 500) / 1000, max);
    }

    public const int Linear = 50, SensitivityStep = 5;

    // A pedal's, 0 to 100, from where its middle is.
    public int Sensitivity
    {
        get
        {
            if (Center <= Min || Center >= Max) return Linear;
            double exact = ((Center - Min) * 1000.0 / (Max - Min) - 100) / 8;
            return Math.Max(0, Math.Min(100, (int)Math.Round(exact / SensitivityStep) * SensitivityStep));
        }
    }

    public AxisRange WithSensitivity(int sensitivity) { return Pedal(Min, Max, sensitivity); }

    public bool SameEnds(AxisRange other) { return Math.Abs(Min - other.Min) <= 1 && Math.Abs(Max - other.Max) <= 1; }

    public bool Near(AxisRange other)
    {
        return Math.Abs(Min - other.Min) <= 1 && Math.Abs(Center - other.Center) <= 1 && Math.Abs(Max - other.Max) <= 1;
    }

    // How far a pedal is pressed, 0 to 1, as Windows gives it to games: it sends its highest value when it's up.
    public double Pressed(int value)
    {
        if (Max <= Min) return 0;
        double pressed = Center <= Min || Center >= Max ? (Max - value) / (double)(Max - Min)
            : value >= Center ? (Max - value) / (2.0 * (Max - Center)) : 0.5 + (Center - value) / (2.0 * (Center - Min));
        return Math.Max(0, Math.Min(1, pressed));
    }

    // Where the wheel is turned, -1 to 1.
    public double Turned(int value)
    {
        int side = value < Center ? Center - Min : Max - Center;
        return side <= 0 ? 0 : Math.Max(-1, Math.Min(1, (value - Center) / (double)side));
    }
}

// The axes' ends met while the user presses each pedal and turns the wheel.
class WheelCalibration
{
    // Let go or pressed to the end, a pedal may stop a step or two short.
    const int DeadZone = 3, LeastTravel = 64, LeastTurn = 0x1000, FarthestCenter = 0x2000;
    readonly int[] lowest = Enumerable.Repeat(int.MaxValue, WheelState.Axes).ToArray(), highest = new int[WheelState.Axes];
    WheelState last;

    public void Add(WheelState state)
    {
        last = state;
        for (int axis = 0; axis < WheelState.Axes; axis++)
        {
            lowest[axis] = Math.Min(lowest[axis], state.Values[axis]);
            highest[axis] = Math.Max(highest[axis], state.Values[axis]);
        }
    }

    // An axis's calibration with the pedals up and the wheel straight now; null for one that hasn't moved enough.
    public AxisRange Result(int axis)
    {
        if (last == null) return null;
        int now = last.Values[axis];
        if (axis == WheelState.Steering)
            return highest[axis] - lowest[axis] < LeastTurn || Math.Abs(now - 0x8000) > FarthestCenter ? null
                : new AxisRange(0, now, WheelState.Full(axis));
        return now - lowest[axis] < LeastTravel ? null : AxisRange.Pedal(lowest[axis] + DeadZone, now - DeadZone);
    }
}

// For the device report: each axis's ends and the buttons, in the order first pressed, since the screen was made.
class WheelSeen
{
    readonly WheelLayout layout;
    readonly int[] lowest, highest;
    readonly List<int> pressed = new List<int>();
    WheelState last;
    byte[] unknown;

    public WheelSeen(WheelLayout layout)
    {
        this.layout = layout;
        lowest = Enumerable.Repeat(int.MaxValue, layout.AxisNames.Length).ToArray();
        highest = new int[layout.AxisNames.Length];
    }

    // The first report that isn't laid out as expected.
    public void AddUnknown(byte[] report) { lock (pressed) if (unknown == null) unknown = report; }

    // On the listener's thread.
    public void Add(WheelState state)
    {
        lock (pressed)
        {
            last = state;
            for (int axis = 0; axis < lowest.Length; axis++)
            {
                lowest[axis] = Math.Min(lowest[axis], state.Values[axis]);
                highest[axis] = Math.Max(highest[axis], state.Values[axis]);
            }
            for (int button = 0; state.Down != 0 && button < layout.Names.Length; button++)
                if ((state.Down >> button & 1) != 0 && !pressed.Contains(button)) pressed.Add(button);
        }
    }

    public string Report()
    {
        lock (pressed)
        {
            string other = unknown == null ? "" : "not understood=" + BitConverter.ToString(unknown).Replace("-", " ") + "\r\n";
            if (last == null) return other == "" ? "nothing received\r\n" : other;
            Func<IEnumerable<int>, string> names = buttons => string.Join(", ", buttons.Select(button => layout.Names[button]).DefaultIfEmpty("none"));
            return other + "last=" + BitConverter.ToString(last.Raw).Replace("-", " ") + "\r\n"
                + string.Concat(Enumerable.Range(0, lowest.Length)
                    .Select(axis => layout.AxisNames[axis] + "=" + lowest[axis] + ".." + highest[axis] + "\r\n"))
                + "pressed, in order: " + names(pressed) + "\r\n"
                + "not pressed yet: " + names(layout.Order.Where(button => !pressed.Contains(button))) + "\r\n";
        }
    }
}

// The buttons to show as down: a click of the dial is over before the screen's next frame (@jmapagchema's G29), so each press shows for
// a moment.
class ShownButtons
{
    public const int LeastMilliseconds = 150;
    readonly long[] pressedAt;
    long down;

    public ShownButtons(int count) { pressedAt = Enumerable.Repeat(-1L, count).ToArray(); }

    // On the listener's thread. The times are any clock's, in milliseconds from 0.
    public void Update(long nowDown, long time)
    {
        lock (pressedAt)
        {
            for (int button = 0; button < pressedAt.Length; button++)
                if ((nowDown >> button & 1) != 0 && (down >> button & 1) == 0) pressedAt[button] = time;
            down = nowDown;
        }
    }

    public long At(long time)
    {
        lock (pressedAt)
        {
            long shown = down;
            for (int button = 0; button < pressedAt.Length; button++)
                if (pressedAt[button] >= 0 && time - pressedAt[button] < LeastMilliseconds) shown |= 1L << button;
            return shown;
        }
    }
}

// Reads the wheel's input reports and passes on each one that differs from the last. Overlapped reads: the callbacks run on a thread
// pool thread. It ends when the wheel goes away.
class WheelListener : IDisposable
{
    readonly FileStream stream;
    readonly int reportLength;
    volatile bool done;

    public WheelListener(string path, WheelLayout layout, Action<WheelState> changed, Action<string> ended, Action<byte[]> notUnderstood)
    {
        var handle = Devices.Open(path);
        if (handle.IsInvalid) throw new IOException("Can't listen to the wheel (error " + Marshal.GetLastWin32Error() + ")");
        reportLength = Hidpp.InputLength(handle);
        // One report a read, as GKeyListener: a larger buffer would lose a dial click between two reports.
        stream = new FileStream(handle, FileAccess.ReadWrite, 1, true);
        Listen(layout, changed, ended, notUnderstood);
    }

    async void Listen(WheelLayout layout, Action<WheelState> changed, Action<string> ended, Action<byte[]> notUnderstood)
    {
        byte[] buffer = new byte[Math.Max(layout.Used, reportLength)], before = new byte[layout.Used];
        string why = "the wheel stopped answering";
        bool any = false;
        while (!done)
        {
            int read;
            try { read = await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false); }
            catch (Exception ex) { why = ex.Message; break; }
            if (read <= 0) break;
            // The wheel may send a report every few milliseconds, most of them the same.
            bool same = any && read >= before.Length;
            for (int i = 0; same && i < before.Length; i++) same = buffer[i] == before[i];
            if (same) continue;
            var state = layout.Decode(buffer, read);
            if (state == null) { notUnderstood(buffer.Take(read).ToArray()); continue; }
            Array.Copy(buffer, before, before.Length);
            any = true;
            try { if (!done) changed(state); }
            catch (Exception ex) { Log.Add("Wheel", "error", ex.Message); }
        }
        // An exception leaving an async void would end G-Lite.
        try { if (!done) ended(why); }
        catch (Exception ex) { Log.Add("Wheel", "error", ex.Message); }
    }

    public void Dispose() { done = true; stream.Dispose(); }
}

// The buttons' bindings, a binding each (Buttons.cs's four bytes), sent by G-Lite as they're pressed. The wheel keeps none, and games
// get the wheel's own button all the same.
class WheelButtons
{
    public static readonly ButtonAction[] Actions = Bindings.KeyboardActions
        .Select(action => action.Bytes.SequenceEqual(G510Keys.Unbound) ? new ButtonAction("Default", "80000000") : action).ToArray();

    public readonly byte[][] Bound;
    readonly byte[][] pressed;
    readonly Action<byte[], bool> send;
    // The buttons down in the last state; -1 before the first: a gear already in then isn't a press.
    long down = -1;

    public WheelButtons(int count, string text, Action<byte[], bool> send)
    {
        Bound = G510Keys.FromText(text, count);
        pressed = new byte[count][];
        this.send = send;
    }

    public string ToText() { return Any ? G510Keys.ToText(Bound) : ""; }

    public bool Any { get { return Bound.Any(BindingInput.Acts); } }

    // On the listener's thread. What a button sent is kept, so its release matches when its binding changed meanwhile.
    public void Update(long nowDown)
    {
        lock (pressed)
        {
            long changed = down < 0 ? 0 : nowDown ^ down;
            down = nowDown;
            for (int button = 0; changed != 0 && button < pressed.Length; button++)
            {
                if ((changed >> button & 1) == 0) continue;
                if ((nowDown >> button & 1) == 0) Release(button);
                else if (BindingInput.Acts(Bound[button]))
                {
                    pressed[button] = Bound[button];
                    send(pressed[button], true);
                }
            }
        }
    }

    // The wheel isn't listened to any more: nothing stays held.
    public void ReleaseAll()
    {
        lock (pressed)
        {
            for (int button = 0; button < pressed.Length; button++) Release(button);
            down = -1;
        }
    }

    void Release(int button)
    {
        if (pressed[button] == null) return;
        send(pressed[button], false);
        pressed[button] = null;
    }
}
