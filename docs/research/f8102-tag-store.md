# 0x8102 tag store: how profiles and the analog preset are stored

Facts read from G HUB's native backend (`lghub_agent.exe`, not symbol-stripped) with a
decompiler, plus the protobuf schemas that the agent embeds in itself. No app code is copied
here; these are the formats, in our own words. Tools and the decompiler workbench are kept out
of the repo in `g-lite-research/` (`vendor-app-mining.md`, `proto_descriptor.py`).

Source files named in the binary (under `devices/devio/src/features/`):
`utilities/f8102_tag_management/feature_8102_tag_store.cpp`,
`.../profile_management_tag_helper_analog_preset.cpp`, `feature_8102_profile_management.cpp`.

## Profiles are protobuf

0x8102 is the newest onboard-profile feature (PRO X2 RAPID and later; successor to 0x8101).
Its "tag store" does not use a hand-rolled TLV: a profile is a protobuf message. The agent
serializes `logi::protocol::onboard_profiles::OnboardTagConfigurations` /
`...ProfileConfiguration`, and each individual setting is a `logi.protocol.cards.Card`
(`cards.proto`). The whole set of `.proto` schemas is embedded in the agent as serialized
`FileDescriptorProto`s and can be decoded exactly; `g-lite-research/proto_descriptor.py` does
this (`python proto_descriptor.py lghub_agent.exe logi/protocol/analog_preset.proto`).

A `Card` carries an id/name/category plus exactly one typed setting, picked by field number.
The settings that bear on keyboards/mice (selected from the 60+ in `cards.proto`):

```
Card.analog_preset        = field 62   -> analog_preset.AnalogPreset
Card.analog_configuration = field 63   -> analog_preset.AnalogPreset.Configuration
Card.input_preset         = field 48   -> input_preset.InputPreset        (0x1B05 FKC)
Card.input_configuration  = field 49   -> input_preset.InputPreset.Configuration
Card.macros_library       = field 76   -> macros.MacrosLibrary
Card.macro                = field 20   -> macros.Macro
Card.disable_keys_settings= field 24   Card.disable_control_settings = field 50
Card.report_rate          = field 69   Card.lighting_settings        = field 57
Card.mouse_settings       = field 23   Card.mouse_sensitivity        = field 47
Card.bunny_hopping        = field 68
(id=1 string, name=2 string, attribute=3 enum, category=4 string, read_only=5 bool,
 application_id=10, profile_id=11, device_signature=12)
```

## The profile container and the directory

`onboard_profiles.proto`. A profile is a set of cards keyed by a logical slot id:

```
OnboardTagConfigurations.ProfileConfigurations { 1 enum profile_id, 2 repeated cards.Card cards }
OnboardTagConfigurations.ProfileConfiguration  { 1 enum profile_id, 2 cards.Card card }   (one card)
```

Slot ids are the `Info.ProfileID` enum, not raw HID++ addresses:

```
PROFILE_UNKNOWN=0  PROFILE_1..PROFILE_5 = 1..5   (user slots)
PROFILE_ROM_1..PROFILE_ROM_5 = 6..10             (ROM/factory slots)
PROFILE_ALL=11  PROFILE_CURRENT=12  PROFILE_HOST=255
```

The directory is itself a message:

```
ProfileDirectory {
  1 repeated Entry directory_entries
  2 enum active_profile          (a ProfileID)
  3 uint32 maximum_storage        4 uint32 used_storage
}
```

`OnboardMode { 1 enum mode }`, mode = INVALID=0 / HOST=1 / ONBOARD=2 (host mode vs playing the
onboard profile).

`ProfileDirectory.Entry` is the older inline profile shape (as 0x8101 used: settings embedded
rather than as cards): `1 onboard_slot_id, 2 bool enabled, 3 string name, 4 mouse_settings,
5 angle_snapping, 6 lighting, 7 button_mappings, 8 gshift_mappings, 9 layer_remappings,
10 game_mode_keys, 11 analog_settings, 12 bunny_hopping, 13 report_rate, 14 scroll_wheel`.
Its `AnalogSettings` (field 11) is a second analog representation, carrying counts plus the same
per-key maps: `1 rapid_trigger_enabled, 2 actuation_point_keys_count, 3 rapid_trigger_keys_count,
4 binding_feature_keys_count, 5 multi_action_keys_count, 6 actuation_point_values,
7 rapid_trigger_values, 8 click_haptics_values, 9 rapid_trigger_explicit_states` (entries
`{uint32 key, float value}`).

The native `Feature8102ProfileManagement::constructOnboardProfileFile` converts cards into a
"legacy onboard" profile for devices that need it: it harvests the FKC (0x1B05) preset tags and
macros out of the cards, enforces a per-profile MACROS capacity (0x580 = 1408 bytes, skipping
macros that would overflow), and distinguishes `layer_settings` (modern, embedded) from
`layer_presets` (legacy, referenced by id). `buildProfileDirectory` writes the directory.

## The analog preset (0x1B08 per-key actuation)

`analog_preset.proto`, message `AnalogPreset` -- the saved per-key analog settings:

