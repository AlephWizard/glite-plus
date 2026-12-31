using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

// A key's own colour over the live effect: always, breathing, turning through every hue, or only once it's pressed.
class KeyPaint
{
    public const int Static = 0, Breathe = 1, Cycle = 2, Echo = 3;
    public static readonly string[] EffectNames = { "Static", "Breathe", "Cycle", "Echo" };
    public int Effect, Color;

    public bool Same(KeyPaint other) { return other != null && Effect == other.Effect && Color == other.Color; }

    // `k`, then a group per effect and colour, `<effect><color>` and its lighting ids: k0FF0000.1.13.16/20000FF.B4
    public static string ToText(Dictionary<int, KeyPaint> keys)
    {
        return "k" + string.Join("/", keys.OrderBy(pair => pair.Key).GroupBy(pair => pair.Value.Effect + pair.Value.Color.ToString("X6"))
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => group.Key + "." + string.Join(".", group.Select(pair => pair.Key.ToString("X")))));
    }

    // Null for none.
    public static Dictionary<int, KeyPaint> FromText(string text)
    {
        if (text.Length < 2 || text[0] != 'k') return null;
        var keys = new Dictionary<int, KeyPaint>();
        foreach (var group in text.Substring(1).Split('/'))
        {
            var parts = group.Split('.');
            var paint = new KeyPaint
            {
                Effect = Math.Max(0, Math.Min(EffectNames.Length - 1, parts[0][0] - '0')),
                Color = int.Parse(parts[0].Substring(1), NumberStyles.HexNumber) & 0xFFFFFF
            };
            foreach (var id in parts.Skip(1)) keys[int.Parse(id, NumberStyles.HexNumber)] = paint;
        }
        return keys.Count == 0 ? null : keys;
    }
}

// Draws the keys' own colours over a frame of a live effect.
class KeyPainter : IDisposable
{
    const double BreathSeconds = 3, CycleSeconds = 6, EchoSeconds = 1;
    Dictionary<int, KeyPaint> keys;
    // Only while a key lights when it's pressed.
    KeyPresses presses;
    readonly List<int> passedOn = new List<int>();
    readonly Dictionary<int, double> pressedAt = new Dictionary<int, double>();

    public void Set(Dictionary<int, KeyPaint> newKeys)
    {
        if (ReferenceEquals(keys, newKeys)) return;
        keys = newKeys;
        bool listens = keys != null && keys.Values.Any(paint => paint.Effect == KeyPaint.Echo);
        if (listens && presses == null) presses = new KeyPresses();
        else if (!listens) Dispose();
    }

    public string Problem
    {
        get { return presses != null && !presses.Listening ? "Echo can't see key presses on this PC." : null; }
    }

    // A key press, as a USB usage, beside the hook's (the self-test).
    public void Pressed(int usage) { passedOn.Add(usage); }

    public void Draw(KeyField field, double seconds, int[] colors)
    {
        if (keys == null) return;
        foreach (int usage in presses != null ? presses.Take().Concat(passedOn) : passedOn)
        {
            int pressed = GameModeKeys.LightingId(usage);
            // Scan code 2B is # on ISO keyboards, as in Echo.
            if (usage == 0x31 && !field.Ids.Contains(pressed)) pressed = GameModeKeys.LightingId(0x32);
            pressedAt[pressed] = seconds;
        }
        passedOn.Clear();
        for (int i = 0; i < field.Count; i++)
        {
            KeyPaint paint;
            if (!keys.TryGetValue(field.Ids[i], out paint)) continue;
            double at;
            switch (paint.Effect)
            {
                case KeyPaint.Breathe:
                    colors[i] = ScreenCapture.Blend(0, paint.Color, 0.5 + 0.5 * Math.Cos(2 * Math.PI * seconds / BreathSeconds));
                    break;
                case KeyPaint.Cycle:
                    var hue = KeyboardView.Hsv(seconds / CycleSeconds % 1, 1, 1);
                    colors[i] = hue.R << 16 | hue.G << 8 | hue.B;
                    break;
                case KeyPaint.Echo:
                    if (pressedAt.TryGetValue(field.Ids[i], out at) && seconds - at < EchoSeconds)
                        colors[i] = ScreenCapture.Blend(colors[i], paint.Color, 1 - Math.Max(0, seconds - at) / EchoSeconds);
                    break;
                default: colors[i] = paint.Color; break;
            }
        }
    }

    public void Dispose()
    {
        if (presses != null) presses.Dispose();
        presses = null;
    }
}

