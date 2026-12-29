using System;
using System.Collections.Generic;
using System.Linq;

// The PRO X 2 LIGHTSPEED's dongle (0AF7) and the G522's (0B18): Centurion on their FFA0 collection, reports of 64 bytes, `<prefix>
// <length> <flags> <payload>` (docs/research/prox2.md, docs/research/g522.md). The headset sits behind the dongle's bridge (0x0003):
// Hidpp's calls and feature lookups go to the headset through it, DongleCall to the dongle itself.
class ProX2Dongle : CenturionDevice
{
    // Report 51 on the PRO X 2; on the G522 report 50 and the dongle's address, 23 on every one seen (HeadsetControl, HeadsetLink).
    public static readonly byte[] Unaddressed = { 0x51 }, Addressed = { 0x50, 0x23 };
    protected readonly byte[] Prefix;
    // A sub-message's bytes in the first frame, after the bridge's four, then in each next one; at most 12 bits of length.
    const int FirstPart = 56, NextPart = 60, MostMessage = 0x0FFF;
    byte bridge;

    protected ProX2Dongle(byte[] framePrefix) { Prefix = framePrefix; }

    public ProX2Dongle(string path, bool probe = false) : base(path, probe, "the headset's dongle")
    {
        Prefix = FoundDevice.IsG522Path(path) ? Addressed : Unaddressed;
    }

    public bool IsG522 { get { return Prefix.Length > 1; } }

    public static byte[] Frame(byte[] prefix, byte flags, IList<byte> payload)
    {
        var frame = new byte[ReportLength];
        prefix.CopyTo(frame, 0);
        frame[prefix.Length] = (byte)(payload.Count + 1); frame[prefix.Length + 1] = flags;
        payload.CopyTo(frame, prefix.Length + 2);
        return frame;
    }

    // A call to the headset: the bridge's fn 1 `<sub-device 0, length high> <length low>` and the sub-message `00 <feature index>
    // <fn/swid> <parameters>`.
    public static List<byte[]> BridgeFrames(byte[] prefix, byte bridgeIndex, byte softwareId, byte featureIndex, int fn, byte[] parameters)
    {
        var message = new List<byte> { 0x00, featureIndex, (byte)(fn << 4 | softwareId) };
        message.AddRange(parameters);
        return Parts(prefix, bridgeIndex, (byte)(0x10 | softwareId), message);
    }

    // A sub-message in as many frames as it takes, each flagged `<part> << 1 | <more follow>`. The headset's replies come the same way.
    protected static List<byte[]> Parts(byte[] prefix, byte bridgeIndex, byte bridgeTag, List<byte> message)
    {
        if (message.Count > MostMessage) throw new ArgumentException("Too long for the headset's bridge");
        var frames = new List<byte[]>();
        int offset = 0;
        for (int part = 0; offset < message.Count; part++)
        {
            int size = Math.Min(part == 0 ? FirstPart : NextPart, message.Count - offset);
            var payload = part == 0
                ? new List<byte> { bridgeIndex, bridgeTag, (byte)(message.Count >> 8 & 0x0F), (byte)message.Count }
                : new List<byte>();
            payload.AddRange(message.GetRange(offset, size));
            offset += size;
            frames.Add(Frame(prefix, (byte)(part << 1 | (offset < message.Count ? 1 : 0)), payload));
        }
        return frames;
    }

    // The next frame that is this part of a message, from its flags on; null once the deadline passes. The parts of messages nobody
    // here asked for are skipped.
    byte[] ReadPart(int part, DateTime deadline)
    {
        while (true)
        {
            var frame = ReadFrame(deadline);
            if (frame == null) return null;
            if (frame.Take(Prefix.Length).SequenceEqual(Prefix) && frame[Prefix.Length + 1] >> 1 == part)
                return frame.Skip(Prefix.Length + 1).ToArray();
        }
    }

