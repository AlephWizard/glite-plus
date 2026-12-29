using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

// Logitech's wheels, pedals and shifters by USB id (docs/research/wheels-and-other.md): listed outside the HID++ scan, which waits
// seconds for a direct drive wheel that answers on a collection it doesn't read (docs/research/rs50.md). The G29 and the RS50 have their own screens.
static class RacingGear
{
    public static readonly Dictionary<string, string[]> Names = new Dictionary<string, string[]>
    {
        { "C24F", new[] { "G29 Driving Force", "wheel" } },
        { "C260", new[] { "G29 Driving Force", "wheel" } },
        // Older wheels start as a Driving Force too: FoundDevice.IsG29InOtherMode tells the G29 by its version.
        { "C294", new[] { "Driving Force", "wheel" } },
        { "C276", new[] { "RS50 Racing Wheel", "wheel" } },
        { "C275", new[] { "RS50 Racing Wheel", "wheel" } },
        { "C272", new[] { "G PRO Racing Wheel", "wheel" } },
        { "C268", new[] { "G PRO Racing Wheel", "wheel" } },
        { "C269", new[] { "G PRO Racing Wheel", "wheel" } },
        { "C266", new[] { "G923 (PlayStation)", "wheel" } },
        { "C267", new[] { "G923 (PlayStation)", "wheel" } },
        { "C26E", new[] { "G923 (Xbox)", "wheel" } },
        { "C26D", new[] { "G923 (Xbox)", "wheel" } },
        { "C262", new[] { "G920 Driving Force", "wheel" } },
        { "C261", new[] { "G920 Driving Force", "wheel" } },
        { "C29B", new[] { "G27 Racing Wheel", "wheel" } },
        { "C299", new[] { "G25 Racing Wheel", "wheel" } },
        { "C29A", new[] { "Driving Force GT", "wheel" } },
        { "C298", new[] { "Driving Force Pro", "wheel" } },
        { "C295", new[] { "MOMO Racing", "wheel" } },
        { "CA03", new[] { "MOMO Racing", "wheel" } },
        { "C29C", new[] { "Speed Force Wireless", "wheel" } },
        { "C291", new[] { "WingMan Formula Force", "wheel" } },
        { "C293", new[] { "WingMan Formula Force GP", "wheel" } },
        { "C20E", new[] { "WingMan Formula GP", "wheel" } },
        { "C26A", new[] { "G PRO Racing Pedals", "pedals" } },
        { "C277", new[] { "RS Pedals", "pedals" } },
        { "C26B", new[] { "RS H-Shifter", "shifter" } },
        { "C278", new[] { "RS Shifter & Handbrake", "shifter" } },
        { "C273", new[] { "Racing Adapter", "device" } },
    };

    public static readonly string Ids = string.Join("|", Names.Keys);

    // The same devices updating their firmware (G HUB's device files): nothing is sent to them.
    public const string FirmwareIds = "AAB8|AAB9|AAF1|AAFF|AAEC|AAED|AB23|AB2B|AB2C|AB2D";

    // In a PlayStation mode: a controller's feature reports can hold its identity, so the report leaves out what they hold.
    public const string PlayStationIds = "C260|C267|C269";

    // The motor's force stream on the direct drive wheels: never opened to write.
    public const int ForcePage = 0xFFFD;

    // A direct drive wheel can call itself a G PRO; its USB product name says which it is (docs/research/rs50.md).
    public static string Name(string pid, IEnumerable<string> products)
    {
        return products.Any(product => product != null && product.IndexOf("RS50", StringComparison.OrdinalIgnoreCase) >= 0)
            ? Names["C276"][0] : Names[pid][0];
    }

    // A device's HID++ collections: where 20-byte requests go, and the one with 64-byte answers (a direct drive wheel's), null without.
    public class Collections { public int Page; public string Requests, Answers; }

    public static List<Collections> HidppCollections(string pid)
    {
        var vendor = Devices.PlainIds(pid).Select(Devices.PathOf).Select(path =>
        {
            int page, outputLength;
            Devices.ReadHidCaps(path, out page, out outputLength);
            return new { path, page, outputLength };
        }).Where(collection => collection.page >= 0xFF00 && collection.page != ForcePage).ToList();
        return vendor.Where(collection => collection.outputLength == 20).Select(requests => new Collections
        {
            Page = requests.page, Requests = requests.path,
            Answers = vendor.Where(collection => collection.page == requests.page && collection.outputLength == 64)
                .Select(collection => collection.path).FirstOrDefault()
        }).ToList();
    }
}

