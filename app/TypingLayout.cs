using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// What a key types, for its name: as Windows' keyboard layout has it, or as AZERTY or QWERTY, picked in the Bindings view's Key colors
// section (`keys.layout` in settings.txt). Only names and Quick selection's letters follow the choice; a key pressed is known by its
// place, and Windows types with its own layout.
static class TypingLayout
{
    public static readonly string[] Choices = { "windows", "azerty", "qwerty" };
    public static readonly string[] Names = { "Automatic", "AZERTY", "QWERTY" };
    // Every screen names keys: the window has them all redrawn.
    public static event Action Changed;
    static int choice = -1;

    public static int Choice
    {
        get
        {
            if (choice < 0) choice = Math.Max(0, Array.IndexOf(Choices, Settings.Get("keys.layout")));
            return choice;
        }
        set
        {
            choice = value;
            Settings.Set("keys.layout", Choices[value]);
            if (Changed != null) Changed();
        }
    }

    // Set 1 scan codes of the usages whose legend depends on the layout: letters, digits and punctuation.
    static readonly Dictionary<int, uint> ScanCodes = new Dictionary<int, uint>
    {
        { 0x04, 0x1E }, { 0x05, 0x30 }, { 0x06, 0x2E }, { 0x07, 0x20 }, { 0x08, 0x12 }, { 0x09, 0x21 }, { 0x0A, 0x22 }, { 0x0B, 0x23 },
        { 0x0C, 0x17 }, { 0x0D, 0x24 }, { 0x0E, 0x25 }, { 0x0F, 0x26 }, { 0x10, 0x32 }, { 0x11, 0x31 }, { 0x12, 0x18 }, { 0x13, 0x19 },
        { 0x14, 0x10 }, { 0x15, 0x13 }, { 0x16, 0x1F }, { 0x17, 0x14 }, { 0x18, 0x16 }, { 0x19, 0x2F }, { 0x1A, 0x11 }, { 0x1B, 0x2D },
        { 0x1C, 0x15 }, { 0x1D, 0x2C }, { 0x1E, 0x02 }, { 0x1F, 0x03 }, { 0x20, 0x04 }, { 0x21, 0x05 }, { 0x22, 0x06 }, { 0x23, 0x07 },
        { 0x24, 0x08 }, { 0x25, 0x09 }, { 0x26, 0x0A }, { 0x27, 0x0B }, { 0x2D, 0x0C }, { 0x2E, 0x0D }, { 0x2F, 0x1A }, { 0x30, 0x1B },
        { 0x31, 0x2B }, { 0x32, 0x2B }, { 0x33, 0x27 }, { 0x34, 0x28 }, { 0x35, 0x29 }, { 0x36, 0x33 }, { 0x37, 0x34 }, { 0x38, 0x35 },
        { 0x64, 0x56 }
    };

    // The same keys' legends: usages 04 to 27, 2D to 38, then 64.
    const string Azerty = "QBCDEFGHIJKL,NOPARSTUVZXYW&\u00C9\"'(-\u00C8_\u00C7\u00C0" + ")=^$**M\u00D9\u00B2;:!" + "<";
    const string Qwerty = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890" + "-=[]\\\\;'`,./" + "\\";

    [DllImport("user32.dll")]
    static extern uint MapVirtualKeyEx(uint code, uint mapType, IntPtr layout);

    [DllImport("user32.dll")]
    static extern IntPtr GetKeyboardLayout(uint thread);

    // Null for the keys every layout names alike, which keep the picture's name.
    public static string Typed(int usage)
    {
        if (!ScanCodes.ContainsKey(usage)) return null;
        if (Choice > 0) return (Choice == 1 ? Azerty : Qwerty)[usage == 0x64 ? 48 : usage >= 0x2D ? usage - 0x2D + 36 : usage - 0x04].ToString();
        try
        {
            uint typed = MapVirtualKeyEx(VirtualKey(usage), 2, GetKeyboardLayout(0)) & 0xFFFF;
            return typed == 0 ? null : char.ToUpperInvariant((char)typed).ToString();
        }
        catch (Exception) { return null; }
    }

    // The place of the key that types a letter; a US keyboard's when none does.
    public static int UsageOf(char letter)
    {
        int usage = ScanCodes.Keys.FirstOrDefault(key => Typed(key) == letter.ToString());
        return usage != 0 ? usage : 0x04 + letter - 'A';
    }

    // The virtual key Windows' own layout has at a place; 0 for the keys every layout has alike.
    public static uint VirtualKey(int usage)
    {
        uint scanCode;
        try { return ScanCodes.TryGetValue(usage, out scanCode) ? MapVirtualKeyEx(scanCode, 1, GetKeyboardLayout(0)) : 0; }
        catch (Exception) { return 0; }
    }

    // The virtual key a US keyboard has where this one was pressed.
    public static Keys Place(Keys key, int scanCode, bool extended)
    {
        int usage = KeyPresses.Usage(scanCode, extended);
        if (!ScanCodes.ContainsKey(usage)) return key;
        return usage == 0x64 ? Keys.OemBackslash : Bindings.KeyOf(usage);
    }
}