    // What follows the first part of a reply that takes several (the G522's feature list takes three), each up to its share of length.
    byte[] Joined(byte[] first, int length, DateTime deadline)
    {
        var message = first.Skip(5).Take(FirstPart).ToList();
        for (int part = 1; message.Count < length; part++)
        {
            var next = ReadPart(part, deadline);
            if (next == null) throw new TimeoutException("The headset's answer stopped halfway");
            message.AddRange(next.Skip(1).Take(Math.Min(NextPart, length - message.Count)));
        }
        return message.ToArray();
    }

    // A call to the dongle itself (its root, FeatureSet, the bridge), answered `<feature index> <fn/swid> <reply>`.
    public byte[] DongleCall(byte featureIndex, int fn, params byte[] parameters)
    {
        byte tag = (byte)(fn << 4 | NextSoftwareId());
        WriteFrame(Frame(Prefix, 0, new[] { featureIndex, tag }.Concat(parameters).ToList()));
        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (true)
        {
            var reply = ReadPart(0, deadline);
            if (reply == null) throw new TimeoutException("The headset's dongle didn't answer. Is it plugged in?");
            if (reply[1] == 0xFF && reply[2] == featureIndex && reply[3] == tag)
                throw new HidppError(reply[4], string.Format("Centurion error 0x{0:x2} (dongle feature {1}, fn {2})", reply[4], featureIndex, fn));
            if (reply[1] == featureIndex && reply[2] == tag) return reply.Skip(3).ToArray();
        }
    }

    byte Bridge()
    {
        if (bridge == 0)
        {
            var reply = DongleCall(0, 0, 0x00, 0x03);
            if (reply[0] == 0) throw new NotSupportedException("The dongle has no bridge to the headset");
            bridge = reply[0];
        }
        return bridge;
    }

    // The bridge's fn 0: bytes 2 and 3 count the headsets connected, `03 E8 00 01 01` while it's on (HeadsetControl).
    public byte[] BridgeStatus() { return DongleCall(Bridge(), 0); }

    public bool HeadsetConnected()
    {
        var reply = BridgeStatus();
        return reply[2] != 0 || reply[3] != 0;
    }

    protected override void Write(byte featureIndex, int fn, byte[] parameters)
    {
        foreach (var frame in BridgeFrames(Prefix, Bridge(), NextSoftwareId(), featureIndex, fn, parameters)) WriteFrame(frame);
    }

    protected override byte[] Send(byte featureIndex, int fn, byte[] parameters)
    {
        byte bridgeIndex = Bridge(), softwareId = NextSoftwareId();
        byte bridgeTag = (byte)(0x10 | softwareId), tag = (byte)(fn << 4 | softwareId);
        foreach (var frame in BridgeFrames(Prefix, bridgeIndex, softwareId, featureIndex, fn, parameters)) WriteFrame(frame);
        bool lookup = featureIndex == 0 && fn == 0;
        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (true)
        {
            var reply = ReadPart(0, deadline);
            if (reply == null) throw new TimeoutException("The headset didn't answer. Is it on?");
            // The dongle refuses the bridge call while the headset is off. Its `<bridge> 00 00 00` event (turned off) isn't taken: one
            // left in the handle's buffer may be older than the headset turning on again.
            if (reply[1] == 0xFF && reply[2] == bridgeIndex && reply[3] == bridgeTag)
                throw new TimeoutException("The headset didn't answer. Is it on?");
            // The acknowledgement (`<bridge> <1 << 4 | swid>`) is skipped; the answer is the bridge's event, software id 0.
            if (reply[1] != bridgeIndex || reply[2] != 0x10 || reply[5] != 0x00) continue;
            if (reply[6] == 0xFF && reply[7] == featureIndex && reply[8] == tag)
                return Refused(lookup, reply[9], featureIndex, fn, reply.Length - 8);
            if (reply[6] != featureIndex || reply[7] != tag) continue;
            return (reply[0] & 1) == 0 ? reply.Skip(8).ToArray()
                : Joined(reply, (reply[3] & 0x0F) << 8 | reply[4], deadline).Skip(3).ToArray();
        }
    }
}
