# Logitech device facts, extracted from LGS, G HUB and Options+

What each of Logitech's own apps knows about the devices it supports, pulled from
the device descriptors they ship on this machine. Facts only (identification,
capabilities, lighting, onboard support), for reference when adding devices to G-Lite.

Generated from the installed apps; not hand-edited. The extraction method and the
generator script are kept outside this repo, in `g-lite-research/` (`method.md`,
`app-device-descriptors.py`). G HUB 150 devices, Options+ 191, LGS 48. About 20 of the
newest files are unreleased (NPI) devices whose descriptor keys Logitech does not serve,
so they are absent; `method.md` lists them.

Related notes: onboard-profile byte layouts in [`omm/`](omm/README.md); LGS model aliases and
HID usage in [`lgs-manifest-inventory.md`](lgs-manifest-inventory.md); the device route map in
[`device-map.md`](device-map.md); vendor software overview in [`vendor-software.md`](vendor-software.md).


## G HUB devices

Gaming devices, from G HUB's `core` depot. 150 devices.

### Mouse (43)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| G102 | g203 | 046D:C084 | wired/other | MOUSE_RGB_ZONAL | 1 zone | Y |  |  |  |  |
| G203 LIGHTSYNC | g203_lightsync | 046D:C092, 046D:C09D, 046D:AAFD, 046D:AB28 | wired/other | MOUSE_RGB_PER_KEY | 1 zone | Y |  |  |  |  |
| G302 | g302 | 046D:C07F, 046D:AAB5 | wired/other | MOUSE_MONO_ZONAL | 2 zones | Y |  |  |  |  |
| G303 | g303 | 046D:C080, 046D:AAB6 | wired/other | MOUSE_RGB_ZONAL | 2 zones | Y |  |  |  |  |
| G303 SHROUD EDITION | g303_wireless | 046D:409E, 046D:C097, 046D:AB11 | LS2 |  |  | Y | Y |  | g303_wireless_dfu |  |
| G304 X LIGHTSPEED | g304x | 046D:40BC, 046D:C0A7, 046D:ABE5 | LS2 |  |  | Y | Y |  | 9fc962b1-6556-4b2d-914c-279bffc6fb99 | presentSplashScreen |
| G305 | g305 | 046D:4074 | LS1 |  |  | Y | Y |  |  |  |
| G305 X SUPERLIGHT | g305_x | 046D:40BB, 046D:C0A4, 046D:B046, 046D:AB37 | LS2 | MOUSE_RGB_ZONAL | 1 zone | Y | Y |  |  | chargepadCompatible; presentSplashScreen |
| G309 LIGHTSPEED | g309 | 046D:40B1, 046D:B03C | LS2 |  |  | Y | Y |  | 336aca3f-d16d-4cb9-99fc-43dabff554f5 | chargepadCompatible; presentSplashScreen |
| G402 | g402 | 046D:C07E, 046D:AAB4 | wired/other | MOUSE_MONO_ZONAL | 1 zone | Y |  |  |  | dpiLighting |
| G403 | g403_wired | 046D:C083 | wired/other | MOUSE_RGB_ZONAL | 2 zones | Y |  |  |  |  |
| G403 | g403_wireless | 046D:405D, 046D:C082 | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  |  |  |
| G403 HERO | g403_hero | 046D:C08F, 046D:AAF2 | wired/other | MOUSE_RGB_ZONAL | 2 zones | Y |  |  | g403_hero_dfu |  |
| G502 | g502_core | 046D:C07D, 046D:AAB3 | wired/other | MOUSE_MONO_ZONAL | 1 zone | Y |  |  |  | dpiLighting |
| G502 | g502_spectrum | 046D:C332 | wired/other | MOUSE_RGB_ZONAL | 2 zones | Y |  |  |  | dpiLighting |
| G502 HERO | g502_hero | 046D:C08B, 046D:AAE6 | wired/other | MOUSE_RGB_ZONAL | 2 zones | Y |  |  | g502_hero_dfu | dpiLighting |
| G502 LIGHTSPEED | g502_wireless | 046D:C08D, 046D:407F, 046D:AAEF | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  |  | dpiLighting; chargepadCompatible |
| G502 X | g502x | 046D:C099 | wired/other |  |  | Y |  |  |  | presentSplashScreen |
| G502 X LIGHTSPEED | g502x_lightspeed | 046D:C098, 046D:409F, 046D:AB12 | LS2 |  |  | Y | Y |  |  | chargepadCompatible; presentSplashScreen |
| G502 X PLUS | g502x_plus | 046D:C095, 046D:4099, 046D:AB0B | LS2 | MOUSE_RGB_PER_KEY | 2 zones | Y | Y |  |  | chargepadCompatible; presentSplashScreen |
| G502 X PLUS MILLENNIUM FALCON™ | g502x_wl | 046D:C09E, 046D:40B2, 046D:ABD2 | LS2 | MOUSE_RGB_PER_KEY | 2 zones | Y | Y |  |  | chargepadCompatible; presentSplashScreen |
| G600 | g600 | - | wired/other | MOUSE_RGB_ZONAL | 1 zone | Y |  |  |  |  |
| G602 | g602 | 046D:C537 | wired/other |  |  | Y | Y |  |  |  |
| G603 | g603 | 046D:406C | LS1 |  |  | Y | Y |  |  |  |
| G604 LIGHTSPEED | g604 | 046D:4085, 046D:B024 | LS1 |  |  | Y | Y |  | g604_dfu | presentSplashScreen |
| G703 | g703 | 046D:C087, 046D:4070 | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  |  | chargepadCompatible |
| G703 LIGHTSPEED | g703_hero | 046D:C090, 046D:4086, 046D:AAF6 | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  | g703_hero_dfu | chargepadCompatible |
| G705 | g705 | 046D:C096, 046D:B02E, 046D:AB10, 046D:409D | LS2 | MOUSE_RGB_PER_KEY | 2 zones | Y | Y |  |  | presentSplashScreen |
| G900 | g900 | 046D:C081, 046D:4053, 046D:AABA | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  |  | dpiLighting; maskableZones |
| G903 | g903 | 046D:C086, 046D:4067, 046D:AAD8 | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  | g903_dfu | dpiLighting; chargepadCompatible; maskableZones |
| G903 LIGHTSPEED | g903_hero | 046D:C091, 046D:4087, 046D:AAF7 | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  | g903_hero_dfu | dpiLighting; chargepadCompatible; maskableZones |
| MX518 | mx518 | 046D:C08E | wired/other |  |  | Y |  |  |  |  |
| PRO | pro_mouse | 046D:C085 | wired/other | MOUSE_RGB_ZONAL | 1 zone | Y |  |  |  |  |
| PRO 2 LIGHTSPEED | pro_2_wireless_mouse | 046D:C09A, 046D:40A8, 046D:AB1B | LS2 | MOUSE_RGB_ZONAL | 1 zone | Y | Y |  | da57e425-427d-4c55-84f4-bdc13471f298 | chargepadCompatible; maskableZones; presentSplashScreen |
| PRO HERO | pro_mouse_hero | 046D:C08C, 046D:AAE7 | wired/other | MOUSE_RGB_ZONAL | 1 zone | Y |  |  | pro_mouse_hero_dfu |  |
| PRO WIRELESS | pro_wireless_mouse | 046D:C088, 046D:4079, 046D:AADF | LS1 | MOUSE_RGB_ZONAL | 2 zones | Y | Y |  | pro_wireless_mouse_dfu | dpiLighting; chargepadCompatible; maskableZones |
| PRO X SUPERLIGHT | pro_x_wireless_mouse | 046D:C094, 046D:4093, 046D:AB00 | LS2 |  |  | Y | Y |  | pro_x_wireless_mouse_dfu | chargepadCompatible |
| PRO X SUPERLIGHT 2 | pro_x_2_wireless_mouse | 046D:C09B, 046D:40A9, 046D:AB1C | LS2 |  |  | Y | Y |  | 20f15041-7156-48cf-b517-25d15a18d20e | chargepadCompatible; presentSplashScreen |
| PRO X SUPERLIGHT 2 DEX | pro_x_r_wireless_mouse | 046D:40B8, 046D:C0A0, 046D:AB36 | LS2 |  |  | Y | Y |  | e6cb1509-5855-4628-8c97-7a3be9da86f8 | chargepadCompatible; presentSplashScreen |
| PRO X SUPERLIGHT 2c | pro_x_2_compact_wireless_mouse | 046D:40B7, 046D:C09F, 046D:AB35 | LS2 |  |  | Y | Y |  |  | chargepadCompatible; presentSplashScreen |
| PRO X1 SUPERSTRIKE | pro_x_1_superstrike_wireless_mouse | 046D:40CD, 046D:C0B7, 046D:ABFB | LS2 |  |  | Y | Y |  |  | chargepadCompatible; presentSplashScreen |
| PRO X2 SUPERSTRIKE | pro_x_2_superstrike_wireless_mouse | 046D:40BD, 046D:C0A8, 046D:AB39 | LS2 |  |  | Y | Y |  | 7a5f7d04-684c-4113-8e33-69bddacfefe2 | chargepadCompatible; presentSplashScreen |
| PRO X3 SUPERSTRIKE | pro_x_3_superstrike_wireless_mouse | 046D:40BE, 046D:C0A9, 046D:AB39 | LSX |  |  | Y | Y |  | 878aa6e8-aee4-44a3-b33b-373857326476 | chargepadCompatible; presentSplashScreen |