// HID++ 2.0 with a wheel. The direct drive ones answer a 20-byte request with 64 bytes, on a collection of their own.
class RacingHidpp : Hidpp
{
    const int LongLength = 20, VeryLongLength = 64;
    readonly byte deviceIndex;
    readonly string longPath, veryLongPath;
    readonly FileStream longStream, veryLongStream;
    readonly byte[] longBuffer = new byte[LongLength], veryLongBuffer = new byte[VeryLongLength];
    Task<int> longRead, veryLongRead;
    int calls;
    // Software ids 2 to 5, or 6 to 9 for the report: every open handle gets every answer, and one to the other's call would be taken.
    public int FirstId = 2;
    public int Timeout = 3000;

    // veryLongPath is null for a wheel without that collection.
    public RacingHidpp(string longPath, string veryLongPath, byte index) : base(false)
    {
        deviceIndex = index;
        this.longPath = longPath;
        this.veryLongPath = veryLongPath;
        longStream = Open(longPath);
        if (veryLongPath == null) return;
        try { veryLongStream = Open(veryLongPath); }
        catch (IOException) { longStream.Dispose(); throw; }
    }

    // For a simulated wheel.
    protected RacingHidpp() : base(false) { }

    // The wheel itself, on the collections it has now.
    public static RacingHidpp Open(FoundDevice found)
    {
        var collections = RacingGear.HidppCollections(Regex.Match(found.Path, "PID_([0-9A-F]{4})", RegexOptions.IgnoreCase).Groups[1].Value)
            .FirstOrDefault();
        if (collections == null) throw new IOException("The wheel's settings can't be reached. Is it plugged in, in PC mode?");
        return new RacingHidpp(collections.Requests, collections.Answers, 0xFF);
    }

    // A device behind the wheel, by its port. The caller disposes it.
    public virtual Hidpp Behind(byte index) { return new RacingHidpp(longPath, veryLongPath, index) { DeviceLabel = DeviceLabel }; }

    static FileStream Open(string path)
    {
        var handle = Devices.Open(path);
        if (handle.IsInvalid) throw new IOException("Can't open the device (error " + Marshal.GetLastWin32Error() + ")");
        return new FileStream(handle, FileAccess.ReadWrite, 1, true);
    }

    public override void Dispose()
    {
        longStream.Dispose();
        if (veryLongStream != null) veryLongStream.Dispose();
    }

    protected override byte[] Send(byte featureIndex, int fn, byte[] parameters)
    {
        // Software ids 2 to 9: G HUB's are A to F, and an RS50 turned by itself when a program's overlapped them (forza-drift-dash).
        byte call = (byte)(fn << 4 | FirstId + calls++ % 4);
        var message = new byte[LongLength];
        message[0] = 0x11; message[1] = deviceIndex; message[2] = featureIndex; message[3] = call;
        Array.Copy(parameters, 0, message, 4, parameters.Length);
        longStream.Write(message, 0, message.Length);
        var deadline = DateTime.UtcNow.AddMilliseconds(Timeout);
        while (true)
        {
            var reply = Read(deadline);
            if (reply == null) throw new TimeoutException("The device didn't answer. Is it on?");
            var answer = Answer(reply, deviceIndex, featureIndex, call);
            if (answer != null) return answer;
        }
    }

    // What a message answers to a call, 16 bytes or more: null when it isn't its reply.
    public static byte[] Answer(byte[] reply, byte index, byte featureIndex, byte call)
    {
        if (reply[1] != index) return null;
        if (reply[2] == 0xFF && reply[3] == featureIndex && reply[4] == call)
            throw new HidppError(reply[5], string.Format("HID++ error 0x{0:x2} (feature {1}, fn {2})", reply[5], featureIndex, call >> 4));
        if (reply[2] != featureIndex || reply[3] != call) return null;
        int length = reply.Length;
        while (length > LongLength && reply[length - 1] == 0) length--;
        return reply.Skip(4).Take(length - 4).ToArray();
    }

    byte[] Read(DateTime deadline)
    {
        if (longRead == null) longRead = longStream.ReadAsync(longBuffer, 0, LongLength);
        if (veryLongStream != null && veryLongRead == null) veryLongRead = veryLongStream.ReadAsync(veryLongBuffer, 0, VeryLongLength);
        int milliseconds = (int)(deadline - DateTime.UtcNow).TotalMilliseconds;
        if (milliseconds <= 0) return null;
        var reads = veryLongRead == null ? new Task[] { longRead } : new Task[] { longRead, veryLongRead };
        int which = Task.WaitAny(reads, milliseconds);
        if (which < 0) return null;
        CheckRead(reads[which]);
        if (which == 0) { longRead = null; return (byte[])longBuffer.Clone(); }
        veryLongRead = null;
        return (byte[])veryLongBuffer.Clone();
    }
}

