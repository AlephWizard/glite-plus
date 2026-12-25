# Webcam

`webcam.proto` (G HUB, e.g. the StreamCam / Brio). Most values are a `Webcam.Setting`
(value with auto/min/max/default); G-Lite does not support webcams, this is the model only.

```
Webcam.CameraSettings { priority, bool hdr, fov, pan, tilt, roll, zoom, exposure, iris, focus,
                        AudioMode audio_mode, bool stabilization }   (pan..focus are Setting)
Webcam.VideoSettings  { anti_flicker, brightness, contrast, hue, saturation, sharpness, gamma,
                        color, white_balance, gain }
Webcam.ImageSettings  { brightness, contrast, saturation, sharpness, tint, vibrance, white_balance,
                        temperature_compensation, bool manual_card }
Webcam.ExposureSettings { exposure, exposure_compensation, gain, bool hdr, AutoExposurePriority, manual_card }
Webcam.FocusSettings  { focus, bool manual_card }
Webcam.CropSettings   { pan, tilt, zoom, fov, bool show_mode, bool manual_card, RightSight, AutoFraming }
Webcam.MicrophoneSettings { AudioMode, audio.Volume volume, AudioLibraryMode, AudioNoiseSuppression }
```

Each is a separate `cards.Card` setting (fields 28/29/58/59/60/61/64 in `Card`), so a webcam
profile is a set of these cards. `RightSight`/`AutoFraming` are the auto-pan-tilt-zoom features
(also exposed standalone in Options+ `right_sight.proto`).
