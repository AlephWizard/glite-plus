using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Windows' own calibration of a wheel's axes, the one joy.cpl sets, through DirectInput (DIPROP_CALIBRATION; docs/research/g29.md).
// Windows keeps it, and applies it in games that read the wheel with DirectInput.
class WindowsCalibration
{
    [DllImport("dinput8.dll")]
    static extern int DirectInput8Create(IntPtr instance, int version, ref Guid interfaceId, out IDirectInput8 directInput, IntPtr outer);
    [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string name);

    delegate int EnumerateCallback(IntPtr instance, IntPtr context);

    // Only the methods up to the last one called, in the order of dinput.h.
    // A callback is marked as a function pointer: a COM call would pass it as an object.
    [ComImport, Guid("BF798031-483A-4DA2-AA99-5D64ED369700"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDirectInput8
    {
        [PreserveSig] int CreateDevice(ref Guid instance, out IDirectInputDevice8 device, IntPtr outer);
        [PreserveSig] int EnumDevices(int deviceClass, [MarshalAs(UnmanagedType.FunctionPtr)] EnumerateCallback callback, IntPtr context, int flags);
    }

    [ComImport, Guid("54D41081-DC15-4833-A41B-748F73A38179"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDirectInputDevice8
    {
        [PreserveSig] int GetCapabilities(IntPtr capabilities);
        [PreserveSig] int EnumObjects([MarshalAs(UnmanagedType.FunctionPtr)] EnumerateCallback callback, IntPtr context, int flags);
        [PreserveSig] int GetProperty(IntPtr property, ref CalibrationProperty value);
        [PreserveSig] int SetProperty(IntPtr property, ref CalibrationProperty value);
    }

    // dinputd.h
    [ComImport, Guid("EB0D7DFA-1990-4F27-B4D6-EDF2EEC4A44C"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDirectInputJoyConfig8
    {
        [PreserveSig] int Acquire();
        [PreserveSig] int Unacquire();
        [PreserveSig] int SetCooperativeLevel(IntPtr window, int flags);
        [PreserveSig] int SendNotify();
    }

    [StructLayout(LayoutKind.Sequential)]
    struct CalibrationProperty { public int Size, HeaderSize, ObjectId, How, Min, Center, Max; }

    const int Version = 0x0800, GameControllers = 4, AttachedOnly = 1, AbsoluteAxes = 2, ById = 2, Continue = 1, Stop = 0;
    static readonly IntPtr CalibrationId = (IntPtr)11;
    // In DIDEVICEINSTANCEW: the instance's GUID, then the product's, which starts with the product and vendor ids. In
    // DIDEVICEOBJECTINSTANCEW: the object's id, and its HID usage page and usage.
    const int InstanceAt = 4, ProductAt = 20, ObjectIdAt = 24, UsagePageAt = 564, UsageAt = 566;
    // Usage page 1: X, Z, Rz and Y, in WheelState's order (measured, docs/research/g29.md).
    static readonly int[] Usages = { 0x30, 0x32, 0x35, 0x31 };

    readonly int productId;

    public WindowsCalibration(int productId) { this.productId = productId; }

    // Each axis's calibration, null for one Windows didn't give.
    public virtual AxisRange[] Read()
    {
        var ranges = new AxisRange[WheelState.Axes];
        WithDevice((directInput, device, ids) =>
        {
            for (int axis = 0; axis < ids.Length; axis++)
            {
                if (ids[axis] == 0) continue;
                var property = Property(ids[axis]);
                if (device.GetProperty(CalibrationId, ref property) >= 0)
                    ranges[axis] = new AxisRange(property.Min, property.Center, property.Max);
            }
        });
        return ranges;
    }

    // The axes given (null leaves one as it is), then read back.
    public virtual void Write(AxisRange[] ranges)
    {
        WithDevice((directInput, device, ids) =>
        {
            for (int axis = 0; axis < ids.Length; axis++)
            {
                if (ranges[axis] == null) continue;
                if (ids[axis] == 0) throw new RefusedException("Windows doesn't list the wheel's " + WheelState.AxisNames[axis].ToLowerInvariant());
                var property = Property(ids[axis]);
                property.Min = ranges[axis].Min;
                property.Center = ranges[axis].Center;
                property.Max = ranges[axis].Max;
                Check(device.SetProperty(CalibrationId, ref property), "Windows refused the calibration");
            }
            // Tells running programs; without it they see the calibration once restarted.
            var configuration = directInput as IDirectInputJoyConfig8;
            int notified = configuration == null ? -1 : configuration.SendNotify();
            if (notified < 0) Log.Add("Wheel", "error", "Running programs weren't told of the calibration (0x" + notified.ToString("X8") + ")");
        });
        var kept = Read();
        for (int axis = 0; axis < ranges.Length; axis++)
            if (ranges[axis] != null && (kept[axis] == null || !kept[axis].Near(ranges[axis])))
                throw new RefusedException("Windows didn't keep the calibration");
    }

    static CalibrationProperty Property(int objectId)
    {
        return new CalibrationProperty
            { Size = Marshal.SizeOf(typeof(CalibrationProperty)), HeaderSize = 16, ObjectId = objectId, How = ById };
    }

    static void Check(int result, string what)
    {
        if (result < 0) throw new RefusedException(what + " (0x" + result.ToString("X8") + ")");
    }

    void WithDevice(Action<IDirectInput8, IDirectInputDevice8, int[]> work)
    {
        IDirectInput8 directInput;
        IDirectInputDevice8 device = null;
        var interfaceId = typeof(IDirectInput8).GUID;
        Check(DirectInput8Create(GetModuleHandle(null), Version, ref interfaceId, out directInput, IntPtr.Zero), "DirectInput didn't start");
        try
        {
            var instance = Guid.Empty;
            EnumerateCallback found = (entry, context) =>
            {
                if (Marshal.ReadInt32(entry, ProductAt) != (productId << 16 | 0x046D)) return Continue;
                instance = (Guid)Marshal.PtrToStructure(entry + InstanceAt, typeof(Guid));
                return Stop;
            };
            Check(directInput.EnumDevices(GameControllers, found, IntPtr.Zero, AttachedOnly), "Windows didn't list its game controllers");
            if (instance == Guid.Empty) throw new RefusedException("Windows doesn't list the wheel among its game controllers");
            Check(directInput.CreateDevice(ref instance, out device, IntPtr.Zero), "Windows didn't open the wheel");
            var ids = new int[WheelState.Axes];
            EnumerateCallback axisFound = (entry, context) =>
            {
                int axis = Marshal.ReadInt16(entry, UsagePageAt) == 1 ? Array.IndexOf(Usages, Marshal.ReadInt16(entry, UsageAt)) : -1;
                if (axis >= 0 && ids[axis] == 0) ids[axis] = Marshal.ReadInt32(entry, ObjectIdAt);
                return Continue;
            };
            Check(device.EnumObjects(axisFound, IntPtr.Zero, AbsoluteAxes), "Windows didn't list the wheel's axes");
            work(directInput, device, ids);
        }
        finally
        {
            if (device != null) Marshal.ReleaseComObject(device);
            Marshal.ReleaseComObject(directInput);
        }
    }
}
