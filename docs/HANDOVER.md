# Charybdis Wireless Mini 3x6 — Project Completion Handover

**Status:** COMPLETE — Operational (recorded 26 December 2026)  
**Baseline firmware commit:** `a9f4673` (*Fix key mapping for Middle Mouse Button*)

## Reference Repositories

- Original build guide: https://github.com/280Zo/charybdis-wireless-mini-3x6-build-guide
- Original firmware: https://github.com/280Zo/charybdis-wireless-mini-zmk-firmware
- Custom firmware fork (primary): https://github.com/brky88/charybdis-wireless-mini-zmk-firmware
- Upstream Prospector: https://github.com/carrefinho/prospector

## Hardware Summary

### Keyboard
- Charybdis Wireless Mini 3x6 split keyboard (41 physical keys).
- Nice!nano-compatible nRF52840 microcontrollers.
- Right-hand PMW3610 optical trackball sensor, 34 mm ball, three 2.5 mm ceramic bearings.

### Prospector Dongle
- Nice!nano-compatible nRF52840 microcontroller.
- Waveshare 1.69" Touch LCD Module (SKU 27057, 240 × 280 px).
- USB HID central device; both halves connect to it over BLE.
- Touchscreen input and ZMK Studio are not enabled in this configuration.

## Firmware & Keymap Baseline

- Platform: ZMK, QWERTY, Prospector dongle mode (`firmware-dongle_prospector_nano_no_sensor-qwerty.zip`).
- Key files: `config/keymaps/qwerty.keymap`, `config/keymap_features/combos.dtsi`, `config/keymap_features/behaviors.dtsi`, `config/charybdis_pointer.dtsi`.
- Workflows: `Build and Release ZMK Firmware`, `Draw keymaps`.

### Layers (verified against `qwerty.keymap` and `behaviors.dtsi`)

| # | Layer | Trigger | Purpose |
|---|-------|---------|---------|
| 0 | BASE | Tap K11 (key right of P) | Standard typing; home-row mods |
| 1 | NUM | Hold K38 (Backspace thumb, 200 ms) | Numbers and F-keys |
| 2 | NAV | Hold K40 (Space thumb, 170 ms) | Navigation, pointer, TMUX |
| 3 | SYM | Hold K37 (middle left thumb, 40 ms) | Symbols and punctuation |
| 4 | GAME | Double-tap K11 (`td_layers`) | Unmodified gaming keys |
| 5 | EXTRAS | Hold K38 + K39 (`td_bore`) | Shortcuts, BT, media, Prospector |
| 6 | SLOW | Tap then hold K36 (`td_esc_scrl_slow`, 150 ms) | Precision pointer |
| 7 | SCROLL | Hold K36 (`td_esc_scrl_slow`, 150 ms) | Trackball scrolling |

### Home-Row Mods
- Left: `A` (Gui), `S` (Alt), `D` (Shift), `F` (Ctrl)
- Right: `J` (Ctrl), `K` (Shift), `L` (Alt), `;` (Gui)

### Custom Mouse Button Combos (verified against `combos.dtsi`)
- **Left click:** `K26 + K27` (`X + C`)
- **Middle click:** `K26 + K28` (`X + V`)
- **Right click:** `K27 + K28` (`C + V`)
- **Caps Word:** `K17 + K18` (`G + H`) retained.

## Hardware Deviations & Repairs

- **Right-hand PCB matrix repair:** Keys K33, K34, K35 were non-functional due to a discontinuity in the shared row between K32 and K33. An intentional soldered jumper restores connectivity — **do not remove**.
- **Prospector MCU rear sled/cap:** Adapted for generic Nice!nano-compatible USB-C connector position.
- **Prospector front bezel:** Waveshare LCD measured ~38.87 mm vs ~38.891 mm in the original STL (negligible clearance). A modified bezel combines touchscreen mounting holes with non-touchscreen clearance and local ribbon-cable relief.

## Firmware Maintenance

1. Edit config in this repo and commit to Git.
2. Run **Build and Release ZMK Firmware** in GitHub Actions.
3. Download the UF2 artifacts and flash the target device(s).
4. Verify affected behavior and record the deployed commit/release.
5. For persistent BLE pairing issues or central-role changes, flash `settings_reset.uf2`, reflash operational firmware, then power the Prospector first followed by left and right halves.

## Supporting Tooling & Backups

- **Layer Peek (Windows 11):** Archived in [`tools/layer-peek/`](../tools/layer-peek/README.md). Current live installation runs from `D:\Programs\Layer-Peek-Half-Screen`. Use [`tools/layer-peek/Update Layers.cmd`](../tools/layer-peek/Update%20Layers.cmd) to copy the latest `stacked-combos-dark.png` and restart Layer Peek in one step.
- **Cheat-sheet rendering:** Controlled by `keymap-drawer/stacked/cheat-sheet.json`, `keymap-drawer/stacked/composite-template.html`, `keymap-drawer/configs/config-stacked.yaml`, `keymap-drawer/configs/config-combo.yaml`, `scripts/render_stacked_composite.js`, and `.github/workflows/draw_keymaps.yml` (`KEYMAP_SCALE: "3"`).
- **Mechanical / print files:** Backed up in [`hardware/prints/`](../hardware/README.md).
- **CI hygiene:** `.github/workflows/build.yml` ignores pushes that only touch `docs/**`, `tools/**`, `hardware/**`, `keymap-drawer/**`, or `*.md` so doc and keymap edits don't trigger full ZMK firmware rebuilds.
- **Recorded baseline firmware commit:** `a9f4673` (*Fix key mapping for Middle Mouse Button*). Confirm and update this line whenever a newer firmware tag is flashed.
