# Custom effects kept on a device (0x00D0 and 0x8071)

How a colour per LED, or an animation, is kept on a G502 X PLUS and on the keyboards with 0x00D0 (#54). Read on 2026-12-30. G-Lite only lists the slots, in the report; it writes none.

Sources: [g502x-onboard-rgb](https://github.com/itsNintu/g502x-onboard-rgb/blob/6732e2b/docs/protocol.md) (MIT, one real G502 X PLUS, MPM 27.00 build 0016, on its cable); [g515-konfigurator](https://github.com/werty1st/g515-konfigurator) (AGPL-3.0, facts only, a real G515 LIGHTSPEED TKL on its cable); [keyboard-protocol](https://github.com/OpenMouse-Project/keyboard-protocol) (AGPL-3.0, facts only, a G915 X TKL); [logi-ghub-linux](https://github.com/theo-antonescu/logi-ghub-linux) (GPL-2.0, facts only, a recording of G HUB with a G915 X); G HUB's `lghub_agent.exe` decompiled (its onboard effect download job) and its device table; [Logitech's help page](https://support.logi.com/hc/en-us/articles/36580165753367-Managing-LIGHTSYNC-effects-on-your-Logitech-device).

## The slots

- Each slot is a firmware entity of type 8 in 0x0003 fn 1 (g515-konfigurator). The other types are firmware.
- G HUB's table gives the G502 X PLUS 6 slots from entity 2: entities 2 to 7. That mouse lists 12 entities: 8 to 11 are type 8 too, but hold Logitech's own effects (g502x-onboard-rgb). So on it the type alone doesn't make an entity safe to write.
- Type 8 entities in our reports: a G515 LIGHTSPEED one (3), a G915 X two (3 and 4), a G515 RAPID two (2 and 3), a G705 one (3).
- 0x8071 fn 0 `FF <n> 01 <slot> <page>` reads a slot, 11 bytes a page after five: page 0 used and the frame count, 1 start, length, period and brightness, 2 and 3 the id, 4 to 6 the name. n is 1 in g502x-onboard-rgb and 0 in the keyboard projects; G HUB passes it from its caller. The colours can't be read back.

## The upload

- 0x00D0 fn 4 `<entity> 01 "RGB_V0000"` and zeros opens it. The first byte is the entity and the second is always 1: a constant in G HUB's code, and what the mouse and the G515 took. logi-ghub-linux and keyboard-protocol call the second byte the slot, with 4 first; G HUB's code says otherwise.
- Then packets of 16 bytes on fn n % 4, from 1: `01`, a zero offset and the body's length (both BE32); the body; `03` and zeros. The body is 59 bytes (name 32, id 16, frames, 0, start, length and period BE16, brightness), then 17-byte 0x8081 commands, filled with `FF`. G HUB fills it to a multiple of 1024 bytes; 256 was enough on the mouse and the G515.
- A reply has the packet's number (BE32) and a status: 1 go on, 2 done, 3 wait for the event. An upload without its last packet left the slot marked invalid on a G915 X (status 98).
- The profile then plays it with effect `0C <slot>` (g502x-onboard-rgb: the records at 0xD0 and 0xE6, flags 03 at 0xFC).

## Replacing one

- Uploading to a used slot replaces its effect. g515-konfigurator does it on a G515 LIGHTSPEED, which has one slot, and says it's confirmed on a real one. There is no erase first.
- Logitech's page says the same of G HUB: an effect can be replaced, not deleted.
- So a slot isn't used up for good. Not shown on a G502 X PLUS yet: its one test filled an empty slot.

## If G-Lite saves one

- Only entities 2 to 7 on a G502 X PLUS, by its id, and only if 0x0003 gives type 8 for that entity at that moment.
- One slot of its own, found again by its name, else the first empty one. Never one with another name.
- On the cable: every success was over USB. g515-konfigurator doesn't offer it over Bluetooth.
- Stop at the first unexpected reply and don't retry that packet. Point the profile at the slot only once it reads as used, with the right name.
- To try first, by someone with the mouse who knows the risk: replacing G-Lite's own effect, then unplugging halfway and uploading again.
