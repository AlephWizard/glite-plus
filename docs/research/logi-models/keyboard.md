# Keyboard

`keyboard.proto` (both apps) is mostly enums (layout, G-key layout, size) plus the small
keyboard-wide settings. Per-key remaps live in the 0x1B05 FKC model
([`../f1b05-input-preset.md`](../f1b05-input-preset.md)); analog in
[`../f8102-tag-store.md`](../f8102-tag-store.md).

```
Keyboard.Layout: US=1 INTERNATIONAL=2 UK=3 GERMAN=4 FRENCH=5 RUSSIAN=6 NORDIC=7 KOREAN=8
  JAPANESE=9 CHINESE=10 SWISS=11 TURKISH=12 SPANISH=13 ITALIAN=14 THAI=15 INTERNATIONAL_2=16
  BELGIAN=17 PORTUGUESE=18 PORTUGUESE_BRAZILIAN=19 ARABIC=20 UKRAINIAN=21 HUNGARY=22 CZECH=23
  FARSI=24 RUSSIAN_ISO=25 BIJOY=26 JAPANESE_INTERNATIONAL=27 KOREAN_ANSI=28 GERMAN_GS_CERTIFIED=29
  CROATIAN_SLOVENIAN=30 CZECH_SLOVAKIAN=31 HINDI=32 BULGARIAN=33 HEBREW=34 GREEK=35
Keyboard.GKeyLayout: GKEY_LEFT_COLUMN_5=1 GKEY_LEFT_COLUMN_5_TOP_ROW_4=2 GKEY_LEFT_COLUMN_6=3
  GKEY_FUNCTION_KEYS_ROW_12=4
Keyboard.KeyboardSize: SIZE_60=1 SIZE_TKL=2 SIZE_FULL=3 SIZE_75=4 SIZE_98=5
```

Settings:

```
FnInverted      { 1 bool inversion_state, 2 bool default_state, 3 host_index, 4 capability_mask }
GameMode        { 1 bool enabled, 2 bool locked }
GameModeSupport { 1 bool supported, 2 bool lock_supported }
DisableKeys     { 1 repeated uint32 hid_usages, 2 max_disabled_keys, 3 repeated uint32 static_usages }
DisableControls { 1 string preset_id }                 DisableControlsPreset { 1 repeated uint32 controls }
```

`DisableKeys.hid_usages` is the set of HID usage codes the Game-mode key disables (a free list up
to `max_disabled_keys`, plus always-disabled `static_usages`). `DisableControls` points to a
preset of control ids to disable. These are the keyboard-level settings that sit beside the FKC
remaps in a profile; G-Lite handles the equivalents in `GameMode.cs` / `KeyBindings.cs`.

## Options+ disable-keys (productivity keyboards)

A fixed set of toggles rather than a free usage list:

```
DisableKeysCapabilities { winKey, insertKey, scrollLockKey, numLockKey, capsLockKey }   (bools)
DisableKeysSettings     { disableWinKey, disableInsertKey, disableScrollLockKey,
                          disableNumLockKey, disableCapsLockKey }
```
