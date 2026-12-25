# Options+ productivity features

Options+-only protos, for MX/productivity devices. G-Lite does not target these; recorded for
completeness. (The crown and multiroller are in [mouse.md](mouse.md); backlight/disable-keys in
[lighting.md](lighting.md)/[keyboard.md](keyboard.md).)

## Force sensing (force-sensitive buttons, e.g. MX Creative)

```
ButtonForceSensingCapability { button_index, min_force, default_force, max_force, high_force,
  bool force_change_capability, bool layer_config_capability, num_thresholds, default_l2_force }
ButtonForceSensing  { button_index, current_force }            # the saved per-button force
ButtonLayerConfig   { button_index, bool layer1_enabled, bool layer2_enabled }
ForceSensingSettings { repeated ButtonForceSensing }   LayerConfigSettings { repeated ButtonLayerConfig }
```

A button has two force thresholds (L1/L2) giving a two-layer press; `current_force` is the saved
L1 threshold between min and max.

## Haptics

```
HapticSettings { 1 bool is_global_haptics_enabled, 2 map<string,EventSourceSetting> event_source_settings,
                 3 uint32 haptic_feedback_level, 4 bool is_power_save_enabled }
HapticFeedbackLevel { level_name, uint32 value }   HapticWaveForm { name, uint32 id }
BreathingExercises { exercise_id, waveform_id, no_of_cycles }
```

## Touchpad

```
touchpad.Settings { look_up_trigger, is_look_up_enabled, secondary_click_trigger,
  is_secondary_click_enabled, is_tap_to_click_enabled, click_threshold, tracking_speed,
  scroll_direction, is_smooth_scroll_enabled, scrolling_speed, drag_drop_trigger,
  is_horizontal/vertical_scroll_enabled, is_zoom_two_fingers_enabled, PointerSettings, ... }
PointerSettings { uint32 min, uint32 max, double cur }
```

## Flow (cross-computer control)

```
flow.Config { 1 bool on, 2 bool hot_corners, 3 bool control_key, ... }
PeerStatus.HostConfig { channel, keyboard_channel, string id, bool enabled, bool connected }
DeviceLocation { device_channel, self_channel }   Discover { tries, timeout }
```

## Presenter (Spotlight)

```
presenter.Settings { int32 capabilities, bool time_alert, bool battery_alert, bool connection_alert,
                     int32 vibration_intensity }
VibrationInfo { duration, intensity, bool presentation_alert, device_id }
```

## Radial menu

```
ShowMenu { ButtonState (PRESS=0/RELEASE=1), slot_id, button_name }
RadialMenuScaleParams { int32 scale_percents }
RadialMenuEventType: SHOWN=1 DISMISSED=2 ACTION_EXECUTED=3 HOVERED=4 ANALOG_VALUE_LIMIT_REACHED=5
```

## Coupled easy-switch (one wheel/keyboard switching several devices together)

```
CoupledSwitchCompatibleDevices { bool toggle, bool lead_need_fw_update, repeated Device devices,
  string lead_serial_number }   Device { device_id, device_serial_number, bool linked, bool need_fw_update }
LinkDeviceInfo { bool link, follow_device_id, lead_serial_number }
```

## Right Sight (auto-framing install state)

`right_sight.Status`/`ConditionDetail` are install/dependency-download states, not device settings
(the actual auto-framing is `webcam.Webcam.CropSettings.right_sight` / `AutoFraming`).
