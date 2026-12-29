using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

// The PRO X 2 LIGHTSPEED and the G522, through their dongle (ProX2Protocol over ProX2Dongle): sidetone, the G522's
// lighting, Turn off after and the equalizer, five bands or the G522's ten, in the PRO X Wireless's order (HeadsetPage).
class ProX2Page : CenturionPage<ProX2Settings, ProX2State>
{
    int[] sleepMinutes = ProX2Protocol.SleepMinutes;
    readonly RoundedBox sound, lighting, power, equalizer;
    readonly RowText sideText, effectText, colorText, brightText, speedText, sleepText;
    readonly int secondColorRow, directionRow;
    readonly ColorRow colors, secondColors;
    readonly Slider bright, speed;
    readonly Label brightValue, speedValue;
    readonly Slider sidetone;
    readonly Label sideValue;
    readonly SidetoneTest sidetoneTest;
    readonly Dropdown effects, directions, sleep, equalizerPreset;
    // A slider is −12 to +12 either way: dB on the PRO X 2, half dB on the G522.
    readonly int bandCount;
    readonly RowText[] bandTexts;
    readonly Slider[] bandSliders;
    readonly Label[] bandValues;

    public ProX2Page(FoundDevice found, Hidpp fake)
        : base(found, fake, "The headset didn't answer. Is it on?", "Reading the headset…")
    {
        bandCount = found.IsG522 ? G522Protocol.BandCount : ProX2Protocol.BandCount;
        bandTexts = new RowText[bandCount];
        bandSliders = new Slider[bandCount];
        bandValues = new Label[bandCount];

        Label heading;
        sound = rows.Section("Sound", out heading);
        int sideRow = rows.Row(sound);
        sideText = Rows.Row(sound, sideRow, "Sidetone", "");
        sidetone = Rows.Slider(sound, sideRow, "Sidetone", out sideValue);
        sidetone.Step = 1;
        sidetone.Changed += (s, e) => { current.Sidetone = sidetone.Value; Changed(false); };
        sidetoneTest = new SidetoneTest(rows, sound, found.ShortName, (text, warn) => ShowStatus(text, warn), ClearStatus);

        lighting = rows.Section("Lighting", out heading);
        int effectRow = rows.Row(lighting);
        effectText = Rows.Row(lighting, effectRow, "Effect", "");
        effects = Rows.Dropdown(lighting, effectRow, "Effect");
        effects.Items.AddRange(G522Light.EffectNames);
        effects.Picked += index =>
        {
            if (EditLight(edited =>
            {
                edited.Effect = G522Light.Effects[index];
                if (edited.Period < G522Light.MinPeriod || edited.Period > G522Light.MaxPeriod) edited.Period = G522Light.DefaultPeriod;
            })) Changed(true);
        };
        int colorRow = rows.Row(lighting);
        colorText = Rows.Row(lighting, colorRow, "Color", "");
        colors = new ColorRow(lighting, Rows.Width - Rows.Inset - ColorRow.Widest, colorRow + (Ui.RowHeight - ColorRow.Size) / 2, true);
        colors.Picked += color => { if (EditLight(edited => edited.Color = color)) Changed(true); };
        secondColorRow = rows.Row(lighting);
        Rows.Row(lighting, secondColorRow, "Second color", "");
        secondColors = new ColorRow(lighting, Rows.Width - Rows.Inset - ColorRow.Widest,
            secondColorRow + (Ui.RowHeight - ColorRow.Size) / 2, true, "second color");
        secondColors.Picked += color => { if (EditLight(edited => edited.SecondColor = color)) Changed(true); };
        // Sent once let go: whether each write goes into the headset's memory isn't known.
        bright = AddBand(lighting, "Brightness", 100, value => EditLight(edited => edited.Bright = Math.Max(1, value)),
            out brightText, out brightValue);
        brightText.Title.Text = "Brightness";
        speed = AddBand(lighting, "Speed", 100,
            value => EditLight(edited => edited.Period = SpeedScale.Period(value, G522Light.MinPeriod, G522Light.MaxPeriod)),
            out speedText, out speedValue);
        speedText.Title.Text = "Speed";
        directionRow = rows.Row(lighting);
        Rows.Row(lighting, directionRow, "Direction", "");
        directions = Rows.Dropdown(lighting, directionRow, "Direction");
        directions.Items.AddRange(G522Light.DirectionNames);
        directions.Picked += index => { if (EditLight(edited => edited.Direction = index)) Changed(true); };

        power = rows.Section("Power", out heading);
        int sleepRow = rows.Row(power);
        sleepText = Rows.Row(power, sleepRow, "Turn off after", "");
        sleep = Rows.Dropdown(power, sleepRow, "Turn off after");
        sleep.Picked += index => { current.SleepMinutes = sleepMinutes[index]; Changed(true); };

        equalizer = rows.Section("Equalizer", out heading);
        int presetRow = rows.Row(equalizer);
        Rows.Row(equalizer, presetRow, "Preset", "");
        equalizerPreset = Rows.Dropdown(equalizer, presetRow, "Equalizer preset");
        equalizerPreset.Picked += index =>
        {
            var presets = current.Bands != null ? G522Protocol.Presets : ProX2Protocol.Presets;
            if (index < 0 || index >= presets.Length || current.Bands == null && current.Gains == null) return;
            if (current.Bands != null) current.Bands = (int[])presets[index].Clone();
            else current.Gains = (int[])presets[index].Clone();
            Changed(true);
        };
        for (int i = 0; i < bandCount; i++)
        {
            int band = i;
            bandSliders[i] = AddBand(equalizer, "Band " + (i + 1), 2 * ProX2Protocol.MostGain, value =>
            {
                int step = value - ProX2Protocol.MostGain;
                if (current.Bands != null)
                    current.Bands[G522Protocol.Fields * band + G522Protocol.GainAt] = G522Protocol.FlatGain + step * G522Protocol.HalfDecibel;
                else if (current.Gains != null) current.Gains[band] = step;
                else return false;
                return true;
            }, out bandTexts[i], out bandValues[i]);
        }

        RefreshControls();
    }