### Keyboard (34)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| G213 | g213 | 046D:C336 | wired/other | KEYBOARD_RGB_ZONAL | 1 zone |  |  |  |  |  |
| G310 | g310 | 046D:C32D, 046D:AAB3 | wired/other | KEYBOARD_MONO_ZONAL | 1 zone |  |  |  |  |  |
| G316 | g316 | 046D:C366, 046D:ABE8 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  |  | presentSplashScreen |
| G316 X | g316x | 046D:C361, 046D:ABE2 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  | cfd40118-da7c-4797-b34a-7ab0cb68ff43 | presentSplashScreen |
| G316 X 75 | g316x_ww_75 | 046D:C36A, 046D:ABED | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  |  | presentSplashScreen |
| G316 X 98 | g316x_ww_98 | 046D:C36B, 046D:ABEE | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  | ffea1ec3-d8e6-43ea-a183-e29905192aee | presentSplashScreen |
| G316 X RAPID ARENA EDITION | g316x_rapid | 046D:C375, 046D:ABF5 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones |  |  |  |  | presentSplashScreen |
| G410 | g410 | 046D:C330, 046D:AABC | wired/other | KEYBOARD_RGB_PER_KEY | 1 zone | Y |  |  |  |  |
| G413 | g413 | 046D:C33A | wired/other | KEYBOARD_MONO_ZONAL | 1 zone |  |  |  |  |  |
| G512 | g512_se | 046D:C342 | wired/other | KEYBOARD_RGB_PER_KEY | 1 zone |  |  |  |  |  |
| G512 X 75 | g512_x_75 | 046D:C35F, 046D:ABE0 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  | a4df6ee7-2510-407a-8a76-8558498e99e5 | mstateSupport; presentSplashScreen |
| G512 X 98 | g512_x_98 | 046D:C360, 046D:ABE1 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  | c0262f8c-74e8-48bb-962c-6a9be68a0d16 | mstateSupport; presentSplashScreen |
| G513 | g513 | 046D:C33C, 046D:AADC | wired/other | KEYBOARD_RGB_PER_KEY | 1 zone | Y |  |  |  |  |
| G515 LIGHTSPEED TKL | g515_ls_tkl | 046D:C355, 046D:B389, 046D:ABD5, 046D:40B4 | LS2 | KEYBOARD_RGB_PER_KEY | 2 zones | Y | Y |  | g515_ls_tkl_keyboard_dfu | presentSplashScreen |
| G515 RAPID TKL | g515_tkl_rapid | 046D:C363, 046D:ABE3 | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones | Y |  |  |  | presentSplashScreen |
| G515 TKL | g515_tkl | 046D:C358, 046D:ABD8 | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones | Y |  |  | g515_tkl_keyboard_dfu | presentSplashScreen |
| G517 LIGHTSPEED TKL | g517_ls_tkl | 046D:C35A, 046D:B390, 046D:40B9, 046D:ABDA | LS2 | KEYBOARD_RGB_PER_KEY | 2 zones | Y | Y |  |  | mstateSupport; presentSplashScreen |
| G610 | g610 | 046D:C338, 046D:C333, 046D:AACD | wired/other | KEYBOARD_MONO_PER_KEY | 2 zones |  |  |  |  |  |
| G613 | g613 | 046D:4065, 046D:AACD | LS1 |  |  |  | Y | Y |  |  |
| G713 | g713 | 046D:AB16, 046D:C348 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  | Y | g713_dfu | mstateSupport; presentSplashScreen |
| G715 | g715 | 046D:C347, 046D:B368, 046D:AB15, 046D:40A2 | LS2 | KEYBOARD_RGB_PER_KEY | 3 zones | Y | Y | Y | g715_dfu | mstateSupport; presentSplashScreen |
| G810 | g810 | 046D:C331, 046D:C337, 046D:AABD, 046D:AACC | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones |  |  |  |  |  |
| G815 | g815 | 046D:C33F | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones | Y |  | Y |  | mstateSupport |
| G910 | g910 | 046D:C32B, 046D:C335 | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones |  |  | Y |  | mstateSupport |
| G915 | g915 | 046D:407C, 046D:C33E, 046D:AAE3, 046D:B354 | LS2 | KEYBOARD_RGB_PER_KEY | 2 zones | Y | Y | Y | g915_dfu | mstateSupport; presentSplashScreen |
| G915 TKL | g915_tkl | 046D:C343, 046D:408E, 046D:B35F, 046D:AAFB | LS2 | KEYBOARD_RGB_PER_KEY | 2 zones | Y | Y | Y | g915_tkl_dfu | mstateSupport |
| G915 X | g915_x | 046D:C359, 046D:ABD9 | wired/other | KEYBOARD_RGB_PER_KEY | 3 zones | Y |  |  |  | mstateSupport; presentSplashScreen |
| G915 X LIGHTSPEED | g915_x_ls | 046D:C356, 046D:B38A, 046D:ABD6, 046D:40B5 | LS2 | KEYBOARD_RGB_PER_KEY | 3 zones | Y | Y |  |  | mstateSupport; presentSplashScreen |
| G915 X LIGHTSPEED TKL | g915_x_ls_tkl | 046D:C357, 046D:B38B, 046D:ABD7, 046D:40B6 | LS2 | KEYBOARD_RGB_PER_KEY | 3 zones | Y | Y |  |  | mstateSupport; presentSplashScreen |
| PRO | pro_keyboard | 046D:C339, 046D:AADC | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones |  |  |  |  |  |
| PRO X 60 | pro_x_60 | 046D:C351, 046D:B37B, 046D:AB29, 046D:40AF | LS2 | KEYBOARD_RGB_PER_KEY | 2 zones | Y | Y |  | pro_x_60_keyboard_dfu | presentSplashScreen |
| PRO X TKL | pro_x_tkl | 046D:C352, 046D:B382, 046D:AB2A, 046D:40B0 | LS2 | KEYBOARD_RGB_PER_KEY | 2 zones | Y | Y | Y |  | mstateSupport; presentSplashScreen |
| PRO X TKL RAPID | pro_x_tkl_rapid | 046D:C35B, 046D:ABDB | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones | Y |  |  | 0467c4b2-2e4e-4854-b4b2-c8473bf15297 | mstateSupport; presentSplashScreen |
| PRO X2 RAPID | pro_x2_rapid | 046D:C364, 046D:ABE4 | wired/other | KEYBOARD_RGB_PER_KEY | 2 zones | Y |  |  | 106267f8-db51-4308-83fa-c317074ba17b | mstateSupport; presentSplashScreen |

