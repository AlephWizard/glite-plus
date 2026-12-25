# Macros

`macros.proto`. A `Macro` is one assignable action; `MacrosLibrary { repeated Macro macros }` is a
profile's set. A macro carries metadata (`id, name, icon, action_name, Color color, bool
onboardable, linked_card, linked_lighting_effect, display_order, target_signatures`) plus exactly
one typed body, chosen by `Macro.Type` / field number:

```
Macro.Type: KEYSTROKE=1 TEXT_BLOCK=2 MOUSE=3 SYSTEM=4 APP=5 AUDIO=6 MEDIA=7 SEQUENCE=8 LIGHTING=9
  GHUB=10 ACTION=11 DEVICE=12 QUICK_LAUNCH=13 OPEN_FILE_FOLDER=16 OPEN_WEB_PAGE=17 SCREEN_CAPTURE=19
  AUDIO_SETTINGS=21 AUDIO_SAMPLE=22 ILLUMINATION_LIGHT_PRESET=23 ILLUMINATION_LIGHT=24 LPS_ACTION=25
  PROFILES=26 WEBCAM=27 WEBCAM_PRESET=28
bodies (field in Macro): 31 Keystroke 32 Mouse 33 System 34 App 35 Audio 36 Media 37 Sequence
  38 Lighting 39 GHub 40 Action 41 Device 42 QuickLaunch ... 48 Profiles 49 Webcam
```

The onboard-relevant bodies:

```
Macro.Keystroke { 1 uint32 code, 2 repeated uint32 modifiers, 3 string display_character }
Macro.Mouse     { 1 Action, 2 uint32 hid_usage }
  Mouse.Action: DPI_UP=1 DPI_DOWN=2 DPI_SHIFT=3 DPI_CYCLE=4 DPI_DEFAULT=5 BUTTON=6
    BUTTON_DOUBLE_CLICK=8 WHEEL_UP=9 WHEEL_DOWN=10 WHEEL_LEFT=11 WHEEL_RIGHT=12 DPI_GO_TO_SHIFT=14
    WHEEL_MODE_TOGGLE=15 RATCHET_FORCE_CYCLE=16
Macro.Media { 1 enum media.Usage }
Macro.TextBlock { 1 string text }
```

A recorded multi-step macro is a `Sequence`:

```
Macro.Sequence { 1 simple_sequence, 2 press_sequence, 3 held_sequence, 4 release_sequence,
                 5 toggle_sequence (each a StateSequence), 6 bool use_default_delay,
                 7 uint32 default_delay, 8 bool use_toggle_actions }
Macro.Sequence.StateSequence { 1 repeated Component components, 2 bool interruptible }
Macro.Sequence.Component { 1 keyboard event, 2 Delay, 3 TextBlock, 4 mouse event, 5 Keystroke,
                           6 Mouse, 7 System, 8 App, ... }
Macro.Sequence.Keyboard { 1 uint32 hid_usage, 2 bool is_down }      # one key down/up step
Macro.Sequence.Delay    { 1 uint32 duration_ms }
```

So an onboard key macro is a list of (key down/up by HID usage) and (delay ms) components -- the
same shape G-Lite builds in `Macros.cs`. The five StateSequences map to G HUB's execution modes
(on press, while held, on release, toggle).

`Macro.Validation.Code` lists why a macro is rejected for onboard storage:
`KEY_UP_BEFORE_DOWN=1, KEY_DOWN_NO_UP=2, MOUSE_BUTTON_UP_BEFORE_DOWN=3, MOUSE_BUTTON_DOWN_NO_UP=4,
MACRO_EXCEEDS_ONBOARD_SIZE=5, MACRO_NAME_EXCEEDS_MAX=6, MACRO_EXCEEDS_PROFILE_CAPACITY=7` -- the
last ties to the per-profile MACROS capacity (0x580 = 1408 B) seen in the 0x8102 writer.

Non-onboard bodies (System actions like COPY/PASTE/desktop, App launch, OpenWebPage, Lighting
brightness cycles, Profiles navigation, QuickLaunch) are host-side only; `onboardable` and the
validation gate which can live on the device.
