# Layer Peek (Windows 11)

Lightweight Windows popup utility for viewing the Charybdis cheat sheet (`layers.png`) on demand. No administrator privileges, network access, or Windows policy changes are required.

## Source & Files

- [LayerPeek.cs](LayerPeek.cs) — single-file WinForms C# application.
- [Start Layer Peek.cmd](Start%20Layer%20Peek.cmd) — first-time bootstrap/launcher script. If `LayerPeek.exe` already exists, it simply launches it. If not, it compiles `LayerPeek.cs` using the built-in Windows .NET Framework 4.0 compiler (`csc.exe`) and then launches `LayerPeek.exe`.
- [Update Layers.cmd](Update%20Layers.cmd) — stops `LayerPeek.exe`, copies the latest `keymap-drawer/stacked/stacked-combos-dark.png` to `layers.png` in your install folder (defaults to `D:\Programs\Layer-Peek-Half-Screen`), and relaunches `LayerPeek.exe`.

**Prerequisites:** Windows 10/11 with `.NET Framework v4.0.30319` (`csc.exe`, included with Windows by default). Uses built-in `System.Drawing.dll`, `System.Windows.Forms.dll`, and `System.Web.Extensions.dll`.

## Behavior

- Starts **hidden** (does not pass a main form to `Application.Run()`, avoiding a small initial window on launch).
- Global hotkey **`Ctrl+Alt+K`** toggles the popup.
- Centers on the monitor currently **under the mouse cursor** (re-evaluated on every toggle).
- Sizes within **50%** (default), **60%**, **70%**, or **80%** of the monitor's usable working area width and height, preserving image aspect ratio.
- Persistent settings are stored in **`settings.json`** next to `LayerPeek.exe` (e.g. `{"ScalePercent":80,"OpacityPercent":100,"HideOnDeactivate":false}`), backed by the `LayerPeekSettings` class.
- Popup window follows your Windows 11 dark/light title bar theme with DWM rounded corners and `#282828` letterbox background matching the cheat sheet.
- **`Esc`**, **`X`** (window close button), or pressing **`Ctrl+Alt+K`** again **hides** the popup while keeping Layer Peek (and its tray icon) running in the background for instant relaunch.
- **Custom Charybdis system tray icon** (split halves + orange right-hand trackball, drawn in GDI+ with no external `.ico` file):
  - **Double-click** toggles the popup.
  - **Right-click** opens a Windows 11-styled menu that follows your OS dark/light theme (`SystemUsesLightTheme`) with rounded corners:
    - **`Show / Hide (Ctrl+Alt+K)`**
    - **`Scale (xx%) ▸`** submenu (`50%`, `60%`, `70%`, `80%`)
    - **`Opacity (xx%) ▸`** submenu (`100%`, `95%`, `90%`, `85%`)
    - **`Auto-hide on click outside`** toggle
    - **`Start with Windows`** toggle (writes `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\LayerPeek` — remove any old `shell:startup` shortcut if switching to this)
    - **`Exit Layer Peek`** (fully quits the process and removes the tray icon)
- Reads `layers.png` from the same directory as `LayerPeek.exe`.

## Portable Package

A ready-to-run **`LayerPeek-portable.zip`** (containing `LayerPeek.exe`, `LayerPeek.cs`, `Start Layer Peek.cmd`, `layers.png`, and `README.md`) is built automatically on Windows by `.github/workflows/package_layer_peek.yml` whenever `tools/layer-peek/` or `stacked-combos-dark.png` changes.

- Download it from the **Package Layer Peek Portable** workflow artifact in GitHub Actions (or from tagged releases).
- Extract to any folder or USB thumb drive and run `LayerPeek.exe` — no install, no admin rights, works on any Windows 10/11 PC.

## Installation

1. Copy `LayerPeek.cs` and `Start Layer Peek.cmd` to a permanent folder (e.g. `D:\Programs\Layer-Peek-Half-Screen`).
2. Copy `keymap-drawer/stacked/stacked-combos-dark.png` into that folder and rename it to `layers.png`.
3. Double-click `Start Layer Peek.cmd`. It compiles `LayerPeek.exe` (if missing) and starts it hidden in the system tray.
4. Press `Ctrl+Alt+K` to show the cheat sheet.

> **Note:** To rebuild after editing `LayerPeek.cs`, exit Layer Peek from the tray menu, delete `LayerPeek.exe`, and double-click `Start Layer Peek.cmd` again.

## Start Automatically at Sign-In

1. Right-click the compiled `LayerPeek.exe` (**not** `Start Layer Peek.cmd`) → **Show more options** → **Create shortcut**.
2. Press `Win+R`, enter `shell:startup`, and press Enter.
3. Move **only the shortcut** into the Startup folder.

## Regenerating & Replacing `layers.png`

The cheat sheet is rendered by the **Draw keymaps** GitHub Actions workflow (`.github/workflows/draw_keymaps.yml`) at `KEYMAP_SCALE: "3"` using:

- `keymap-drawer/stacked/composite-template.html`
- `keymap-drawer/stacked/cheat-sheet.json` (layers, home-row mods, mouse combos, layer colors)
- `keymap-drawer/configs/config-stacked.yaml` and `keymap-drawer/configs/config-combo.yaml`
- `scripts/render_stacked_composite.js`

To regenerate locally (requires `act`, Docker, or Python `keymap-drawer` + Node/Playwright + `librsvg2-bin`):

```powershell
act -W .github/workflows/draw_keymaps.yml --bind --reuse
```

To update the running copy of Layer Peek, pull the latest repo changes and run [Update Layers.cmd](Update%20Layers.cmd) (pass a custom install folder as an argument if yours lives elsewhere).

Manual steps:

1. Right-click the Charybdis tray icon → **Exit Layer Peek**.
2. Copy the new `keymap-drawer/stacked/stacked-combos-dark.png` over `layers.png` in your Layer Peek directory.
3. Launch `LayerPeek.exe` (or `Start Layer Peek.cmd`).

## Validation Status

- **Compile verification:** `LayerPeek.cs` compiles cleanly with Windows .NET Framework 4.0 `csc.exe` (`/target:winexe /platform:anycpu /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll`).
- **Windows runtime checks (verified on `D:\Programs\Layer-Peek-Half-Screen`):**
  - Hidden startup with custom Charybdis tray icon.
  - `Ctrl+Alt+K` toggles popup centered on the monitor under the mouse cursor, aspect ratio preserved.
  - `Esc` and `X` hide the popup; tray menu **Exit Layer Peek** exits cleanly.
  - Windows 11-styled dark/light tray menu with `Scale` submenu persisted to `settings.json` (auto-migrated from legacy `scale.txt`).
  - Cheat-sheet legends match `config/keymaps/qwerty.keymap` and `config/keymap_features/combos.dtsi` (`6 SLOW`, `7 SCROLL`, `X+C` Left / `X+V` Middle / `C+V` Right).