### Headset (23)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| A20 X | a20_x | 046D:0B35, 046D:0B2E | wired/other | HEADSET_RGB_PER_KEY | 1 zone |  | Y |  | 54af531d-0d5e-4a05-b4d0-6c568b69cd34 | presentSplashScreen |
| A50 | a50 | 046D:0B1C, 046D:0B1A | wired/other |  |  |  | Y |  | 31c57519-4155-4492-b0c7-e0018fed3ef7 | presentSplashScreen |
| A50 X | a50_x | 046D:0B0B, 046D:0B09 | wired/other |  |  |  | Y |  | b74b0e5f-da26-4c85-94cc-252316bacac7 | presentSplashScreen |
| G325 | g325 | 046D:0B21 | wired/other |  |  |  | Y |  |  | presentSplashScreen |
| G430 | g430 | 046D:0A4D | wired/other |  |  |  |  |  |  |  |
| G431 | g431 | 046D:0A9B | wired/other |  |  |  |  |  |  |  |
| G432 | g432 | 046D:0A9C | wired/other |  |  |  |  |  |  |  |
| G433 | g433 | 046D:0A6D | wired/other |  |  |  |  |  |  | presentSplashScreen |
| G522 | g522 | 046D:0B19, 046D:0B18 | wired/other | HEADSET_RGB_PER_KEY | 1 zone |  | Y |  | 61dcbf19-df53-4ac1-8fbf-03ef427ebac6 | presentSplashScreen |
| G533 | g533 | 046D:0A66 | wired/other |  |  |  | Y |  |  |  |
| G535 | g535 | 046D:0AC4 | wired/other |  |  |  | Y |  |  | presentSplashScreen |
| G633 | g633 | 046D:0A5C | wired/other | HEADSET_RGB_ZONAL | 2 zones |  | Y |  |  |  |
| G635 | g635 | 046D:0A89 | wired/other | HEADSET_RGB_ZONAL | 2 zones |  | Y |  |  |  |
| G733 | g733 | 046D:0AB5, 046D:0AFE, 046D:0B1F | wired/other | HEADSET_RGB_ZONAL | 2 zones |  | Y |  |  | presentSplashScreen |
| G735 | g735 | 046D:0AD8 | wired/other | HEADSET_RGB_PER_KEY | 3 zones |  | Y |  |  | mstateSupport; presentSplashScreen |
| G933 | g933 | 046D:0A5B | wired/other | HEADSET_RGB_ZONAL | 2 zones |  | Y |  |  |  |
| G935 | g935 | 046D:0A87 | wired/other | HEADSET_RGB_ZONAL | 2 zones |  | Y |  |  |  |
| PRO | pro_gaming_headset | 046D:0AA7 | wired/other |  |  |  |  |  |  |  |
| PRO X | pro_71_gaming_headset | 046D:0AAA | wired/other |  |  |  |  |  |  |  |
| PRO X 2 LIGHTSPEED | pro_x2_gaming_wireless_headset | 046D:0AF7 | wired/other |  |  |  | Y |  | 9c0508de-b0c8-4204-b1bf-07046bf5853a | presentSplashScreen |
| PRO X SE ARENA EDITION | pro_71_gaming_headset_arena | 046D:0B4E | wired/other |  |  |  |  |  |  |  |
| PRO X WIRELESS | pro_71_gaming_wireless_headset | 046D:0ABA | wired/other |  |  |  | Y |  |  |  |
| PRO X3 LIGHTSPEED | pro_x3_gaming_wireless_headset | 046D:0B45 | wired/other |  |  |  | Y |  |  | presentSplashScreen |

