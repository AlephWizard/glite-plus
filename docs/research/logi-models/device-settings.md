# Device settings: power, wireless, pairing, DFU

`wireless`, `device_mode`, `multihost`, `pairing`, `dfu` protos, plus battery/charge fields from
`devices.proto`. Report rate is in [mouse.md](mouse.md).

## Wireless and power

```
wireless.Capabilities { 1 bool supports_2khz, 2 bool supports_bluetooth, 3 bool wireless_dfu,
                        4 bool bt_host_info }
wireless.Wireless { 1 State (DISCONNECTED=1/CONNECTED=2/WIRED=3), 2 BusType (USB=1/UNIFYING=2/BLUETOOTH=3) }
wireless.Wireless.ReportRate { 1 repeated uint32 rate_list, 2 uint32 report_rate }
```

G HUB estimates battery drain from the current config (useful to know which settings the firmware
treats as power-relevant):

```
Power.Consumption.Update { 1 firmware_lighting.Effects lighting, 2 Brightness {supported, value},
  3 bool dpi_lighting_off, 4 int32 report_rate, 5 float audio_gain, 6 ModeStatus.HybridType hybrid_type }
Power.Consumption { 1 float value, 2 Details, 3 bool use_mw }
```

## Battery and charging (`devices.proto` capability flags)

`has_battery_status` (field 31), `chargepad_compatible` (42), `is_chargepad` (2),
`has_battery_eco_mode` (82), `multi_battery_support` (59, `wireless.MultiBatterySupport`),
`charge_control` (`devices.ChargeControl`), `battery_protection`. Lighting has
`low_battery_effect` and `has_limited_low_battery_effects`; the low-battery lighting source is
`Lighting.Mode.Source.LOW_BATTERY_WARNING=3` (other sources: BATTERY_INDICATOR=7,
DEVICE_INACTIVITY=4, MACHINE_SLEEP=5, ACTUATION_POINT=14, ...).

## Device mode and multihost

```
device_mode.Capabilities { 1 bool hardware_control, 2 bool software_control, 3 uint32 mode_count }
device_mode.Status { device_id, mode_id }
multihost.Request.Control { ACQUIRE=1 / RELEASE=2 }   State { bool in_control, BehaviorType }
```

## Pairing

```
pairing.Pairing { receiver_id, device_id, device_model, Method, Result }
Method: STANDARD=1 UNIFYING=2 DUAL=3   Result: IN_PROGRESS=1 SUCCESS=2 (+ FAILURE_* as -1..-5)
Paired.Info.ConnectionType: LIGHTSPEED=1
```

## DFU backup: the device NV features

Before a firmware update G HUB reads and stores the device's non-volatile state; `dfu.BackupData`
names exactly which HID++ features hold it:

```
dfu.BackupData {
  4 bytes feature_8100_data                                  # 0x8100 onboard profiles (raw)
  5 Feature1300Data { battery_led, profile_led, dpi_led }    # 0x1300 LED control
  6 Feature807xData { bool bootup_enabled }                  # 0x8070/0x8071 startup effect on/off
  7 Feature0108Data { shutdown_timer, shallow_sleep_timer, deep_sleep_timer (util.Time) }  # sleep timers
  1 uint64 time, 2 serial_number, 3 old_firmware_version
}
```

So the sleep/shutdown timers live in a 0x0108-style feature as three `util.Time` values, the
startup-effect on/off is a single bool in 0x807x (G-Lite's `StartupEffect.cs` territory), and the
LED indicators (battery/profile/DPI) are 0x1300. `dfu.Start.Blocker`/`Warning` enumerate the
update preconditions (battery level, USB vs BT, receiver, earbuds-in-case, ...).

## Bunny hopping (`bunny_hopping.proto`)

`BunnyHopping { 1 uint32 timeout, 2 bool enabled }` -- the anti-bunny-hop input filter, a profile
card (Card field 68, ProfileDirectory.Entry field 12). A single timeout plus on/off.

## Device types (`devices.proto`)

```
Device.Type: KEYBOARD=1 MOUSE=2 HEADSET=3 STEERING_WHEEL=4 PEDALS=5 HID_DEVICE=6 CHARGE_PAD=7
  SPEAKER=8 CAMERA=9 MICROPHONE=10 ILLUMINATION_LIGHT=11 EARBUDS=12 ADAPTER=13 COMBO=14
  RS_SHIFTER_HANDBRAKE=15 H_SHIFTER=16 AUDIO_BASE_STATION=17 CHARGE_DOCK=18
```
