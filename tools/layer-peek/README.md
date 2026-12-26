# Layer Peek (Windows 11)

Lightweight Windows popup utility for viewing the Charybdis cheat sheet (`layers.png`) on demand. No administrator privileges, network access, or Windows policy changes are required.

## Source & Build Prerequisites

- [LayerPeek.cs](LayerPeek.cs) — WinForms single-file C# application (archived from the accepted `Layer-Peek-Half-Screen` installation).
- [Start Layer Peek.cmd](Start%20Layer%20Peek.cmd) — compiles `LayerPeek.cs` with the built-in Windows .NET Framework 4.0 compiler (`csc.exe`) and launches `LayerPeek.exe` hidden.

**Prerequisites:** Windows 10/11 with `.NET Framework v4.0.30319` (`csc.exe`, included with Windows by default).

## Behavior

- Starts **hidden** (does not pass a main form to `Application.Run()`, avoiding a small initial window on launch).
- Global hotkey **`Ctrl+Alt+K`** toggles the popup.
- Centers on the monitor currently **under the mouse cursor** (re-evaluated on every toggle).
- Sizes within **50%** (default), **60%**, **70%**, or **80%** of the monitor's usable working area width and height, preserving image aspect ratio. Change via the tray icon **`Scale`** submenu; saved to `settings.json` alongside `LayerPeek.exe`.
- **`Esc`**, **`X`** (window close button), or pressing **`Ctrl+Alt+K`** again **hides** the popup (keeps Layer Peek running in the background).
- **System tray icon:** Right-click the tray icon → **Exit Layer Peek** to quit (double-click toggles the popup).
- Reads `layers.png` from the same directory as `LayerPeek.exe`.

## Installation

1. Copy `LayerPeek.cs` and `Start Layer Peek.cmd` to a permanent folder (e.g. `D:\Programs\Layer-Peek-Half-Screen`).
2. Copy the rendered `keymap-drawer/stacked/stacked-combos-dark.png` into that folder and rename it to `layers.png`.
3. Double-click `Start Layer Peek.cmd`. It compiles `LayerPeek.exe` and starts it hidden.
4. Press `Ctrl+Alt+K` to show the cheat sheet.

> **Note:** If you already have an older copy running, show it with `Ctrl+Alt+K` and click `X` to exit it before starting the new one.

## Start Automatically at Sign-In

1. Right-click the compiled `LayerPeek.exe` (not `Start Layer Peek.cmd`) → **Show more options** → **Create shortcut**.
2. Press `Win+R`, enter `shell:startup`, and press Enter.
3. Move **only the shortcut** into the Startup folder.

## Regenerating & Replacing `layers.png`

The cheat sheet is rendered by the `Draw keymaps` GitHub Actions workflow (`.github/workflows/draw_keymaps.yml`) at `KEYMAP_SCALE: "3"` using:

- `keymap-drawer/stacked/composite-template.html`
- `keymap-drawer/stacked/cheat-sheet.json` (layers, home-row mods, mouse combos)
- `scripts/render_stacked_composite.js`

To regenerate locally (requires `act`, Docker, or a local Python `keymap-drawer` + Node/Playwright + `librsvg2-bin` environment):

```powershell
act -W .github/workflows/draw_keymaps.yml --bind --reuse
```

To update the running copy of Layer Peek, pull the latest repo changes and run [Update Layers.cmd](Update%20Layers.cmd) (stops `LayerPeek.exe`, copies `stacked-combos-dark.png` over `layers.png` in `D:\Programs\Layer-Peek-Half-Screen`, and relaunches it). Pass a custom install path as an argument if yours lives elsewhere.

Manual steps:

1. Show Layer Peek (`Ctrl+Alt+K`) and click **`X`** to exit.
2. Copy the new `keymap-drawer/stacked/stacked-combos-dark.png` over `layers.png` in your Layer Peek directory.
3. Launch `LayerPeek.exe` (or `Start Layer Peek.cmd`).

## Validation Status

- **Offline / compile verification:** `LayerPeek.cs` compiles cleanly with Windows .NET Framework 4.0 `csc.exe` (`/target:winexe /platform:anycpu`).
- **Windows runtime checks (confirm on target install after replacing `layers.png`):**
  - Hidden startup (no popup on launch or sign-in).
  - Correct half-screen sizing on first and subsequent `Ctrl+Alt+K` presses.
  - Centered on the monitor under the mouse cursor with aspect ratio preserved.
  - `Esc` / `Ctrl+Alt+K` hide; `X` exits.
  - Rendered legends match `config/keymaps/qwerty.keymap` and `config/keymap_features/combos.dtsi` (in particular: `6 SLOW`, `7 SCROLL`, `X+C` Left / `X+V` Middle / `C+V` Right).