### Steering Wheel (14)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| DRIVE | pro_base_drive | - | wired/other |  |  |  |  |  |  |  |
| G29 | g29 | 046D:C24F, 046D:AAB8 | wired/other |  |  |  |  |  | g29_dfu |  |
| G920 | g920 | 046D:C262, 046D:AAB9 | wired/other |  |  |  |  |  | g920_dfu |  |
| G923 | g923 | 046D:C26E, 046D:AAF1 | wired/other |  |  |  |  |  | g923_pc_xb_dfu |  |
| G923 | g923_ps4 | 046D:C266 | wired/other |  |  |  |  |  |  |  |
| PC RIM | pro_rim_pc | - | wired/other |  |  |  |  |  |  |  |
| PLAYSTATION RIM | pro_rim_playstation | - | wired/other |  |  |  |  |  |  |  |
| PRO | pro_racing_wheel | 046D:C272, 046D:C268, 046D:AAFF | wired/other |  |  |  |  |  | pro_racing_wheel_dfu |  |
| RS PC RIM | rs_rim_pc | - | wired/other |  |  |  |  |  |  |  |
| RS PLAYSTATION RIM | rs_rim_playstation | - | wired/other |  |  |  |  |  |  |  |
| RS XBOX RIM | rs_rim_xbox | - | wired/other |  |  |  |  |  |  |  |
| RS50 | rs50_racing_wheel | 046D:C276, 046D:AB2B | wired/other |  |  |  |  |  | rs50_racing_wheel_dfu |  |
| RS50 DRIVE | rs50_base_drive | - | wired/other |  |  |  |  |  | rs50_drive_dfu |  |
| XBOX RIM | pro_rim_xbox | - | wired/other |  |  |  |  |  |  |  |

### Pedals (2)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| PRO RACING PEDALS | pro_racing_pedals | 046D:C26A, 046D:AAEC | wired/other |  |  |  |  |  | pro_racing_pedals_dfu | presentSplashScreen |
| RS PEDALS | rs_pedals | 046D:C277, 046D:AB2C | wired/other |  |  |  |  |  |  |  |

### H Shifter (1)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| RS H-SHIFTER | rs_h_shifter | 046D:C26B, 046D:AAED | wired/other |  |  |  |  |  | rs_h_shifter_dfu | presentSplashScreen |

### Rs Shifter Handbrake (1)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| RS SHIFTER & HANDBRAKE | rs_shifter_handbrake | 046D:C278, 046D:AB2D | wired/other |  |  |  |  |  |  | presentSplashScreen |

### Microphone (9)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| Yeti | yeti_classic | B58E:9E84, 046D:0AB7 | wired/other |  |  |  |  |  |  |  |
| Yeti 2 | yeti_2 | 046D:0B3A, 046D:0B47 | wired/other |  |  |  |  |  | 5fcfb055-14a5-4851-98cb-20032608e0ee | presentSplashScreen |
| Yeti 2 | yeti_2_usb | - | wired/other |  |  |  |  |  |  | presentSplashScreen |
| Yeti GX | yeti_gx | 046D:0AFC | wired/other | MICROPHONE_RGB_PER_KEY | 2 zones |  |  |  | 4d90cf6a-6b47-4d54-985e-ac029aeb7e64 | presentSplashScreen |
| Yeti Nano | yeti_nano | 046D:0ACF | wired/other |  |  |  |  |  |  |  |
| Yeti Nano | yeti_original_nano | 046D:0AB1 | wired/other |  |  |  |  |  | yeti_original_nano_dfu |  |
| Yeti Orb | yeti_orb | 046D:0AD5 | wired/other | MICROPHONE_RGB_ZONAL | 4 zones |  |  |  | 67899afe-cf8c-4d2e-ba00-8f857c65476a | presentSplashScreen |
| Yeti X | yeti_x | 046D:0AAF, 046D:0AD1 | wired/other | MICROPHONE_RGB_ZONAL | 12 zones |  |  |  | yetix_dfu |  |
| Yeti X WoW® Edition | yeti_x_wow | 046D:0AC6, 046D:0AD2 | wired/other | MICROPHONE_RGB_ZONAL | 12 zones |  |  |  | yetix_wow_dfu |  |

### Camera (13)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| 1080p Pro | c922 | 046D:0883, 046D:0894, 046D:085C | wired/other |  |  |  |  |  |  |  |
| BRIO | brio | 046D:085E | wired/other |  |  |  |  |  |  |  |
| BRIO 4K STREAM | 4kpro | 046D:086B | wired/other |  |  |  |  |  |  |  |
| BRIO 500 | brio_500 | 046D:0943 | wired/other |  |  |  |  |  | 12c2963a-9eb9-41fa-b036-087ab39fd082 |  |
| BRIO 501 | brio_501 | 046D:0946 | wired/other |  |  |  |  |  | 61dc5dd7-7070-4cee-8ad6-8b319e88a712 |  |
| BRIO 505 | brio_505 | 046D:0919 | wired/other |  |  |  |  |  | 856ff758-4dac-4dd4-9a95-5ea6ccfcbf81 |  |
| C920 | c920 | 046D:082D, 046D:0892, 046D:08E5 | wired/other |  |  |  |  |  |  |  |
| C930n | c930n | 046D:091C | wired/other |  |  |  |  |  |  |  |
| C930s | c930s | 046D:091B | wired/other |  |  |  |  |  |  |  |
| MX Brio | brio_700 | 046D:0944 | wired/other |  |  |  |  |  | 6ed8e2d5-3a6c-445b-b162-245e59e994b7 | presentSplashScreen |
| MX Brio 705 | brio_705 | 046D:091D | wired/other |  |  |  |  |  | a66cdd1d-9e86-4b2e-a4ef-0246a9179377 | presentSplashScreen |
| Reach (StreamCam) | reach | 046D:0948 | wired/other |  |  |  |  |  |  |  |
| StreamCam | streamcam | 046D:0893 | wired/other |  |  |  |  |  |  |  |