    // Changes the light shown, or Static white when the headset's isn't known; false when there's none to change.
    bool EditLight(Action<G522Light> change)
    {
        if (loading || state == null || !state.HasLight) return false;
        var edited = current.Light == null ? new G522Light() : current.Light.Clone();
        change(edited);
        current.Light = edited;
        return true;
    }

    public override void Hidden() { sidetoneTest.Stop(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) sidetoneTest.Dispose();
        base.Dispose(disposing);
    }

    protected override void ClearStatus()
    {
        if (sidetoneTest != null && sidetoneTest.Running) return;
        base.ClearStatus();
    }

    protected override ProX2State ReadDevice(Hidpp hidpp) { return ProX2Protocol.Read(hidpp); }

    protected override ProX2Settings SettingsOf(ProX2State read) { return read.Set; }

    protected override void WriteDevice(Hidpp hidpp, ProX2State deviceState, ProX2Settings want, ProX2Settings last)
    {
        ProX2Protocol.Write(hidpp, deviceState, want, last);
    }

    protected override void KeepHeld(ProX2Settings want)
    {
        var last = sent.Clone();
        if (bandSliders.Any(slider => slider.Dragging)) { want.Gains = last.Gains; want.Bands = last.Bands; }
        if (bright.Dragging || speed.Dragging) want.Light = last.Light;
    }

    // A light the headset didn't name can't be set again: what's shown stays.
    protected override void Revert()
    {
        if (stored != null && stored.Light == null && current.Light != null) stored.Light = current.Light.Clone();
        base.Revert();
    }

    // A preset saved while the bands or the light weren't known matches any.
    protected override bool Matches(string text)
    {
        var preset = ProX2Settings.FromText(text);
        if (preset == null) return false;
        var shown = current.Clone();
        if (preset.Bands == null) shown.Bands = null;
        if (preset.Light == null) shown.Light = null;
        return shown.ToText() == text;
    }

    protected override bool Unanswered
    {
        get
        {
            return current.Sidetone < 0 && current.SleepMinutes < 0 && current.Gains == null && current.Bands == null && !state.HasLight;
        }
    }

    static string GainText(double gain)
    {
        return (gain > 0 ? "+" : "") + gain.ToString("0.##", CultureInfo.InvariantCulture) + " dB";
    }

    // A preset sets only what the headset answered for.
    protected override void ApplyPreset(string text)
    {
        var preset = ProX2Settings.FromText(text);
        if (preset == null || state == null) return;
        var next = current.Clone();
        if (next.Sidetone >= 0 && preset.Sidetone >= 0) next.Sidetone = Math.Min(state.SidetoneLevels - 1, preset.Sidetone);
        if (next.SleepMinutes >= 0 && preset.SleepMinutes >= 0) next.SleepMinutes = Math.Min(255, preset.SleepMinutes);
        if (next.Gains != null && preset.Gains != null) next.Gains = (int[])preset.Gains.Clone();
        if (next.Bands != null && preset.Bands != null) next.Bands = (int[])preset.Bands.Clone();
        if (state.HasLight && preset.Light != null) next.Light = preset.Light.Clone();
        current = next;
        Changed(true);
    }

