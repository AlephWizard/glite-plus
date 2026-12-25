# 0x1B05 FKC: the key-remap preset (input_preset)

0x1B05 is Full Key Customization (key/button remaps, per layer). Read from G HUB's backend
`lghub_agent.exe` and the protobuf schema it embeds (`input_preset.proto`); facts only, our own
words. Decode schemas with `g-lite-research/proto_descriptor.py`. Source files in the binary:
`input_mapping/fkc/feature_1b05_full_key_customization.cpp`, `.../input_preset_worker_f1b05.cpp`.

On a 0x8102 device the remap preset is a protobuf `input_preset.InputPreset`, stored in a
`cards.Card` (field 48 `input_preset`, field 49 `input_configuration`). See
[`f8102-tag-store.md`](f8102-tag-store.md) for the card/profile wrapping. The native
`InputPresetWorkerF1b05::_ParsePreset` reads/writes the device's 0x1B05 representation from it
(it enforces an "Overflow trigger row limit").

## Taxonomy (enums)

```
Input.Category : INVALID=0, G_KEY=1, KEYBOARD_KEY=2, MOUSE_BUTTON=3, MOUSE_SCROLL=4,
                 KEYBOARD_ROLLER=5, KEYBOARD_ANALOG_KEY=6, KEYBOARD_KNOB=7,
                 KEYBOARD_KNOB_BUTTON=8, WEBCAM_BUTTON=9
Input.Layer    : LAYER_BASE=0, LAYER_FN=1, LAYER_G=2, LAYER_MODE1=10, LAYER_MODE1_G=11,
                 LAYER_MODE2=12, LAYER_MODE2_G=13, LAYER_MODE3=14, LAYER_MODE3_G=15
Input.Modifier : NO_MODIFIER=0, CTRL_L=1, SHIFT_L=2, ALT_L=4, GUI_L=8,
                 CTRL_R=16, SHIFT_R=32, ALT_R=64, GUI_R=128   (bit flags)
Input.Type     : INVALID=0, BUTTON=1, SCROLL=2, ANALOG_BUTTON=3, KNOB=4
Input.ButtonEvent: STANDARD=1, PRESS=2, RELEASE=3, HOLD=4, HOLD_PRESS=5, HOLD_RELEASE=6,
                 LONG_HOLD=7, LONG_HOLD_PRESS=8, LONG_HOLD_RELEASE=9, CLICK=10, DOUBLE_CLICK=11
Input.ScrollEvent: TICK=1, WHILE=2    Input.KnobEvent: CW=1, CCW=2
```

## InputPreset

```
InputPreset {
  1 Description description
  2 repeated AssignmentsEntry assignments     { 1 uint32 key, 2 CategoryAssignments value }
}
InputPreset.Description {
  1 enum keyboard.Keyboard.Layout keyboard_layout
  2 enum keyboard.Keyboard.GKeyLayout gkey_layout
  20 enum Handedness handedness   (INDIFFERENT=0, RIGHT_HANDED=1, LEFT_HANDED=2, ...)
}
InputPreset.InputAssignments {
  1 uint32 input_id
  5 bool respect_modifier_sides
  10 enum ExclusiveAssignment exclusive_assignment   (NONE=0, DISABLE=1, GSHIFT=2)
  11 repeated ModifierAssignmentsEntry modifier_assignments  { key, ModifierAssignments }
  12 AnalogAssignmentParameters analog_assignment_parameters
}
InputPreset.ModifierAssignments {
  1 repeated enum Modifier modifiers    2 uint32 modifier_flag
  10 repeated EventAssignmentsEntry event_assignments        { key, Assignment }
  11 repeated AnalogButtonAssignmentsEntry analog_button_assignments
}
InputPreset.Assignment {
  1 enum ButtonEvent button_event   2 enum ScrollEvent scroll_event
  10 string macro_id   11 macros.PlaybackParameters params   12 string target_device
}
InputPreset.AnalogAssignmentParameters {
  1 bool has_sapp   2 enum MultiActionScheme (COMBINE=0, ALTERNATE=1, CUSTOM=2)
}
```

So an assignment is keyed by input id, can be disabled or G-shifted, carries per-modifier
event->action maps, and an action is either a macro (by id) or an analog/SAPP multi-action.

## Layers: embedded vs by-id

```
InputPreset.Configuration {
  1 repeated LayerPresetsEntry  layer_presets    { 1 uint32 key, 2 string value }   # by preset id
  2 repeated PanAssignmentsEntry pan_assignments { key, CategoryAssignments }
  3 repeated LayerSettingsEntry layer_settings   { 1 uint32 key, 2 InputPreset value } # embedded
}
```

`layer_presets` references each layer's preset by string id (the legacy form); `layer_settings`
embeds a full `InputPreset` per layer (the modern form). This is the split the native
`constructOnboardProfileFile` logs as "layer_presets (legacy, by-id)" vs "layer_settings
(modern, embedded)". The map key in each is the `Input.Layer` value.

Open: the device-side 0x1B05 byte framing (how `_ParsePreset` lays the preset into the 0x1B05
report rows, the trigger-row limit) is native, not in the schema; `docs/G515.md` covers G HUB's
0x1B05 files for the G515. A real-device capture confirms the on-wire rows.