### Illumination Light (3)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| LITRA BEAM | litra_beam | 046D:C901, 046D:B901, 046D:C902 | wired/other |  |  |  |  |  | fc0fb96e-2917-4919-814f-d1f6f17b7e0a | presentSplashScreen |
| LITRA BEAM LX | litra_beam_lx | 046D:C903, 046D:B903, 046D:C904 | wired/other | ILLUMINATION_LIGHT_RGB_PER_KEY | 2 zones |  |  |  | fc910d40-e699-460d-a0c0-9e6f2a3774c0 | presentSplashScreen |
| LITRA GLOW | litra_glow | 046D:C900 | wired/other |  |  |  |  |  |  |  |

### Speaker (1)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| G560 | g560 | 046D:0A78 | wired/other | SPEAKER_RGB_ZONAL | 4 zones |  |  |  |  |  |

### Earbuds (1)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| G FITS | g_fits | 046D:0A7B | wired/other |  |  |  |  |  | 990cd69d-53be-4a9d-ad64-586cfab9b274 | presentSplashScreen |

### Charge Pad (1)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| POWERPLAY | powerplay | 046D:405F | wired/other | MOUSEPAD_RGB_ZONAL | 1 zone |  |  |  |  |  |

### Hid Device (3)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| G413 SE / G412 SE | ni_g413_se | - | wired/other |  |  |  |  |  |  |  |
| G413 TKL SE / G412 TKL SE | ni_g413_tkl_se | - | wired/other |  |  |  |  |  |  |  |
| G435 | ni_g435 | - | wired/other |  |  |  |  |  |  |  |

### Adapter (1)

| Device | modelId | VID:PID | Receiver | Lighting category | Zones | Onboard | Battery | G-keys | FW depot | Other caps |
|---|---|---|---|---|---|---|---|---|---|---|
| RACING ADAPTER | racing_adapter | 046D:C273, 046D:AB23 | wired/other |  |  |  |  |  | racing_adapter_dfu |  |

## Options+ devices

Productivity/MX devices. 191 devices. Capability vocabulary differs from G HUB (scroll wheel, Flow, hi-res sensor, pointer speed, special keys rather than onboard/RGB).

### Mouse (67)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Ergo M575 for Business | 2b02f | 046D:B02F |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| LIFT | 2b031 | 046D:B031 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| LIFT for Business | 2b033 | 046D:B033 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| M240 Silent | 2b03a | 046D:B03A | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M240 Silent for Business | 2b03b | 046D:B03B | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M275/M280/M320/M330/M331 | 44057 | 046D:4057 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M275/M280/M320/M330/M331 | 4040 | 046D:4040 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M275/M280/M320/M330/M331 | 44058 | 046D:4058 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M325 | 44094 | 046D:4094 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M335 | 44050 | 046D:4050 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M336 / M337 / M535 | 1b016 | 046D:B016 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M336/M337/M535 | 1b014 | 046D:B014 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M500s | 8c093 | 046D:C093 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M510 | 44051 | 046D:4051 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M545/M546 | 44052 | 046D:4052 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M585/M590 | 6b01b | 046D:406B, 046D:B01B |  |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M705 | 4101b | 046D:101B |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M705 | 4406d | 046D:406D |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| M720 TRIATHLON | 6b015 | 046D:405E, 046D:B015 |  |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Mobi Fold | 2b045 | 046D:B045 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Mobi Fold for Business | 2b047 | 046D:B047 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| MX Anywhere | 41017 | 046D:1017 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| MX Anywhere 2 | 6b013 | 046D:B013, 046D:404A |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 2 | 6b018 | 046D:B018, 046D:4063 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 2 | 6b01f | 046D:B01F, 046D:4072 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 2S | 6b01a | 046D:B01A, 046D:406A |  |  | hasBatteryStatus; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 3 | 6b025 | 046D:4090, 046D:B025 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 3 for Business | 2b02d | 046D:B02D | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 3S | 2b037 | 046D:B037 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Anywhere 3S for Business | 2b038 | 046D:B038 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master | 6b012 | 046D:B012, 046D:4041 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master | 6b01e | 046D:B01E, 046D:4071 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master | 6b017 | 046D:B017, 046D:4060 |  |  | hasBatteryStatus; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 2S | 6b019 | 046D:B019, 046D:4069 |  |  | hasBatteryStatus; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 3 | 6b023 | 046D:4082, 046D:B023 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 3 B | 2b028 | 046D:B028 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 3S | 2b034 | 046D:B034 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 3S | 2b043 | 046D:B043 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 3s for Business | 2b035 | 046D:B035 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 3s for Business | 2b044 | 046D:B044 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 4 | 2b042 | 046D:B042 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Master 4 for Business | 2b048 | 046D:B048 | Y |  | hasBatteryStatus; unified_battery; flow; hasHighResolutionSensor; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Vertical | eb020 | 046D:407B, 046D:B020, 046D:C08A | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| Pebble Mouse 2 M350s | 2b036 | 046D:B036 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Pebble Up | 2b04c | 046D:B04C |  |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Performance MX | 4101a | 046D:101A |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| POP Mouse | 2b05a | 046D:B05A | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| POP Mouse | 2b030 | 046D:B030 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature AI Edition M750 | 2b040 | 046D:B040 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature Comfort Plus M850 L | 2b049 | 046D:B049 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| Signature Comfort Plus M850 L | 2b05b | 046D:B05B | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| Signature Comfort Plus M850 L for Business | 2b04b | 046D:B04B | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| Signature Comfort Plus M850 L for Business | 2b05c | 046D:B05C | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| Signature M550 L | 2b057 | 046D:B057 | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature M550 L | 2b02b | 046D:B02B | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature M650 For Business | 2b056 | 046D:B056 | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature M650 For Business | 2b032 | 046D:B032 | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature M650 L | 2b055 | 046D:B055 | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature M650 L | 2b02a | 046D:B02A | Y |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature Plus M750 L | 2b058 | 046D:B058 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature Plus M750 L | 2b02c | 046D:B02C | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature Plus M750 L For Business | 2b03d | 046D:B03D | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature Plus M750 L For Business | 2b059 | 046D:B059 | Y |  | hasBatteryStatus; unified_battery; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Signature Wired M520 L for Business | 8c0a2 | 046D:C0A2, 046D:ABDD | Y |  | scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Wireless Mouse | 44055 | 046D:4055 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Wireless Mouse | 4091 | 046D:4091 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| Wireless Mouse | 4054 | 046D:4054 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |

