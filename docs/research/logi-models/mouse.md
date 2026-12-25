# Mouse

`mouse.proto` (both apps), plus `report_rates`, `scroll_wheel`, `surface_tuning`,
`swappable_switches` (G HUB) and `crown`, `multiroller` (Options+).

## DPI

```
Dpi.Table         { 1 repeated uint32 levels, 2 default_dpi, 3 shift_dpi, 4 active_dpi }
Dpi.AdvancedEntry { 1 bool disabled, 2 bool asymmetric, 3 dpi, 4 dpi_x, 5 dpi_y, 6 lod }
Dpi.AdvancedTable { 1 map<uint32,AdvancedEntry> entries, 2 default_index, 3 shift_index,
                    4 bool advanced_enabled }
Dpi.State  { 1 device_id, 2 dpi, 3 dpi_y, 4 dpi_index, 5 bool shifted, 6 lod, 7 bool asymmetric }
Dpi.Shift.State { 1 bool enabled, 2 active_dpi, 3 shift_dpi, 4 active_index, 5 shift_index }
```

Capability (`Dpi.Info`): `1 Range, 2 Levels, 3 Ranges(per-axis), 4 Values(values_x/values_y),
5 default_dpi, 6 default_dpi_y, 7 default_lod, 8 supports_asymmetric, 9 supports_lod,
10 supports_tuning, 11 effective_dpi_version`. `Dpi.Info.Range { 1 min, 2 max, 3 steps,
4 max_levels }`. DPI direction enum X=0, Y=1.

DPI sensor tuning (per-surface correction): `Dpi.Tuning { 1 int32 dpi_correction, 2 direction,
3 int32 delta, 4 status }`, type HARDWARE=0/SOFTWARE=1; `Dpi.Correction { id, name, tuning,
tuning_y, source_dpi, source_mouse_name }` and `Dpi.Correction.Basic { correction_x, correction_y }`.
DPI LED indicator: `Dpi.Indicator.Led { 1 zone_type, 2 map<uint32,Color> steps }`.

## The saved mouse card

```
mouse.Settings { 1 report_rates.ReportRate report_rate, 2 Dpi.Table dpi_table,
                 3 Dpi.AdvancedTable advanced_dpi_table, 4 string correction_id,
                 5 Dpi.Correction.Basic basic_correction }
mouse.AngleSnapping { 1 bool value }
mouse.Info { 1 report_rates.ReportRates, 2 Dpi.Info dpi_info, 4 mode_status_config,
             5 bool is_bunny_hopping_supported }
```

## Report rate

```
ReportRate  { 1 uint32 value, 2 uint32 wireless_rate, 3 device_id }
ReportRates { 1 repeated uint32 rates, 2 repeated uint32 wireless_rates }   # the supported sets
```

## Scroll wheel / SmartShift

```
ScrollWheelPreset { 1 auto_disengage_speed, 2 bool smartshift,
                    3 WheelMode mode (RATCHET=0, FREESPIN=1), 4 tunable_torque }
ScrollWheelSupport { 2 max_tunable_torque, 3 Smartshift { min, max, step } }
crown.Settings -> CrownMode { ratchet: FREEWHEEL=1 / RATCHET=2 }   # MX Master crown
```

## Surface tuning (speed-based sensor calibration)

```
Surface { uid, Type (PRESET_FACTORY=1, PRESET_HARD=2, PRESET_SOFT=3, CUSTOM=4), name, tuned, active }
Surfaces { repeated Surface, double min_speed, double max_speed }
Speed { double current, Suggestion (GOOD=1, SLOWER=2, FASTER=3) }
Event { uid, State (TUNING=1, SUCCESS=2, ABORTED=3, FAILED=4), Speed, double progress }
```

## Swappable switches

```
Capabilities { 1 bool supports_swappable_switches, 2 repeated SwitchType supported_switch_types }
SwitchType: ANALOG_POSITIVE_POLARITY=1 ANALOG_NEGATIVE_POLARITY=2 ANALOG_GENERIC=4 GALVANIC=8
  ANALOG_ANY=7 (bit flags)
```

## Multiroller (Options+, e.g. MX Master multi-roller)

```
MultiRollerCapabilities { num_rollers, num_physical_rollers, apply_same_settings_to_all_rollers,
                          repeated RollerCapabilities { roller_id, min_speed, max_speed } }
RollerMode { roller_id, ReportingMode (NATIVE=0, DIVERTED=1) }
RollerSettings { roller_id, Direction (NORMAL=0, INVERTED=1), current_speed }
```