    protected override void RefreshControls()
    {
        loading = true;
        bool ready = state != null;
        bool hasSide = ready && current.Sidetone >= 0, hasSleep = ready && current.SleepMinutes >= 0,
            hasEqualizer = ready && (current.Bands != null || state.Frequencies != null && current.Gains != null),
            hasLight = ready && state.HasLight;
        // Before the headset is read every row shows but the equalizer's and the lights'; then only those it answered for.
        rows.ShowSection(sound, !ready || hasSide);
        rows.ShowSection(lighting, hasLight);
        rows.ShowRow(lighting, secondColorRow, hasLight && current.Light != null && current.Light.Effect == G522Light.TwoColors);
        rows.ShowRow(lighting, directionRow, hasLight && current.Light != null && current.Light.Effect == G522Light.Wave);
        rows.ShowSection(power, !ready || hasSleep);
        rows.ShowSection(equalizer, hasEqualizer);
        FitBody(rows.Place(Scaled, true));

        sideText.Enable(hasSide);
        sidetone.Enabled = hasSide;
        int most = ready ? state.SidetoneLevels - 1 : 100;
        sidetone.Max = most;
        if (hasSide && !sidetone.Dragging) sidetone.Value = current.Sidetone;
        sideValue.Text = !hasSide ? "" : current.Sidetone == 0 ? "Off" : (current.Sidetone * 100 / most) + "%";
        sidetone.Invalidate();
        sidetoneTest.Enable(hasSide);

        if (hasEqualizer)
        {
            var bands = current.Bands;
            if (bands != null) FillPresets(equalizerPreset, G522Protocol.PresetNames, G522Protocol.Presets, bands);
            else FillPresets(equalizerPreset, ProX2Protocol.PresetNames, ProX2Protocol.Presets, current.Gains);
            for (int i = 0; i < bandCount; i++)
            {
                int hertz = bands != null ? bands[G522Protocol.Fields * i] : state.Frequencies[i];
                double step = bands == null ? current.Gains[i]
                    : (bands[G522Protocol.Fields * i + G522Protocol.GainAt] - G522Protocol.FlatGain) / (double)G522Protocol.HalfDecibel;
                var frequency = HeadsetPage.FrequencyText(hertz);
                bandTexts[i].Title.Text = frequency;
                bandTexts[i].Hint.Text = HeadsetPage.RangeText(hertz);
                bandSliders[i].AccessibleName = frequency;
                if (!bandSliders[i].Dragging) bandSliders[i].Value = (int)Math.Round(step) + ProX2Protocol.MostGain;
                bandValues[i].Text = GainText(bands == null ? step : step / 2);
                bandSliders[i].Invalidate();
            }
        }

        sleepMinutes = FillSleep(sleep, ProX2Protocol.SleepMinutes, current.SleepMinutes, hasSleep);
        sleepText.Enable(hasSleep);
        if (hasLight) RefreshLight(current.Light);
        picture.HasLights = hasLight;
        picture.Light = hasLight && current.Light != null ? current.Light.Pictured() : null;
        picture.Invalidate();
        loading = false;
    }

    // light: null while the headset runs one it can't be set to.
    void RefreshLight(G522Light light)
    {
        bool known = light != null, hasColor = known && light.HasColor, hasBrightness = known && light.HasBrightness,
            hasSpeed = known && light.HasSpeed;
        effects.Index = known ? Array.IndexOf(G522Light.Effects, light.Effect) : -1;
        effects.Invalidate();
        effectText.Hint.Text = known ? "" : "The headset's own lighting, until you pick one";
        colorText.Enable(hasColor);
        colors.RefreshControls(known ? light.Color : 0xFFFFFF, hasColor);
        secondColors.RefreshControls(known ? light.SecondColor : 0xFFFFFF, known);
        brightText.Enable(hasBrightness);
        bright.Enabled = hasBrightness;
        if (!bright.Dragging) bright.Value = hasBrightness ? light.Bright : 100;
        brightValue.Text = hasBrightness ? light.Bright + "%" : "";
        bright.Invalidate();
        speedText.Enable(hasSpeed);
        speed.Enabled = hasSpeed;
        if (hasSpeed && !speed.Dragging)
            speed.Value = Math.Max(0, Math.Min(100, SpeedScale.Percent(light.Period, G522Light.MinPeriod, G522Light.MaxPeriod)));
        speedValue.Text = hasSpeed ? speed.Value + "%" : "";
        speed.Invalidate();
        directions.Index = known && light.Direction < G522Light.DirectionNames.Length ? light.Direction : -1;
        directions.Invalidate();
    }
}
