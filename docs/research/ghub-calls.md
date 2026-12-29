# HID++ calls read from G HUB's agent

Read on 2026-12-28 from the installed `lghub_agent.exe`, decompiled with Ghidra. G HUB has a small wrapper class for each HID++ feature, and each wrapper shows the function number, the parameter bytes and how it reads the reply. Facts only, in our own words: no Logitech code is copied here.

What this proves: these are the bytes G HUB's code sends. What it doesn't: that a given device accepts them, or keeps the setting after a replug. **Nothing here was tried on a device by us**, unless a line says so. G-Lite uses 0x2230, 0x1300 fn 6 and 7 and 0x40A2 since 2026-12-28. Names in quotes are G HUB's own.

Parameters are in `< >`, `r0`, `r1`... are the reply's bytes after the header. Look up feature indexes at runtime, as always.

## Calls

### 0x2230 angle snapping

| fn | Call | Reply |
|---|---|---|
| 0 | read | `r0`: 1 on |
| 1 | `<0 or 1>` set | |

Listed by the reports of the original G502 (C07D), the G502 Proteus Spectrum (C332) and the G903 (4067). G HUB's descriptors flag angle snapping on those, the G303, G403 (wired and wireless), G703 and G900, not on the HERO models. Set on an original G502 (2026-12-28), it was gone after a power cycle: the onboard profile has its own (0x11 on formats 1 to 5, 0x22 on 6 to 8).

### 0x1300 LED control: the DPI lights' stored mode

| fn | Call | Reply |
|---|---|---|
| 0 | count | `r0` |
| 1 | `<led>` info | `r0` the LED, `r1` type, `r2` physical LEDs, `r3 r4` modes it takes, `r5` stored modes it takes |
| 2 | software control? | `r0` |
| 3 | `<0 or 1>` take or give back software control | |
| 4 | `<led>` state | `r1` mode, `r3`, then `r4` = 1 when `r5` holds something |
| 5 | `<led> <mode BE16> <value BE16> <value BE16> <value BE16>` set state | |
| 6 | `<led>` stored mode | `r1` |
| 7 | `<led> <mode>` set the stored mode | |

- Types: 1 "Battery", 2 "DPI", 3 "Profile", 4 "Logo", 5 "Cosmetic".
- Stored modes: 0 "None", 1 "AlwaysOff", 2 "AlwaysOn", 4 "OnThenOff". `r5` of fn 1 has them as bits.
- Our reports fit this: the DPI LED takes all three (`07`) on the G502 HERO and Proteus Spectrum (LED 0), and on the G903 and G Pro Wireless (LED 1). Battery and profile LEDs take none (`00`), and so does the G604's only LED, a battery one.
- Read on a real G Pro Wireless (4079, firmware 15.02, 2026-12-28): fn 6 answers `01 04` for its DPI LED (OnThenOff) and `00 00` for the battery one. fn 7 sets it there and on an original G502, and it stays after a power cycle.
- So G HUB's "DPI lighting: Always on" is most likely fn 7 `<DPI LED> 02`, and off fn 7 `<DPI LED> 04`. G HUB's LED controller keeps a flag that's set when a DPI LED's stored modes include both 2 and 4, which fits a switch between those two. The code calling fn 7 itself wasn't traced.

### 0x40A2 F1-F12 swap

| fn | Call | Reply |
|---|---|---|
| 0 | read | `r0` on, `r1` the default |
| 1 | `<0 or 1>` set | at least two bytes |

Event 0 sends the new state in its first byte. G HUB offers the swap on the G413, G512 SE, G513 and G PRO keyboard; the G413's report lists 0x40A2. The K380, K780 and MX Keys have it in Solaar's dumps.

0x40A0 has the same two calls; its reply counts as on when the low nibble of `r0` is 1.

### 0x1F20 battery and auto-off

| fn | Call | Reply |
|---|---|---|
| 0 | `<0 to 15>` battery | `r0 r1` voltage, `r2` flags |
| 1 | auto-off time | `r0` |
| 2 | `<minutes>` set it | |
| 3 | from version 4: a flag | `r0` bit 0: the flag exists, `r1` bit 0: its state |
| 4 | from version 4: `01 <state>` set the flag | |

G HUB's wrapper doesn't check the version for fn 1 and 2. It offers auto-off on the G535, G533, G933 and G935, which `FoundDevice.HasAutoOff` includes since 2026-12-28, untried. Solaar's dumps show 0x1F20 on the G535 and G935 (v0) and the G933 (v3); there's none of the G533. [more-references.md](more-references.md) says fn 1 and 2 exist from version 2, so a version 0 headset may refuse them: read fn 1 first and show the row only if it answers. Those two v0 may not be real versions, as on the G733, whose old 0x0001 has none. What the flag of fn 3 and 4 is isn't known.

### 0x8310 equalizer

fn 0 to 3 are as in [../protocol.md](../protocol.md). Two more aren't in our notes:

| fn | Call | Reply |
|---|---|---|
| 4 | read a mode | `r0` |
| 5 | `<0 or 1>` set it | |

G HUB's wrapper refuses a value above 1. What the mode does isn't known. A real PRO X Wireless (0ABA, U1 12.01, 2026-12-28) doesn't have it: fn 4 answers error 07, no such function. So it doesn't explain the equalizer that's stored but not heard there. The G733 hasn't been asked.

