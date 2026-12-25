# Sim racing (wheels, pedals, shifter/handbrake)

`wheel`, `pedals`, `gear_stick`, `rs_shifter_handbrake`, `rpm_indicator`, `axis_response_curve`
protos. G-Lite does not support these yet; this is the model if it ever does. Ranges are
`util.RangeInt`/`RangeFloat`; `flags` is a bitfield the schema does not name.

## Wheel (`wheel.proto`)

```
WheelSettings { 1 wheel_aperture, 2 wheel_sensitivity, 3 center_spring_strength,
  4 bool use_center_spring_strength, 5 wheel_damping, 6 RangeFloat torque_limit,
  7 FfbFilter ffb_filter, 8 uint32 flags, 9 string wheel_sensitivity_preset }
FfbFilter { 1 bool filter_enabled, 2 bool auto_mode_available, 3 bool auto_mode_enabled, 4 filter_value }
TrueForceSettings { 1 device_id, 2 Number tf_gain, 3 Number kf_gain, 4 Enable game_control }
PaddlesSettings { 1 left_paddle_index, 2 left_paddle_report_index, 3 right_paddle_index,
  4 right_paddle_report_index, 5 int32 bite_point, 6 bool use_combined_pedals }  (axis.Id)
DualClutch { 1 bool enabled, 2 RangeInt bite_point, 3 bool inverted }
OnboardRPMPatterns { 1 uint32 count, 2 repeated Color default_colors }
```

## Pedals (`pedals.proto`)

```
PedalSettings { 1 accelerator_sensitivity, 2 brake_sensitivity, 3 clutch_sensitivity,
  4 bool use_combined_axes, 5 brake_force, 6 uint32 flags, 7/8/9 *_sensitivity_preset (string) }
PortInfo.PortType: ACCELERATOR=1 LOAD_CELL_BRAKE=2 CLUTCH=3 HALL_SENSOR_BRAKE=4
PortInfo.PortStatus: CONNECTED_AND_WORKING=0 EMPTY=1 ERROR_WRONG_PEDAL_CONNECTED=2 CONNECTED_WITH_ERROR=3
BrakeForce { 1 uint32 current_kg_load, 2 uint32 max_kg_load }
```

## Gear stick / shifter / handbrake

```
gear_stick.Mapping { gear_id, index }   Id: REVERSE=1 FIRST=2 ... SEVENTH=8
rs_shifter_handbrake.Settings { 1 shift_sensitivity, 2 handbrake_actuation, 3 handbrake_sensitivity,
  4 uint32 flags, 5 string handbrake_sensitivity_preset }
rs_shifter_handbrake.Mode.Type: SHIFTER=1 HANDBRAKE=2 DIGITAL_HANDBRAKE=3
```

## RPM LED indicator (`rpm_indicator.proto`)

```
Capabilities { 1 LedType (RGB888=1/MONO8=2/MONO1=3), 2 led_count, 3 mode_count }
DisplayMode.Mode: DIRECT=1 INOUT=2 OUTIN=3 LEFTTORIGHT=4 RIGHTTOLEFT=5 CUSTOM_1..5=6..10
RpmLed { 1 bool mono1, 2 uint32 mono8, 3 uint32 rgb888 }   LedColor { index, count, repeated RpmLed }
RpmLedDeviceInfo { profiles_count, profiles_start_index, max_name_length, LedType, led_count,
  repeated string pattern_names }
```

## Axis response curves (`axis_response_curve.proto`)

```
Point { uint32 x, uint32 y }
ResponseCurve { 1 uint32 axis_index, 2 repeated Point points }
AxisInfo { axis_index, hid_page, hid_usage, axis_resolution, points_count, max_point_count, Properties }
Sensitivity { axis_id, uint32 value }   EditorSettings { CurveType curve, axis.DeadZone dead_zone }
```
