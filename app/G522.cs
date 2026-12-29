using System;
using System.Collections.Generic;
using System.Linq;

// The G522's light: one cluster running one of 0x0621's effects (docs/research/g522.md, from HeadsetControl, HeadsetLink and Solaar).
class G522Light
{
    // The headset's effect ids, but Off, which is Static in black.
    public const int Off = -1, Static = 0, Cycle = 1, Wave = 2, Breathe = 3, TwoColors = 4;
    public static readonly int[] Effects = { Off, Static, TwoColors, Breathe, Cycle, Wave };
    public static readonly string[] EffectNames = { "Off", "Static", "Two colors", "Breathe", "Cycle", "Wave" };
    public static readonly string[] DirectionNames = { "Horizontal", "Vertical", "Reverse horizontal", "Reverse vertical" };
    public const int MinPeriod = 1000, MaxPeriod = 20000, DefaultPeriod = 5000;

    public int Effect = Static, Color = 0xFFFFFF, SecondColor = 0x3080FF, Period = DefaultPeriod, Bright = 100, Saturation = 255, Direction;

    public bool HasColor { get { return Effect == Static || Effect == TwoColors || Effect == Breathe; } }
    public bool HasSpeed { get { return Effect == Breathe || Effect == Cycle || Effect == Wave; } }
    // Static has no level of its own.
    public bool HasBrightness { get { return Effect != Off && Effect != Static; } }

    public G522Light Clone() { return (G522Light)MemberwiseClone(); }

    // `<cluster 0> <effect BE16> <7 bytes>`, as fn 2 reads it and fn 3 takes it.
    public byte[] Encode()
    {
        var bytes = new byte[10];
        bytes[2] = (byte)Math.Max(0, Effect);
        if (HasColor) PutColor(bytes, 3, Color);
        if (Effect == TwoColors) PutColor(bytes, 6, SecondColor);
        if (HasBrightness) bytes[Effect == TwoColors ? 9 : Effect == Breathe ? 6 : 3] = (byte)Bright;
        if (HasSpeed)
        {
            int at = Effect == Breathe ? 7 : 4;
            bytes[at] = (byte)(Period >> 8); bytes[at + 1] = (byte)Period;
        }
        if (Effect == Cycle || Effect == Wave) bytes[6] = (byte)Saturation;
        if (Effect == Wave) bytes[7] = (byte)Direction;
        return bytes;
    }

    // Null for another cluster or an effect that can't be set (5, G HUB's custom).
    public static G522Light Decode(byte[] bytes)
    {
        if (bytes == null || bytes.Length < 10 || bytes[0] != 0 || bytes[1] != 0 || bytes[2] > TwoColors) return null;
        var light = new G522Light { Effect = bytes[2] };
        if (light.HasColor) light.Color = ColorFrom(bytes, 3);
        if (light.Effect == Static && light.Color == 0) return new G522Light { Effect = Off };
        if (light.Effect == TwoColors) light.SecondColor = ColorFrom(bytes, 6);
        if (light.HasBrightness) light.Bright = bytes[light.Effect == TwoColors ? 9 : light.Effect == Breathe ? 6 : 3];
        if (light.HasSpeed)
        {
            int at = light.Effect == Breathe ? 7 : 4;
            light.Period = bytes[at] << 8 | bytes[at + 1];
        }
        if (light.Effect == Cycle || light.Effect == Wave) light.Saturation = bytes[6];
        if (light.Effect == Wave) light.Direction = bytes[7];
        return light.Bright > 100 ? null : light;
    }

    static void PutColor(byte[] bytes, int at, int color)
    {
        bytes[at] = (byte)(color >> 16); bytes[at + 1] = (byte)(color >> 8); bytes[at + 2] = (byte)color;
    }

    static int ColorFrom(byte[] bytes, int at) { return bytes[at] << 16 | bytes[at + 1] << 8 | bytes[at + 2]; }

    // A preset keeps the headset's bytes, so it matches what reads back.
    public string ToText() { return string.Concat(Encode().Select(value => value.ToString("X2"))); }

    public static G522Light FromText(string text)
    {
        if (text.Length != 20 || !text.All(Uri.IsHexDigit)) return null;
        return Decode(Enumerable.Range(0, 10).Select(i => Convert.ToByte(text.Substring(2 * i, 2), 16)).ToArray());
    }

    public bool Same(G522Light other) { return other != null && Encode().SequenceEqual(other.Encode()); }

    // For HeadsetPicture, in the mice's effect ids; two colours show the first.
    public MouseLight Pictured()
    {
        byte effect = (byte)(Effect == Off ? 0x00 : Effect == Breathe ? 0x0A : Effect == Cycle ? 0x03 : Effect == Wave ? 0x04 : 0x01);
        return new MouseLight { Effect = effect, Color = Color, Period = Period, Bright = HasBrightness ? Bright : 100 };
    }
}