// The keys Quick selection picks: places on the keyboard, but the letters, which are where the layout has them (M is right of L on an
// AZERTY keyboard).
static class KeyGroups
{
    static readonly int[] Moves = { 0x1A, 0x04, 0x16, 0x07 };

    // The first by what its keys type: WASD, or ZQSD on an AZERTY keyboard.
    public static string[] Names
    {
        get { return new[] { string.Join("", Moves.Select(Bindings.KeyName)), "Letters", "Arrows", "All" }; }
    }

    // As USB usages; null for all.
    public static int[] Usages(int group)
    {
        if (group == 0) return Moves;
        if (group == 2) return new[] { 0x4F, 0x50, 0x51, 0x52 };
        if (group == 3) return null;
        return Enumerable.Range(0, 26).Select(letter => TypingLayout.UsageOf((char)('A' + letter))).ToArray();
    }
}

// The Bindings view's Key colors section, over the view's picture: the keys picked there (clicks, a drag, Quick selection, or pressed on
// the keyboard) take a colour and an effect. The page holds the colours (Lighting.Keys) and changes them on Painted.
sealed class KeyColorsSection
{
    readonly DevicePage page;
    readonly KeyPicture picture;
    readonly Label heading;
    readonly RoundedBox box;
    readonly RowText selectedRow, colorRow, effectRow, removeRow;
    readonly FlatButton clear, remove, removeAll;
    readonly SegmentedPicker groups, layouts;
    readonly Toggle pressing;
    readonly ColorRow colors;
    readonly Dropdown effects;
    readonly HashSet<int> selected = new HashSet<int>();
    Dictionary<int, KeyPaint> keys;
    bool usable = true;
    // What the next colour or effect picked goes with, when the picked keys have none or differ.
    KeyPaint next = new KeyPaint { Color = 0xFF2020 };
    KeyCatcher catcher;
    Form watchedForm;
    // Keys by lighting id, and their paint: null takes it away.
    public event Action<List<int>, KeyPaint> Painted;

    public KeyColorsSection(DevicePage page, Control sheet, KeyPicture picture, ref int top)
    {
        this.page = page;
        this.picture = picture;
        const int rowHeight = Ui.RowHeight;
        box = Rows.Section(sheet, "Key colors", ref top, new RoundedBox(), 7 * rowHeight, out heading);
        int y = 0;
        Rows.Row(box, y, "Keyboard layout", "Names the keys; Automatic is Windows' layout");
        layouts = Rows.Picker(box, y, "Keyboard layout", TypingLayout.Names, 288);
        layouts.Picked += index => { TypingLayout.Choice = index; Refresh(); };
        y += rowHeight;
        selectedRow = Rows.Row(box, y, "Selected keys", "");
        clear = Rows.Button(box, y, "Deselect", "Deselect the keys");
        clear.Click += (s, e) => Select(new int[0]);
        y += rowHeight;
        Rows.Row(box, y, "Quick selection", "");
        groups = Rows.Picker(box, y, "Quick selection", KeyGroups.Names, 288);
        groups.Picked += index =>
        {
            var usages = KeyGroups.Usages(index);
            Select(usages == null ? Ids() : usages.Select(GameModeKeys.LightingId).Where(id => Ids().Contains(id)));
        };
        y += rowHeight;
        Rows.Row(box, y, "Select by pressing keys", "They type nothing until it's off");
        pressing = Rows.Toggle(box, y, "Select by pressing keys");
        pressing.Changed += () => Catch(pressing.Checked);
        y += rowHeight;
        colorRow = Rows.Row(box, y, "Color of these keys", "");
        colors = new ColorRow(box, Rows.Width - Rows.Inset - ColorRow.Widest, y + (rowHeight - ColorRow.Size) / 2, true, "key color");
        colors.Picked += color => Paint(new KeyPaint { Color = color, Effect = Current().Effect });
        y += rowHeight;
        effectRow = Rows.Row(box, y, "Effect of these keys", "");
        effects = Rows.Dropdown(box, y, "Effect of these keys");
        effects.Items.AddRange(KeyPaint.EffectNames);
        effects.Picked += index => Paint(new KeyPaint { Color = Current().Color, Effect = index });
        y += rowHeight;
        removeRow = Rows.Row(box, y, "Remove colors", "");
        removeAll = Rows.Button(box, y, "All keys", "Remove every key's color");
        removeAll.Click += (s, e) => { if (keys != null && Painted != null) Painted(keys.Keys.ToList(), null); };
        remove = Ui.Add(box, new FlatButton { Text = "These keys", AccessibleName = "Remove these keys' color" },
            Rows.Width - Rows.Inset - 2 * Rows.ButtonWidth - 8, y + (rowHeight - Rows.ControlHeight) / 2, Rows.ButtonWidth, Rows.ControlHeight);
        remove.Click += (s, e) => { if (Painted != null) Painted(selected.ToList(), null); };
        picture.MultiPick = true;
        picture.CanPick = id => true;
        picture.Label = (id, name) => TypingLayout.Typed(GameModeKeys.Code(id)) ?? name;
        picture.IdPicked += id => { if (!selected.Remove(id)) selected.Add(id); Refresh(); };
        picture.KeysPicked += picked =>
        {
            foreach (int key in picked) if (picture.IdOf(key) >= 0) selected.Add(picture.IdOf(key));
            Refresh();
        };
        box.Disposed += (s, e) => EndCatch();
    }