// What came in from a joystick G-Lite has no layout for: each byte's ends and the buttons in the order first pressed, by the number
// Windows gives them. With the report's fields, that says where everything is.
class InputRecord
{
    class Kind { public byte[] Lowest, Highest, Last; }
    readonly SortedDictionary<byte, Kind> kinds = new SortedDictionary<byte, Kind>();
    readonly List<int> pressed = new List<int>();

    public void Add(byte[] report, IEnumerable<int> buttons)
    {
        lock (pressed)
        {
            Kind kind;
            if (!kinds.TryGetValue(report[0], out kind) || kind.Last.Length != report.Length)
                kinds[report[0]] = kind = new Kind { Lowest = (byte[])report.Clone(), Highest = (byte[])report.Clone() };
            kind.Last = report;
            for (int i = 0; i < report.Length; i++)
            {
                kind.Lowest[i] = Math.Min(kind.Lowest[i], report[i]);
                kind.Highest[i] = Math.Max(kind.Highest[i], report[i]);
            }
            foreach (int button in buttons) if (!pressed.Contains(button)) pressed.Add(button);
        }
    }

    public string Report()
    {
        Func<byte[], string> hex = bytes => BitConverter.ToString(bytes).Replace("-", " ") + "\r\n";
        lock (pressed)
            return kinds.Count == 0 ? "nothing received\r\n"
                : string.Concat(kinds.Values.Select(kind => "last=" + hex(kind.Last) + "lowest=" + hex(kind.Lowest) + "highest=" + hex(kind.Highest)))
                    + "buttons, in the order pressed: " + string.Join(" ", pressed.Select(button => button.ToString()).DefaultIfEmpty("none")) + "\r\n";
    }
}

// Reads a joystick's input reports into a record until it's disposed or the device goes away. Only reads.
class InputRecorder : IDisposable
{
    [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle handle, out IntPtr data);
    [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr data);
    [DllImport("hid.dll")]
    static extern int HidP_GetUsages(int type, ushort usagePage, ushort linkCollection, ushort[] usages, ref int length, IntPtr data,
        byte[] report, int reportLength);

    const int Success = 0x00110000, ButtonPage = 9, MostButtons = 128;
    readonly FileStream stream;
    readonly InputRecord record;
    volatile bool done;
    public readonly string Path;
    // It stopped by itself, as at an unplug.
    public volatile bool Ended;

    public InputRecorder(string path, InputRecord record)
    {
        Path = path;
        this.record = record;
        var handle = Devices.Open(path);
        if (handle.IsInvalid) throw new IOException("Can't listen to the device (error " + Marshal.GetLastWin32Error() + ")");
        int length = Hidpp.InputLength(handle);
        IntPtr data;
        if (!HidD_GetPreparsedData(handle, out data)) data = IntPtr.Zero;
        // One report a read, as WheelListener.
        stream = new FileStream(handle, FileAccess.ReadWrite, 1, true);
        Listen(length, data);
    }

    async void Listen(int length, IntPtr data)
    {
        var buffer = new byte[length];
        byte[] before = null;
        try
        {
            while (!done)
            {
                int read = await stream.ReadAsync(buffer, 0, length).ConfigureAwait(false);
                if (read <= 0) break;
                // A wheel can send a thousand reports a second, many the same.
                if (before != null && before.Length == read && before.SequenceEqual(buffer.Take(read))) continue;
                before = buffer.Take(read).ToArray();
                record.Add(before, Buttons(before, data));
            }
        }
        // Disposed or unplugged: what was recorded stays. An exception leaving an async void would end G-Lite.
        catch (Exception ex) { if (!done) Log.Add("Wheel", "error", "stopped listening: " + ex.Message); }
        Ended = true;
        if (data != IntPtr.Zero) HidD_FreePreparsedData(data);
    }

    static IEnumerable<int> Buttons(byte[] report, IntPtr data)
    {
        var usages = new ushort[MostButtons];
        int count = usages.Length;
        return data != IntPtr.Zero && HidP_GetUsages(0, ButtonPage, 0, usages, ref count, data, report, report.Length) == Success
            ? usages.Take(count).Select(usage => (int)usage) : new int[0];
    }

    public void Dispose() { done = true; stream.Dispose(); }
}
