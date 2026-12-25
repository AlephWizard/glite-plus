# Lighting

Two systems: **firmware lighting** (effects the device runs on its own, stored in the onboard
profile) and **software lighting** (G HUB draws it frame by frame as layers). Colours are
`util.Color` (RGBA floats 0.0-1.0); durations are `period_in_ms` (uint32); `intensity` and
`saturation` are floats 0.0-1.0.

## Firmware lighting (`firmware_lighting.proto`)

A profile's lighting card is `CardSettings.Firmware { 1 repeated Effect effects, 2 repeated Effect
power_saving_effects, 3 Brightness {1 uint32 value, 2 bool is_off} }`. An `Effect` is tagged by id
with one params sub-message:

```
Effect { 1 Effect.Id id, 2 Zone.Type zone_type, 3 bool persistent, <params> }
Effect.Id: INVALID=0 OFF=1 FIXED=2 CYCLE=3 COLORWAVE=4 BREATHING=5 RIPPLE=6 CUSTOM=7 KITT=8
  DECOMPOSITION=9 SNIPE_PULSE_CP=10 NEURAL_WAVE_CP=11 SNIPE_PULSE=12 NEURAL_WAVE=13 STREAMING=14
  COLOR_CYCLE_S=15 COLORWAVE_S=16 RIPPLE_S=17 SMOOTH_STAR=18 SMOOTH_WAVE=19
  SIGNATURE_FRAME_ACTIVE=20 ..._INACTIVE=21 SIGNATURE_ALGORITHMIC_ACTIVE=22 ..._INACTIVE=23
  SIGNATURE_HARDCODED_ACTIVE=24 ..._INACTIVE=25 KEY_TRAVEL_GLOW=26
```

Params (field number in `Effect`, then the sub-message):

```
4  Fixed        { 1 Color }
5  Breathing    { 1 Color, 2 period_in_ms, 3 float intensity }
7  ColorCycle   { 1 period_in_ms, 2 float intensity, 3 float saturation }
8  ColorWave    { 1 period_in_ms, 2 Direction, 3 intensity, 4 saturation }
9  Ripple       { 1 Color, 2 period_in_ms, 3 saturation }
10 Custom       { 1 slot, 2 frame_rate, 3 intensity, 4 name, 5 software_id }
11 Kitt         { 1 Color, 2 overlap, 3 period_in_ms, 4 Color bg_color, 5 intensity }
12 Decomposition{ 1 period_in_ms, 2 intensity }
13 FrameData    { 1 frame_rate, 2 intensity }
15 DualColor    { 1 Color one, 2 Color two, 3 period_in_ms, 4 intensity, 5 signature_effect_index }
16 KeyTravelGlow{ 1 Color one, 2 Color two, 3 float base_brightness, 4 float press_brightness }
ColorWave.Direction: HORIZONTAL=1 VERTICAL=2 CENTER_OUT=3 INWARD=4 OUTWARD=5 REVERSE_HORIZONTAL=6
  REVERSE_VERTICAL=7 CENTER_IN=8 DEFAULT=9 REVERSE=10
```

Zones:

```
Zone { 1 Zone.Type zone_type, 2 repeated Effect.Support supported_effects, 3 Color default_color,
       4 OnboardCluster onboard_cluster }
Zone.OnboardCluster: CLUSTER_DEFAULT=0 CLUSTER_ZERO=1 CLUSTER_ONE=2
Devio.Zone.Type: INVALID=0 PRIMARY=1 LOGO=2 LEFT_SIDE=3 RIGHT_SIDE=4 COMBINED=5
  ZONAL_ONE..ZONAL_SEVEN=6..12 BATTERY=13 DPI=14 PROFILE=15 COSMETIC=16
  IDLE_STATE=17 IN_USE_STATE=18 MUTED_STATE=19 SOFT_MUTED_STATE=20 ALL=255
Devio.PerKey.Type: INVALID=0 HID_KEYBOARD=1 HID_CONSUMER=2 G_KEY=3 GENERIC_BUTTON=4 LOGO=5
  KEYBOARD_OTHER=6
```

`Effect.Support` advertises, per effect id, `syncable, fixed_intensity, signature, inactivity_only,
fixed_rate, fixed_saturation, name` and a `SignatureSupport { color_one, color_two, previews,
intensity, allow_custom_colors, allow_custom_intensity, effect_type, signature_effect_index }`.

Power/boot/battery lighting:

```
Power.Saving { 1 Effects firmware_effects, 2 float brightness, 3 Time inactivity, 4 Time sleep }
Power.Saving.Capability { min/max_inactivity, min/max_sleep (Time) }
Boot.Effect   { 1 bool enabled, 2 Color one, 3 Color two, 4 float intensity }
Battery.Warning { 1 Battery.Effect } ; Battery.Effect: BREATHING=0 BRANDING_BREATHING=1
  PRIMARY_BREATHING=2 FIXED=3 OFF=4
```

## Software lighting (`software_lighting.proto`)

G HUB draws these as prioritised layers (what G-Lite's `LiveEffects` does itself).

```
Layer.Type: EVENT=2 OVERLAY=4 STANDARD=6 (+ INTERNAL_* variants)
Layer.Priority: DEFAULT=0 MAXIMUM=1 HIGH=2 NORMAL=3 LOW=4 MINIMUM=5
Layer.Focus: FOREGROUND=1 BACKGROUND=2 UNDERGROUND=3
Effect.Type: FIXED=1 COLOR_CYCLE=2 COLOR_WAVE=3 STARLIGHT=4 ECHO_PRESS=5 KEYFRAME=6 HEATMAP=7
  AUDIO_VISUALIZER=8 SCREEN_SAMPLER=9 LEGACY_SDK=10 COMMAND=11 SOLID=12 QUICK_MACRO_RECORDING=13
  SMOOTH_STAR=14 SMOOTH_WAVE=15 SIGNATURE_ALGORITHMIC_ACTIVE=16 ..._INACTIVE=17
  SIGNATURE_HARDCODED_ACTIVE=18 ..._INACTIVE=19 ACTUATION_POINT_IMMERSIVE=20
Effect.Direction: CYCLE=1 REVERSE_CYCLE=2 BOUNCE=3 RANDOM=4
```

Each effect type has its own params message (`FixedEffect`, `ColorCycleEffect`, `ColorWaveEffect`,
`ScreenSamplerEffect`, ... in the schema).

## Litra / illumination lights (`illumination_light.proto`)

Not RGB effects: a white light with temperature + brightness (G-Lite's `LightPage`/`LitraProtocol`).

```
Color     { 1 uint32 temperature, 2 uint32 brightness, 3 Description {slot_prefix}, 4 bool manual_card }
ColorRange{ 1 RangeUInt color_temperature_range, 2 RangeUInt brightness_range,
            3 repeated uint32 brightness_non_linear_levels, 4 repeated uint32 color_temperature_non_linear_levels,
            5 uint32 brightness_effective_max }
Power     { 1 bool on }     Media { 1 device_id, 2 bool webcam_sync }
```

These are `cards.Card` fields 41 (power), 42 (color), 43 (media). `backlight.proto` (Options+
keyboard backlight) carries the equivalent brightness/power for productivity keyboards.