// The G522's equalizer (0x020D) and light (0x0621), which the PRO X 2 lacks (docs/research/g522.md).
static class G522Protocol
{
    const int Equalizer = 0x020D, Light = 0x0621;
    // Ten bands, each three numbers in ProX2Settings.Bands: hertz, Q in 32ths, and the gain, 120 flat and 20 a dB, −6 to +6 dB.
    public const int BandCount = 10, Fields = 3, GainAt = 2, FlatGain = 120, MostGain = 240, HalfDecibel = 10;
    const int DefaultQ = 22, MostHertz = 20000;

    static readonly int[] DefaultHertz = { 20, 50, 125, 250, 500, 1000, 2500, 5000, 10000, 20000 };
    // G HUB's presets, which move the frequencies and Q too (HeadsetControl).
    public static readonly string[] PresetNames = { "Flat", "Bass Boost", "Gaming", "Gaming FPS", "Media" };
    public static readonly int[][] Presets =
    {
        Bands(DefaultHertz, new double[10]),
        Bands(DefaultHertz, new[] { 3, 2.5, 1.75, 1, 0, 0, 0, 0, 0, 0 }, 3, 32),
        Bands(new[] { 20, 50, 250, 400, 800, 1500, 2500, 5000, 10000, 19000 }, new[] { 0, 0, 0.5, 0.5, 0.75, 1, 1.25, 1.5, 1.75, 2.75 }),
        Bands(new[] { 20, 50, 125, 400, 800, 1250, 2500, 5000, 10000, 19000 }, new[] { 0, 0, 0, -1, -1, 3.75, 4.5, 1.75, 1.5, 1.5 },
            5, 64, 6, 32),
        Bands(DefaultHertz, new[] { 4, 3, 2, -0.5, -0.5, 1, 2, 1.5, 0.5, -0.5 })
    };

    // otherQs: `<band>, <Q>` for the bands whose Q isn't the default.
    static int[] Bands(int[] hertz, double[] decibels, params int[] otherQs)
    {
        var bands = new int[Fields * BandCount];
        for (int i = 0; i < BandCount; i++)
        {
            bands[Fields * i] = hertz[i];
            bands[Fields * i + 1] = DefaultQ;
            bands[Fields * i + GainAt] = FlatGain + (int)Math.Round(20 * decibels[i]);
        }
        for (int i = 0; i < otherQs.Length; i += 2) bands[Fields * otherQs[i] + 1] = otherQs[i + 1];
        return bands;
    }

    static bool Valid(int[] bands)
    {
        return Enumerable.Range(0, BandCount).All(i => bands[Fields * i] >= 20 && bands[Fields * i] <= MostHertz
            && bands[Fields * i + 1] >= 1 && bands[Fields * i + 1] <= 0xFF && bands[Fields * i + GainAt] <= MostGain);
    }

    // As a preset keeps them, separated by spaces; null when they aren't ten valid bands.
    public static int[] BandsFrom(string text)
    {
        var bands = Centurion.GainsFrom(text, 0, MostHertz, Fields * BandCount);
        return bands == null || !Valid(bands) ? null : bands;
    }

    public static void Read(Hidpp hidpp, ProX2State state)
    {
        // fn 0: the gain's limits at bytes 2 and 3 and its steps at 4 and 5, −6 to +6 dB in 241, which the bands' numbers count on.
        var info = Centurion.Read(hidpp, Equalizer, 0);
        // fn 1 `<playback 0> <slot 0>`: the 0, then `<hertz BE16> <Q> <gain BE16>` a band. The headset takes only slot 0.
        var reply = info != null && info[2] == 0xFA && info[3] == 0x06 && (info[4] << 8 | info[5]) == MostGain + 1
            ? Centurion.Read(hidpp, Equalizer, 1, 0x00, 0x00) : null;
        if (reply != null && reply.Length >= 1 + 5 * BandCount)
        {
            var bands = new int[Fields * BandCount];
            for (int i = 0; i < BandCount; i++)
            {
                int at = 1 + 5 * i;
                bands[Fields * i] = reply[at] << 8 | reply[at + 1];
                bands[Fields * i + 1] = reply[at + 2];
                bands[Fields * i + GainAt] = reply[at + 3] << 8 | reply[at + 4];
            }
            if (Valid(bands)) state.Set.Bands = bands;
        }
        reply = Centurion.Read(hidpp, Light, 2, 0x00);
        state.HasLight = reply != null;
        state.Set.Light = G522Light.Decode(reply);
    }

    // fn 2 `<playback 0> <slot 0> 00` and the bands.
    public static void SetEqualizer(Hidpp hidpp, int[] bands)
    {
        var parameters = new List<byte> { 0x00, 0x00, 0x00 };
        for (int i = 0; i < BandCount; i++)
        {
            int hertz = bands[Fields * i], gain = bands[Fields * i + GainAt];
            parameters.AddRange(new[] { (byte)(hertz >> 8), (byte)hertz, (byte)bands[Fields * i + 1], (byte)(gain >> 8), (byte)gain });
        }
        hidpp.Call(hidpp.FeatureIndex(Equalizer), 2, parameters.ToArray());
    }

    public static void SetLight(Hidpp hidpp, G522Light light) { hidpp.Call(hidpp.FeatureIndex(Light), 3, light.Encode()); }
}
