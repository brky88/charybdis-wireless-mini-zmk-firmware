[![Build and Release ZMK Firmware](https://github.com/brky88/charybdis-wireless-mini-zmk-firmware/actions/workflows/build.yml/badge.svg)](https://github.com/brky88/charybdis-wireless-mini-zmk-firmware/actions/workflows/build.yml)

# Charybdis Wireless Mini 3×6 (Prospector + Windows)

Personal ZMK firmware, Windows-focused QWERTY keymap, cheat-sheet overlay, and typing trainer for my **Charybdis Wireless Mini 3×6** with a **Prospector** display dongle.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="keymap-drawer/stacked/stacked-combos-dark.png">
  <source media="(prefers-color-scheme: light)" srcset="keymap-drawer/stacked/stacked-combos-light.png">
  <img alt="Charybdis 3x6 stacked keymap and combos" src="keymap-drawer/stacked/stacked-combos-dark.png">
</picture>

Full per-layer view: [all_layers.svg](keymap-drawer/all_layers/all_layers.svg)

---

## Layers

| # | Layer      | Trigger                 | Purpose                                    |
| - | ---------- | ----------------------- | ------------------------------------------ |
| 0 | **BASE**   | Tap key right of `P`    | Standard QWERTY typing with home-row mods  |
| 1 | **NUM**    | Hold Backspace thumb    | Digits, math, and `F1–F12` (`Shift` morph) |
| 2 | **NAV**    | Hold Space thumb        | Arrows, paging, `LGUI` snapping, pointer   |
| 3 | **SYM**    | Hold middle left thumb  | Symbols, brackets, and editing macros      |
| 4 | **GAME**   | Double-tap right of `P` | Unmodified gaming layer                    |
| 5 | **EXTRAS** | Hold Backspace + Enter  | BT profiles, media, Prospector backlight   |
| 6 | **SLOW**   | Tap Esc thumb, then hold| Low-speed precision trackball pointer      |
| 7 | **SCROLL** | Hold Esc thumb          | Trackball scrolling                        |

## Home-Row Mods (BASE)

| Side  | Hold = Modifier              | Tap = Key   |
| ----- | ---------------------------- | ----------- |
| Left  | **Gui / Alt / Shift / Ctrl** | `A  S  D  F`|
| Right | **Ctrl / Shift / Alt / Gui** | `J  K  L  '`|

- `LSHIFT` is consistently on **`D` (`K15`)** across `BASE`, `NAV`, and `NUM`.
- `LGUI` (`Win`) is on **`A` (`K13`)** on `NAV` for `Space + A + Arrows` window snapping (`Win + ←/↓/↑/→`).

## Key Mod-Morphs & Windows Shortcuts

| Key / Combo          | Tap Action                  | Modified / Hold Action            |
| -------------------- | --------------------------- | --------------------------------- |
| **`WIN` (`K0`)**     | `Win` (`LGUI`) — Start Menu | `Alt + K0` → Search               |
| **`CLIP` (`K24`)**   | `Win + V` (Clipboard Hist.) | `Alt + K24` → Snip (`Win+Shift+S`)|
| **`'` (`K22`)**      | `'` (holds `RCMD` HRM)      | `Shift + '` → `"`                 |
| **`,` (`K32`)**      | `,`                         | `Shift + ,` → `;`                 |
| **`.` (`K33`)**      | `.`                         | `Shift + .` → `:`                 |
| **`?` (`K34`)**      | `?`                         | `Shift + ?` → `!`                 |
| **`/` (`K35`)**      | `/`                         | `Shift + /` → `\`                 |
| **`, + .`**          | `Alt + Tab`                 | Hold → Task View (`Win + Tab`)    |
| **`CLIP + Z` / `? + /`** | Virtual desktops        | `Win + Ctrl + ←/→`                |

## Combos

| Trigger Keys                | Result                                      |
| --------------------------- | ------------------------------------------- |
| `Q + W` / `O + P`           | `ESC`                                       |
| `G + H`                     | **Caps Word**                               |
| `X + C` / `X + V` / `C + V` | Left / Middle / Right mouse click           |
| `BS + Enter` (`K38 + K39`)  | **BASE / EXTRAS** layer swap                |
| `K0 + K24` / `K11 + K35`    | **Bootloader** (drops Prospector dongle into UF2 mode over USB) |
| `K0 + K11`                  | `BT_CLR` (clear Bluetooth profiles)         |

---

## Prospector Dongle Setup

- **Modifier display order:** `CONFIG_PROSPECTOR_MODIFIER_ORDER="GCSA"` (`GUI · CTRL · SHFT · ALT`) in [dongle_prospector_common.conf](config/dongle_prospector/dongle_prospector_common.conf).
- **Backlight controls (`EXTRAS` layer):** `R` (`DONG +`), `F` (`DONG -`), `D` (`DONG TOG`). PC screen brightness is on `T` / `G`.
- **Single-device flashing:** Because the Prospector dongle is the central in dongle mode, keymap/macro/combo/display changes only require flashing **`charybdis_dongle prospector_adapter-qwerty.uf2`** onto the dongle — the left and right halves don't need to be reflashed.

### Flashing the Dongle over USB (No Case Opening)

1. Download your matching `firmware-dongle_prospector_*-qwerty` artifact from the [Actions tab](https://github.com/brky88/charybdis-wireless-mini-zmk-firmware/actions) and unzip it.
2. With the dongle plugged in over USB, press **`K0 + K24`** (`WIN + CLIP`) or **`K11 + K35`** (`GAME + /`) to enter UF2 bootloader mode.
3. Copy `charybdis_dongle prospector_adapter-qwerty.uf2` onto the mounted drive — it unmounts and reboots automatically.

---

## Companion Tools in This Repo

- **Charybdis 3×6 Trainer** ([tools/charybdis-trainer/](tools/charybdis-trainer/)): Targeted typing trainer with cascading `Typing` / `Functions` / `Layers` drills, 550+ Australian English word bank, `Strict` / `Flow` modes, live staggered 3×6 key guide, `Charybdis` vs `Standard QWERTY` benchmarking, WPM/Max(10c)/Acc/Errors charts, Personal Bests, hotspot heatmap, and `Export` / `Import` JSON backups. Deploys automatically via [deploy_trainer_pages.yml](.github/workflows/deploy_trainer_pages.yml).
- **Layer Peek** ([tools/layer-peek/](tools/layer-peek/)): Portable Windows 10/11 system-tray popup displaying the cheat sheet (`Ctrl+Alt+K`), packaged automatically by [package_layer_peek.yml](.github/workflows/package_layer_peek.yml). Run `Update Layers.cmd` after pulling updated drawings.
- **Handover Notes:** [docs/HANDOVER.md](docs/HANDOVER.md)
- **Print & CAD Backups:** [hardware/prints/](hardware/prints/)

## Key Files

| Path                                             | Purpose                                     |
| ------------------------------------------------ | ------------------------------------------- |
| [config/keymaps/qwerty.keymap](config/keymaps/qwerty.keymap) | Layer bindings                 |
| [config/keymap_features/behaviors.dtsi](config/keymap_features/behaviors.dtsi) | Hold-taps, mod-morphs, tap-dances |
| [config/keymap_features/macros.dtsi](config/keymap_features/macros.dtsi) | Macros & OS shortcuts          |
| [config/keymap_features/combos.dtsi](config/keymap_features/combos.dtsi) | Key combos                     |
| [config/trackball/charybdis_pointer.dtsi](config/trackball/charybdis_pointer.dtsi) | Trackball speed/scroll config |
| [keymap-drawer/stacked/cheat-sheet.json](keymap-drawer/stacked/cheat-sheet.json) | Cheat-sheet legend cards   |

## Credits

Forked from [280Zo/charybdis-wireless-mini-zmk-firmware](https://github.com/280Zo/charybdis-wireless-mini-zmk-firmware). Thanks also to [badjeff](https://github.com/badjeff) (PMW3610 driver), [carrefinho](https://github.com/carrefinho) (Prospector hardware & module), [eigatech](https://github.com/eigatech) (Charybdis dongle patterns), [caksoylar](https://github.com/caksoylar/keymap-drawer) (keymap rendering), and [urob](https://github.com/urob/zmk-config#timeless-homerow-mods) (timeless home-row mods).