### Keyboard (69)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Alto Keys K75M | 2b396 | 046D:B396 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Alto Keys K98M | 2b38e | 046D:B38E |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Alto Keys K98M Plus | ab3a1 | 046D:B3A1, 046D:C36D |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Alto Keys K98M Plus | ab3ac | 046D:B3AC, 046D:C378 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Alto Keys K98S Plus | ab3a0 | 046D:B3A0, 046D:C367 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| Casa Keys | 2b371 | 046D:B371 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Craft | 6b350 | 046D:B350, 046D:4066 |  | Y | hasBatteryStatus; specialKeys |
| Ergo K860 | 6b359 | 046D:B359, 046D:4088 |  |  | hasBatteryStatus; specialKeys |
| Ergo K860 for Business | 2b364 | 046D:B364 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| Flip Folio | 2b398 | 046D:B398 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Flip Folio | 2b399 | 046D:B399 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| K370 for Business | 2b37f | 046D:B37F |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| K370s/K375s | 6b34c | 046D:B34C, 046D:4061 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K380 | 1b342 | 046D:B342 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K380 for Mac | 1b362 | 046D:B362 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K400 Plus | 4404d | 046D:404D |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K400 Professional | 44068 | 046D:4068 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K480 | 1b33d | 046D:B33D |  |  | hasBatteryStatus; flow; specialKeys; isActionRingSupportedDevice |
| K480 | b33c | 046D:B33C |  |  | hasBatteryStatus; flow; specialKeys; isActionRingSupportedDevice |
| K480 | b330 | 046D:B330 |  |  | hasBatteryStatus; flow; specialKeys; isActionRingSupportedDevice |
| K540/K545 | 4076 | 046D:4076 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K580/K585 | 6b35a | 046D:B35A, 046D:4089 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K600 TV | 6b353 | 046D:B353, 046D:4078 |  |  | hasBatteryStatus; flow; specialKeys; isActionRingSupportedDevice |
| K780 | 6b33b | 046D:B33B, 046D:405B |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K800 | 4406e | 046D:406E |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K828 Mechanical Illuminated | 8c36c | 046D:C36C |  |  | hasBatteryStatus; unified_battery; specialKeys |
| K830 | 6b335 | 046D:B335, 046D:404C |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K830 | 4032 | 046D:4032 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K840 | 8c33b | 046D:C33B |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| K850 | 6b34d | 046D:B34D, 046D:4062 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| Keys-To-Go 2 | 2b38c | 046D:B38C |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Keys-To-Go 2 | 2b38d | 046D:B38D |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| MX Keys | 6b35b | 046D:B35B, 046D:408A |  |  | hasBatteryStatus; specialKeys |
| MX Keys B | 2b363 | 046D:B363 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Keys for business | 2b380 | 046D:B380 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Keys for Mac | 6b361 | 046D:B361, 046D:4092 |  |  | hasBatteryStatus; specialKeys |
| MX Keys Mini | 2b369 | 046D:B369 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Keys Mini for Business | 2b36e | 046D:B36E |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Keys Mini for Mac | 2b36a | 046D:B36A |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Keys S | 2b378 | 046D:B378 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Keys S for Mac | 2b37c | 046D:B37C |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Mechanical | 2b366 | 046D:B366 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Mechanical Mini | 2b367 | 046D:B367 |  |  | hasBatteryStatus; unified_battery; specialKeys |
| MX Mechanical Mini for Mac | 2b36d | 046D:B36D |  |  | hasBatteryStatus; unified_battery; specialKeys |
| Pebble Keys 2 K380s | 2b377 | 046D:B377 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Pebble Keys 2 K390 for Mac | 2b379 | 046D:B379 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| POP Icon Keys | 2b38f | 046D:B38F |  |  | hasBatteryStatus; unified_battery; flow; specialKeys; isActionRingSupportedDevice |
| POP Keys | 2b365 | 046D:B365 | Y |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Pop-Up Keys for Business | 2b374 | 046D:B374 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Comfort Plus K880 | 2b39c | 046D:B39C | Y |  | hasBatteryStatus; unified_battery; specialKeys |
| Signature Comfort Plus K880 for Business | 2b39d | 046D:B39D | Y |  | hasBatteryStatus; unified_battery; specialKeys |
| Signature K650 | 2b36f | 046D:B36F |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature K650 for Business | 2b370 | 046D:B370 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature K855 | 2b372 | 046D:B372 | Y |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature K865 | 2b381 | 046D:B381 | Y |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Mechanical K848 | 8c362 | 046D:C362 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Mechanical K868 | ab39a | 046D:B39A, 046D:C35E |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Mechanical K868S | ab3a4 | 046D:B3A4, 046D:C36F |  |  | hasBatteryStatus; unified_battery; specialKeys |
| Signature Slim K950 | 2b386 | 046D:B386 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Slim K950 for Business | 2b388 | 046D:B388 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Slim K950 for Business Copilot Edition | 2b395 | 046D:B395 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Slim Solar+ | 2b391 | 046D:B391 | Y |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Slim Solar+ for Mac | 2b392 | 046D:B392 | Y |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Slim Solar+ K980 for Business | 2b394 | 046D:B394 | Y |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Signature Slim Wired K620 for Business | 8c35d | 046D:C35D, 046D:ABDE | Y |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |
| Wave Keys | 2b383 | 046D:B383 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Wave Keys for Business | 2b384 | 046D:B384 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Wave Keys for Mac | 2b385 | 046D:B385 |  |  | hasBatteryStatus; unified_battery; specialKeys; isActionRingSupportedDevice |
| Wireless Keyboard | 4075 | 046D:4075 |  |  | hasBatteryStatus; specialKeys; isActionRingSupportedDevice |