    public bool Shown
    {
        set
        {
            heading.Visible = box.Visible = value;
            if (!value) EndCatch();
        }
    }

    HashSet<int> Ids() { return new HashSet<int>(Enumerable.Range(0, picture.Count).Select(picture.IdOf).Where(id => id >= 0)); }

    void Select(IEnumerable<int> ids)
    {
        var picked = ids.ToList();
        selected.Clear();
        selected.UnionWith(picked);
        Refresh();
    }

    // The picked keys' paint when they share one.
    KeyPaint Current()
    {
        KeyPaint shared = null;
        foreach (int id in selected)
        {
            KeyPaint paint;
            if (keys == null || !keys.TryGetValue(id, out paint) || shared != null && !paint.Same(shared)) return next;
            shared = paint;
        }
        return shared ?? next;
    }

    void Paint(KeyPaint paint)
    {
        next = paint;
        if (selected.Count > 0 && Painted != null) Painted(selected.ToList(), paint);
        else Refresh();
    }

    // on: false while the Screen effect, which has its own zones, runs.
    public void Show(Dictionary<int, KeyPaint> newKeys, bool on)
    {
        keys = newKeys;
        usable = on;
        selected.IntersectWith(Ids());
        Refresh();
    }

    void Refresh()
    {
        bool any = usable && selected.Count > 0;
        var paint = Current();
        selectedRow.Hint.Text = !usable ? "Turn off the Screen effect to color keys"
            : selected.Count == 0 ? "Click keys above, or drag across them"
            : selected.Count == 1 ? "1 key" : selected.Count + " keys";
        clear.Enabled = selected.Count > 0;
        layouts.Index = TypingLayout.Choice;
        groups.Items = KeyGroups.Names;
        groups.Index = -1;
        groups.Invalidate();
        bool colored = any && paint.Effect != KeyPaint.Cycle;
        colorRow.Enable(colored);
        colors.RefreshControls(paint.Color, colored);
        effectRow.Enable(any);
        effects.Enabled = any;
        effects.Index = any ? paint.Effect : -1;
        effects.Invalidate();
        remove.Enabled = any && keys != null && selected.Any(keys.ContainsKey);
        removeAll.Enabled = usable && keys != null;
        removeRow.Enable(removeAll.Enabled);
        picture.Fills = keys == null ? null : keys.ToDictionary(pair => pair.Key,
            pair => pair.Value.Effect == KeyPaint.Cycle ? 0xC060FF : pair.Value.Color);
        picture.PickedIds = new HashSet<int>(selected);
        picture.Invalidate();
    }

    void Catch(bool on)
    {
        EndCatch();
        if (!on) return;
        pressing.Checked = true;
        catcher = new KeyCatcher((key, extended) => page.BeginInvoke((Action)(() => KeyPressed(key, extended))));
        watchedForm = page.FindForm();
        if (watchedForm != null) watchedForm.Deactivate += WindowLeft;
    }

    void WindowLeft(object sender, EventArgs e) { EndCatch(); }

    // Also when the view or the window is left: no key types anything meanwhile.
    public void EndCatch()
    {
        if (catcher != null) { catcher.Finish(); catcher = null; }
        if (watchedForm != null) { watchedForm.Deactivate -= WindowLeft; watchedForm = null; }
        if (pressing.Checked) pressing.Checked = false;
    }

    internal void KeyPressed(Keys key, bool extended)
    {
        if (!pressing.Checked) return;
        int id = GameModeKeys.LightingIdOf(GameModeKeys.Pressed(key, extended));
        // Scan code 2B is another key on ISO keyboards, as in Echo.
        if (id == GameModeKeys.LightingId(0x31) && !Ids().Contains(id)) id = GameModeKeys.LightingId(0x32);
        if (!Ids().Contains(id)) return;
        if (!selected.Remove(id)) selected.Add(id);
        Refresh();
    }
}
