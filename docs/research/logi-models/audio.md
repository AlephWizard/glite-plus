# Audio: headsets, speakers, microphones

`audio.proto`, `microphone.proto`, `centurion.proto`. These map to G-Lite's `HeadsetPage`,
`CenturionPage`/`A50X`/`ProX2`, `MicPage` and the EQ views.

## Equalizers

Several EQ shapes, one per device class. Gains are floats (dB) except Centurion (int32):

```
Equalizer   { 1 repeated float simple, 2 repeated float advanced, 3 Device (HEADSET=1/SPEAKER=2),
              4 Type (NONE=1/SIMPLE=2/ADVANCED=3), 5 name, 6 tag, 7 id, 8 source_id }
ProEqualizer{ 1 repeated float bands, 2 Device, 3 Type (PRO=2), ... }
CenturionEqualizer { 1 repeated int32 gains, 2 Device, 3 Type (CENTURION=2), ... }
CenturionProEQ { Type ONBOARD=2 }
```

`UnifiedEqualizer` is the newer umbrella (EqualizerType STANDARD/PRO/CENTURION/CENTURION_PRO/
CENTURION_ADVANCED_PARAMETRIC):

```
UnifiedEqualizer.Setting   { 1 DisplayType, 2 repeated Parameter parameters }
UnifiedEqualizer.Parameter { 1 ParameterType, 2 repeated float data }
DisplayType: SIMPLE_2_BANDS=1 ADVANCED_10_BANDS=2 PRO_5_BANDS=3 PARAMETRIC=4 PARAMETRIC_FACTORY=5
  GRAPHICAL=6 GRAPHICAL_FACTORY=7 XY=8 XY_FACTORY=9
ParameterType: GAINS=1 FREQUENCIES=2 Q_FACTORS=3 ONBOARD_INDEX=4 PRE_EQ_GAIN=5 XY_POSITION=6
```

So the saved EQ is a list of (ParameterType -> float array): a 10-band advanced EQ is
`GAINS: [10 floats]`; a parametric EQ adds `FREQUENCIES`, `Q_FACTORS` and an `ONBOARD_INDEX` for
the device slot. The Centurion advanced-parametric EQ has per-audio-path instances
(HEADSET_MIC, GAME_IN, VOICE_IN, STREAM_OUT, BT_IN).

## Volume, sidetone, surround

```
Volume { 1 bool muted, 2 float gain, 3 Channel (OUTPUT=1/INPUT=2/SIDETONE=3/BASS=4), 4 step, 5 steps }
Acoustics { 1 SurroundSound surround, 2 AutomaticNoiseReduction anr, 3 Volume sidetone,
            4 Volume subwoofer_bass_level }
SurroundSound { 1 repeated ChannelVolume, 2 Enabled (ON=1/OFF=2), 3 Mode (DOLBY=1/DTS=2),
                4 DTSSettings dts, 5 DolbySettings dolby }
DTSSettings { dts_version (HEADSET=1/SPEAKER=2), headset_room (DTS_STANDARD=1, FPS=2,
              SIGNATURE_STUDIO=3, HX2E_*=11..13), stereo_mode, speaker_room (GAMING=1/MOVIE=2) }
```

## Microphone

```
microphone.Settings { 1 bool blue_voice_enabled, 2 bool blue_voice_2_enabled, 3 bool logi_voice_enabled,
                      4 PolarPattern.Support polar_pattern, 5 MicrophoneGain, 6 bool automatic_gain_control }
PolarPattern { 1 map data, 2 active_pattern }
MicrophonePreset { 1 Logivoice.Parameters logivoice, 2 PolarPattern polar_pattern, 3 bool auto_gain }
MixerMic { 2 NoiseGateSetting noise_gate }
```

Logivoice is a DSP chain of blocks: `Logivoice.Blocks.Block.Type = MAX_OUT_LEVEL=1 MIC_EQ=2
HIGH_PASS_FILTER=3 LIMITER=4 DEPOPPER=5 DEESSER=6 COMPRESSOR=7 NOISE_GATE=8 NOISE_REDUCTION=9
AI_DENOISER=10`, each with its own parameter message (NoiseReduction, NoiseGate, Compressor,
Limiter, HighPassFilter, BandReduction).

## Centurion onboard profiles (`iprofile.proto`)

The Centurion headsets store EQ/settings as named onboard profiles (iProfile, HID++ 0xC0004):

```
iprofile.Data { 1 string uuid, 2 uint32 checksum, 3 string profile_id }
OnboardProfileState { Type (ONBOARD=1/VOLATILE=2), State (INACTIVE=1/ACTIVATING=2/ACTIVE=3),
                      profile_id, profile_name }
OnboardStoreRequest { profile_id, profile_name, bool activate_profile }
OnboardProfileNameUpdate.Profile { id, name }
```

So a saved Centurion profile is identified by uuid + a uint32 checksum; storing one optionally
activates it. See `docs/protocol.md`/`docs/research/a50x.md` for the HID++ transport.

## Centurion (the station headsets)

`centurion.proto` is device/firmware info rather than settings: `Hardware.Info` (DeviceSide
LEFT/RIGHT, WiFiRegion), `Firmware.Info` with per-component `Type` (MAIN_MCU, AUDIO, BLUETOOTH,
WIFI, DSP, CHARGING, BATTERY, ...) and `Location` (LOCAL / REMOTE_1..3 for OTA), and
`FactoryReset`. The audio settings for these come through the `audio.proto` Centurion EQ/mixer
types above. See `docs/research/a50x.md` and `prox2.md` for the transport.