### Camera (33)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Brio | 085e | 046D:085E |  |  |  |
| Brio 100 | 094c | 046D:094C |  | Y |  |
| Brio 101 | 094d | 046D:094D |  | Y |  |
| Brio 105 for Business | 094b | 046D:094B |  | Y |  |
| Brio 1080p Webcam | 094e | 046D:094E |  |  |  |
| Brio 300 | 0942 | 046D:0942 |  |  |  |
| Brio 301 | 0945 | 046D:0945 |  |  |  |
| Brio 305 | 0917 | 046D:0917 |  |  |  |
| Brio 4k Stream | 086b | 046D:086B |  |  |  |
| Brio 500 | 0943 | 046D:0943 |  |  |  |
| Brio 501 | 0946 | 046D:0946 |  |  |  |
| Brio 505 | 0919 | 046D:0919 |  |  |  |
| Brio 90 | 0949 | 046D:0949 |  | Y |  |
| Brio 95 for Business | 094a | 046D:094A |  | Y |  |
| C270 | 0825 | 046D:0825 |  | Y |  |
| C920 | 082d | 046D:082D |  |  |  |
| C920 | 0892 | 046D:0892 |  |  |  |
| C920 | 08e5 | 046D:08E5 |  |  |  |
| C920c | 08b7 | 046D:08B7 |  | Y |  |
| C920e | 08e7 | 046D:08E7 |  | Y |  |
| C920e | 08b6 | 046D:08B6 |  | Y |  |
| C922 | 0883 | 046D:0883 |  |  |  |
| C922 | 0894 | 046D:0894 |  |  |  |
| C922 | 085c | 046D:085C |  |  |  |
| C925e | 085b | 046D:085B |  | Y |  |
| C930c | 0891 | 046D:0891 |  | Y |  |
| C930e | 0843 | 046D:0843 |  | Y |  |
| C930n | 091c | 046D:091C |  |  |  |
| C930s | 091b | 046D:091B |  |  |  |
| MX Brio | 0944 | 046D:0944 |  |  |  |
| MX Brio 705 for Business | 091d | 046D:091D |  |  |  |
| Reach | 0948 | 046D:0948 |  | Y |  |
| StreamCam | 0893 | 046D:0893 |  | Y |  |

### Illumination Light (2)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Litra Beam | 8c901 | 046D:C901, 046D:B901, 046D:C902 |  |  |  |
| Litra Glow | 8c900 | 046D:C900 |  |  |  |

### Trackball (5)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Ergo M575 | 6b027 | 046D:4096, 046D:B027 |  |  | hasBatteryStatus; unified_battery; specialKeys; pointerSpeed |
| ERGO M575S Trackball | 2b041 | 046D:B041 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| M570 | 41028 | 046D:1028 |  |  | hasBatteryStatus; unified_battery; scroll_wheel_capabilities; specialKeys; pointerSpeed; isActionRingSupportedDevice |
| MX Ergo | 6b01d | 046D:B01D, 046D:406F | Y |  | hasBatteryStatus; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |
| MX Ergo S | 2b03e | 046D:B03E | Y |  | hasBatteryStatus; flow; scroll_wheel_capabilities; specialKeys; pointerSpeed |

### Presenter (3)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| R500 | 6b505 | 046D:407A, 046D:B505 |  | Y | hasBatteryStatus; unified_battery; specialKeys |
| Spotlight | 6b503 | 046D:405C, 046D:B503 |  | Y | hasBatteryStatus; unified_battery; specialKeys; pointerSpeed |
| Spotlight 2 Presentation Remote | 2b506 | 046D:B506 |  |  | hasBatteryStatus; unified_battery; specialKeys; pointerSpeed |

### Dial (1)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| MX Creative Dialpad | 2bc00 | 046D:BC00 |  |  |  |

### Touchpad (2)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Casa Touch | 2bb00 | 046D:BB00 | Y |  | hasBatteryStatus; unified_battery; flow; pointerSpeed |
| Pop-Up Touch for Business | 2bb01 | 046D:BB01 | Y |  | hasBatteryStatus; unified_battery; flow; pointerSpeed |

### Receiver (6)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Logi Bolt USB-A receiver | c548 | 046D:C548, 046D:AB07 |  |  |  |
| Logi R500 Receiver | c540 | 046D:C540 |  |  |  |
| Logi Spotlight Receiver | c53e | 046D:C53E |  |  |  |
| Logi Unifying receiver | c52b | 046D:C52B, 046D:AAAA, 046D:AAAC, 046D:AAAD, 046D:AAAE, 046D:AAE5, 046D:AAF8 |  |  |  |
| Logi USB receiver | c52f | 046D:C52F |  |  |  |
| Logi USB receiver | c534 | 046D:C534 |  |  |  |

### Contextual Keys (1)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| MX Creative Keypad | 8c354 | 046D:C354, 046D:ABD4 |  |  |  |

### Virtual Device (2)

| Device | modelId | VID:PID | Predef profiles | FW update off | Capabilities |
|---|---|---|---|---|---|
| Actions Ring | 10000000 | - | Y |  | specialKeys |
| Software events | 10000001 | - |  |  |  |

## LGS devices

Older gaming devices, from Logitech Gaming Software's plain-XML `Device_Manifest.xml` files. 48 models (one row per folder). These carry DPI tables, report rates and default button counts that the newer apps hide behind runtime queries. For model aliases, revisions and HID usage pages from the same files, see [`lgs-manifest-inventory.md`](lgs-manifest-inventory.md).

