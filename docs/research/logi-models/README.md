# Logitech device models (from the apps' protobuf schemas)

G HUB's and Options+'s backends (`lghub_agent.exe`, `logioptionsplus_agent.exe`) carry the full
device model as protobuf, and both embed every `logi/protocol/*.proto` schema in the binary as a
serialized `FileDescriptorProto`. Decoding those gives the exact message field names, numbers and
types. This is the model G HUB's parts pass to each other and keep in their cards, **not** the bytes
a device is sent or stores: those are built in the agent, feature by feature (some are in
[`../ghub-calls.md`](../ghub-calls.md)), and enum numbers here aren't the devices' effect ids.

These notes distil the device-facing models: lighting, mouse, keyboard, macros, audio, device
settings, sim-racing and the Options+ productivity features. Facts only, in our own words; no app
code is copied. The decoder and the full raw dumps (every message of both apps, ~3500) are kept
out of the repo in `g-lite-research/` (`proto_descriptor.py`, `ghub_proto_schemas.txt`,
`optplus_proto_schemas.txt`). Regenerate a schema with
`python proto_descriptor.py <agent.exe> logi/protocol/<name>.proto`.

G HUB has 90 schemas, Options+ 74 (36 of them Options+-only: crown, multiroller, flow,
force_sensing, haptics, right_sight, touchpad, radial_menu, presenter, disable_keys, ...).

Related, already written up: profiles and the 0x8102 tag store in
[`../f8102-tag-store.md`](../f8102-tag-store.md), the 0x1B05 FKC remap preset in
[`../f1b05-input-preset.md`](../f1b05-input-preset.md), and the shipped device capability tables
in [`../app-device-descriptors.md`](../app-device-descriptors.md).

## Shared value types (`util.proto`)

```
Color      { 1 RGBA rgba, 2 HSV hsv, 3 string hex, 4 string tag }
Color.RGBA { 1 float red, 2 float green, 3 float blue, 4 float alpha }   # each 0.0-1.0
Color.HSV  { 1 float hue, 2 float saturation, 3 float value, 4 float alpha }
Time       { 1 ms, 2 s, 3 min, 4 hours, 5 days (all uint32), 6 uint64 date_time }
Enable { 1 bool enabled }   BoolValue { 1 bool value }
```

## Index

- [lighting.md](lighting.md) - firmware (onboard) and software (overlay) lighting, effects, zones
- [mouse.md](mouse.md) - mouse settings, DPI/sensitivity, report rate, scroll wheel, crown, surface tuning, switches
- [keyboard.md](keyboard.md) - layouts, G-keys, disable keys/controls, game mode
- [macros.md](macros.md) - the macro model
- [audio.md](audio.md) - headset/speaker EQ, sidetone, mixer, microphone, Centurion
- [device-settings.md](device-settings.md) - power/battery, wireless, report rate, pairing, multihost, DFU, device mode
- [productivity.md](productivity.md) - Options+: flow, force sensing, haptics, right sight, touchpad, radial menu, presenter, smartshift
- [sim-racing.md](sim-racing.md) - wheels, pedals, shifter/handbrake, TrueForce, RPM, response curves
- [webcam.md](webcam.md) - webcam image/exposure/pan-tilt-zoom settings