### 0x80E0 bunny hopping

| fn | Call | Reply |
|---|---|---|
| 0 | something (the reply isn't used) | |
| 1 | read | `r0`, in 10 ms |
| 2 | `<value>` set | `r0` the value taken |

The profile's 0x25 is in 10 ms too, with FF for off (superstrike-studio). The G305 X SUPERLIGHT and the SUPERSTRIKE have it.

### 0x8090 mode status

| fn | Call | Reply |
|---|---|---|
| 0 | read | `r0 r1`, two status bytes |
| 1 | `<b0 b1 b2 b3>` set | |
| 2 | capabilities, probably | `r0 r1` |

The four bytes of fn 1 are probably the two status bytes, then a mask of the bits to change. superstrike-studio uses it for the surface mode. The G305 and the SUPERSTRIKE list it: read fn 0 and 2 on both before writing it.

### 0x2240 surface tuning

fn 0 reads nine bytes (the original G502 answers `01 34 E5 01 34 E5 00 0A 10`). fn 1 sets `<b0 b1 b2> 01`, the first three of them. fn 3 to 6 take nothing; G HUB runs a calibration with this feature. Not worth offering: a wrong value could spoil tracking.

### 0x2202 lift-off

| fn | Call | Reply |
|---|---|---|
| 1 | `<sensor>` capabilities | `r1` levels, `r2` bits; bit 1 gates the lift-off list |
| 4 | `<sensor>` lift-off list | the values, 0 to 3 |
| 5 | `<sensor>` read | X BE16, default X BE16, Y BE16, default Y BE16, `r9` lift-off |
| 6 | `<sensor> <X BE16> <Y BE16> <lift-off>` set | the sensor |

The G305 X SUPERLIGHT reads capabilities `0D` (bit 1 clear) and an empty list, which fits G HUB saying it has no lift-off setting. So show a lift-off row only when bit 1 is set.

### G560

- 0x8305 is "BassTone": fn 0 reads one byte, fn 1 `<value>` sets it. The range isn't known.
- 0x8320 is "JackDetection", not an output setting: fn 0 reads two bytes. Nothing to set.

### 0x8070 and 0x8071

Nothing new to offer. The stored settings are 0x8070 fn 4 and 5 and 0x8071 fn 3, as in [../startup-effect.md](../startup-effect.md).

## Headsets on Centurion

The G522, A20 X, G325 and PRO X 3 use these through the Centurion transport ([prox2.md](prox2.md), [a50x.md](a50x.md)). Function numbers only, G HUB's names in backquotes: their bytes are in the decompiled files, not worked out here.

| Feature | G HUB's name | Functions |
|---|---|---|
| 0x0104 | battery | 1 `getVoltageInfo` |
| 0x0108 | AutoSleep | 0 read, 1 set, 2 `getSleepState` |
| 0x0600 | RGBEffects | 0 to 8, numbered like 0x8071 |
| 0x0601 | HeadsetMicMute | 0 the mute read, 1 `setMicMuteState`, 2 `setMicLedSupport`, 3 the light's support read (version 2) |
| 0x060B | HeadsetTones | 0 `getToneEnabledState`, 1 set, 2 `getSonificationInfo`, 3 `getOnboardSonificationInfo`, 4 `getSonificationSet`, 5 `setSonificationSet` |
| 0x0611 | HeadsetMicGain | 0 the range, 1 read, 2 set |
| 0x0618 | HeadsetBatterySaverMode | 0 read, 1 set |
| 0x0620 | RGBHostmode | 0 to 8 |
| 0x0621 | RGBOnboardEffects | 0 to 6, named in [g522.md](g522.md) |
| 0x0622 | RGBSignatureEffects | 0 to 5 |
| 0x0635 | RGBStreaming | 0 to 8 |

## Not found

- **Low battery lighting.** No wrapper has a call for it. G HUB has a `lighting_battery_controller` with a warning and a dismiss, so G HUB probably draws it itself while it runs. If so, G-Lite could do the same from the battery level it already reads.
- **G305 X two-colour effects.** The call is the usual 0x8071 fn 1; only the parameters matter, and the TODO already has their layout.
- **MX Master 4 haptics and force sensing.** Options+ has the wrappers "HapticFeedback" (0x19B0) and "ForceSensingButton" (0x19C0), and "PointerMotionScaling" (0x2205). Its agent hasn't been analysed in Ghidra: about an hour once, then the same scripts.
- **0x8102 saving (PRO X2 RAPID)**: see [f8102-tag-store.md](f8102-tag-store.md). It needs a capture.

## How to read more

In `g-lite-research/`, outside the repo:

- `wire-calls/<feature>.txt`: every wrapper of about 190 features, cut down to its call. Start here.
- `decomp-wire/`: the whole functions, by address.
- `dump_wire.java` made `decomp-wire/` (about 3 minutes), `wire_calls.ps1` makes `wire-calls/` from it. `dump_classes.java` decompiles the constructors of the classes named.

In a wrapper, the call through `+ 0x10` is "send and wait": its second argument is the function number and its third the parameters. Newer features go through `+ 0x30`, where the function number is the third.