| Device | LGS folder | VID:PID | DPI stages | Report rate | Lighting | Controls | FW min |
|---|---|---|---|---|---|---|---|
| Applets | ArxDevice | - |  |  |  |  |  |
| Logitech G102 Prodigy Gaming Mouse | C084 | - | 400,800,1600,3200 | 1000 |  |  | 107.3.15 |
| Logitech G Pro Gaming Mouse | C085 | - | 400,800,1600,3200 | 1000 |  |  |  |
| Logitech C920 HD Pro Webcam | C920 | - |  |  |  |  |  |
| Logitech C922 HD Pro Webcam | C922 | - |  |  |  |  |  |
| Logitech G100 | G100s | - | 1000,1750,2500 | 500 |  | 4 |  |
| Logitech G103 | G103 | 046D:C24B |  |  |  | 6 |  |
| Logitech G105 | G105 | 046D:C248 |  |  |  | 6 |  |
| Logitech G11 | G11 | 046D:C225 |  |  |  | 33 |  |
| Logitech G110 | G110 | 046D:C22B |  |  |  | 27 |  |
| Logitech G13 | G13 | 046D:C21C |  |  |  | 29 |  |
| Logitech G15 | G15 | 046D:C222 |  |  |  | 18 |  |
| Logitech G19 | G19s | 046D:C229 |  |  |  | 12 |  |
| Logitech G29 Racing Wheel | G29 | - |  |  |  |  |  |
| Logitech G300 | G300s | 046D:C246 | 500,1000,1500,2500 | 500 |  | 18 |  |
| Logitech G302 Daedalus Prime | G302 | 046D:C07F | 400,800,1600,3200 | 1000 | Y | 12 |  |
| Logitech G303 Daedalus Apex | G303 | 046D:C080 | 400,800,1600,3200 | 1000 |  | 12 | 95.1.26 |
| Logitech G310 Atlas Dawn | G310 | - |  |  | Y |  |  |
| Logitech G35 | G35 | 046D:0A15 |  |  |  | 3 |  |
| Logitech G400 | G400s | 046D:C245 | 400,800,1800,3600 | 500 |  | 8 |  |
| Logitech G402 Hyperion Fury | G402 | 046D:C07E | 400,800,1600,3200 | 1000 | Y | 16 | 90.2.17 |
| Logitech G403 Prodigy Gaming Mouse | G403W | 046D:C083 | 400,800,1600,3200 | 1000 |  |  |  |
| Logitech G403 Prodigy Gaming Mouse ­ Wired / Wireless | G403WL | - | 400,800,1600,3200 | 1000 |  |  | 0.0.0 |
| Logitech G410 Atlas Spectrum | G410 | - |  |  |  |  | 101.2.14 |
| Logitech G430 | G430 | 046D:0A4D |  |  |  |  |  |
| Logitech G500 | G500s | 046D:C068 | 400,800,2000 | 500 |  | 20 |  |
| Logitech G502 Proteus Core | G502 | 046D:C07D | 1200,2400,3200,6400 | 1000 | Y | 22 | 88.2.17 |
| Logitech G502 Proteus Spectrum | G502RGB | 046D:C332 | 1200,2400,3200,6400 | 1000 |  | 22 | 0.0.0 |
| Logitech G510 | G510s | 046D:C22D, 046D:C22E |  |  |  | 18 |  |
| Logitech G600 | G600 | 046D:C24A | 1200,1200,1200,400,1200,2000,3200 | 500 |  | 40 |  |
| Logitech G602 | G602 | 046D:C537 | 500,1000,1500,2000,2500 | 500 |  | 22 |  |
| Logitech G610 Orion | G610 | - |  |  |  |  |  |
| Logitech G633 Artemis Spectrum | G633 | 046D:0A5C |  |  |  | 3 |  |
| Logitech G700 | G700s | 046D:C531 | 400,800,1200,1600,3200 | 500 |  | 26 |  |
| Logitech G710+ | G710 | 046D:C24D |  |  |  | 6 |  |
| Logitech G810 Orion Spectrum | G810 | - |  |  |  |  | 102.14.31 |
| Logitech G900 Chaos Spectrum | G900 | 046D:C539 | 400,800,1600,3200 | 1000 |  |  |  |
| Logitech G910 Orion Spark | G910 | 046D:C32B |  |  |  | 9 | 92.4.26 |
| Logitech G910 Orion Spectrum | G910v2 | - |  |  |  | 9 | 106.2.7 |
| Logitech G920 Racing Wheel | G920 | - |  |  |  |  | 96.3.49 |
| Logitech G930 | G930 | 046D:0A1F |  |  |  | 3 |  |
| Logitech G933 Artemis Spectrum | G933 | 046D:0A5B |  |  |  | 3 | 98.3.27 |
| Logitech G9 | G9X | 046D:C048 | 500,1000,1500,2500 | 500 |  | 18 |  |
| Monochrome LCD Emulator | LCDEmulator | - |  |  |  |  |  |
| Logitech MX518 | MX518 | - | 400,800,1800 | 125 |  | 8 |  |
| Logitech BRIO 4K Stream Edition | x086B | - |  |  |  |  |  |
| Logitech 1080p Pro Stream Webcam | x0883 | - |  |  |  |  |  |
| Logitech G213 Prodigy Gaming Keyboard | xC336 | - |  |  |  |  | 101.0.11 |

## G HUB receivers

The receivers G HUB knows, from its `core/data/receivers` descriptors. Type is the LIGHTSPEED generation (LS1, LS2, LS_HYBRID for a POWERPLAY-style charge pad); interfaces are the USB ids it presents. 10 receivers.

| Receiver | modelId | Type | For | Chargepad | FW depot | Interfaces |
|---|---|---|---|---|---|---|
| G304 / G305 | c53f | LS1 | MOUSE |  |  | 046d_c53f, 046d_ab30 |
| G613 | c53d | LS1 | KEYBOARD |  |  | 046d_c53d |
| G915 / G913 | c541 | LS2 | KEYBOARD |  | c541_dfu | 046d_c541, 046d_aae9 |
| G915 / G913 TKL | c545 | LS2 | KEYBOARD |  | c545_dfu | 046d_c545, 046d_ab01 |
| LIGHTSPEED MOUSE | c539 | LS1 | MOUSE |  |  | 046d_c539 |
| LIGHTSPEED MOUSE | c547 | LS2 | MOUSE |  | c547_dfu | 046d_c547, 046d_ab06 |
| LIGHTSPEED MOUSE | c543 | LS2 | MOUSE |  |  | 046d_c543, HID_046d_aafc_ffb00001 |
| POWERPLAY | c53a | LS_HYBRID | MOUSE | Y | c53a_dfu | 046d_c53a, HID_046d_aaca_ffb00001 |
| PRO LIGHTSPEED | c54d | LS2 | MOUSE |  | 93bbe5f7-0169-4a81-a97b-01578380d739 | 046d_c54d, 046d_ab24 |
| PRO LIGHTSPEED | c54f | LSX | MOUSE |  | 5b99c4d3-2b24-488e-9960-216d8805697d | 046d_c54f |