```
1  bool    rapid_trigger_enabled
2  float   global_actuation_point_value
3  float   global_rapid_trigger_value
4  repeated ActuationPointValuesEntry actuation_point_values   { 1 uint32 key, 2 float value }
5  repeated RapidTriggerValuesEntry   rapid_trigger_values     { 1 uint32 key, 2 float value }
6  repeated BindingFeatureEntry       binding_feature_values   { 1 repeated uint32 trigger_keys_cids,
                                                                 2 enum flavor,
                                                                 3 bool is_fully_pressed_state_active }
7  bool    key_priority_enabled
8  uint32  global_click_haptics_value
9  repeated ClickHapticsValuesEntry   click_haptics_values     { 1 uint32 key, 2 float value }
10 repeated uint32 rapid_trigger_explicit_states
```

So actuation point and rapid trigger each have a global value (fields 2, 3) plus a per-key
override map (fields 4, 5), keyed by control id (CID). Values here are floats in millimetres.
This matches the view-model field names G HUB exposes (`actuationPointValues`,
`globalActuationPointValue`, `rapidTriggerValues`, ...), cross-checked earlier from `app.min.js`.

The device capability message `analog_preset.Analog.Capabilities` gates these (field 1
`supports_analog_feature_configuration`, 3 `has_enable_toggle_rapid_trigger`, 6
`has_key_priority_toggle`, 9 `supports_pro_preset`, ...), and `Analog.KeyTravelConfig` gives the
actuation/rapid-trigger `TravelConfig {1 float maximum, 2 float minimum, 3 float step}`.

## The device-tag form (CIDX + int16)

Separately, `ProfileManagementTagHelper::CreateAnalogPresetTags` turns the `AnalogPreset` into
compact per-key tag objects (`devio::IFeature8102AnalogProfileTag::*ProfileTag`). This is the
form the parser `CreateAnalogPresetCard` reads back, switching on a tag type id:

```
0x120 AnalogKeyGenericActuationPointTag      0x123 ActuationPointProfileTag  (per-key map)
0x121 AnalogKeyGenericRapidTriggerStateTag   0x124 RapidTriggerProfileTag     (per-key map)
0x122 AnalogKeyGenericKeyPriorityStateTag    0x130 KeyPriorityProfileTag      (per-key map)
```

In this form each per-key entry is keyed by the control INDEX (CIDX, one byte), not the CID: a
CID with no CIDX mapping on the device is dropped (logged `[F8102] Actuation point entry
dropped: CID %u has no CIDX mapping`, likewise rapid trigger and binding). The value is a signed
16-bit int, `round(millimetres * 100)` -- scale constant 100.0, read from the binary's `.rdata`.
So 0.4 mm -> 40, 2.0 mm -> 200. A rapid-trigger per-key entry is written only when its value > 0.
(The live key-travel event path, `Feature1B08AnalogKeys::onKeyTravelChangeEvent`, is unrelated to
saving: it uses scale 10.0 and formats CID/value as decimal ASCII for a notification.)

## Device-side tag container

On the device a 0x8102 profile is a set of tags, each addressed by `(profile_id, tag_id)` where
`tag_id` is a 16-bit number and the value is a variable-length byte blob. `Feature8102TagStore::
loadTagsFromDevice` reads them, logging each as `tag read OK: profileId=%d tag_id=0x%04X (%s)
size=%zu bytes=[...]` (with a warm/cold cache in front). So the analog ids above (0x120-0x124,
0x130) are these `tag_id`s; the other categories occupy their own id ranges (not cleanly
recoverable from the optimised reader without a capture). A blob is either a serialized protobuf
`Card` (input_preset, lighting, mouse, report_rate, ...) or, for analog, the compact per-key form.

Tag builders, one C++ helper per category (`f8102_tag_management/profile_management_tag_helper_
<category>.cpp`): `analog_preset`, `input_configuration` (0x1B05 FKC), `macros_library`. The FKC
device tag is an `F1b05PresetTag`, a macro is a `MacrosTag`; `constructOnboardProfileFile`
harvests these buffered tags to assemble a legacy-onboard profile for older devices.
(Caution for future mining: numbers like `0x101`/`0x112` that recur in these functions sit
between a source-path and a function-name string -- they are logger line numbers, not tag ids.)

## For G-Lite

On a 0x8102 keyboard (the PRO X2 RAPID) per-key actuation and rapid trigger are saved per key, as a
map of (key, value) entries: per CIDX int16 in the device-tag form. This says nothing about the G515
RAPID, which has 0x8101 files instead: their per-key format was already known
([`../G515-RAPID.md`](../G515-RAPID.md)), and `app/Analog.cs` writing one actuation for every key is
work left to do, not a missing fact.

Still needs a real-device dump to pin down: whether a 0x8102 profile in device memory holds the
protobuf `AnalogPreset` card (float, CID) or the compact tag form (int16, CIDX), and how a tag
blob is chunked across the 0x8102 HID++ file reports/writes (the transport framing above the
`(profile_id, tag_id, blob)` model). The parser has an unexplained `local_344 != 0x3e` (62)
check. A captured ANALOG_PRESET tag or a profile sector read would settle it.
