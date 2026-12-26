# Charybdis 3×6 Trainer

Offline-friendly, zero-dependency typing and chord trainer tailored specifically to this Charybdis Wireless Mini 3×6 QWERTY keymap.

## Usage

Open [index.html](index.html) directly in any modern browser (no server, npm, or build step required). Can also be published directly via **GitHub Pages**.

## Drill Modes

### Layer-Specific (7)
- **SYM Layer** — symbols, brackets, and code snippets (`hold K37 SYM`).
- **NUM Layer** — digits, IPs, dates, and math (`hold K38 BS`).
- **F-Keys (NUM)** — `F1–F12` capture (`hold K38 BS + Left Shift`).
- **NAV Arrows** — arrows, `Home`, `End`, `PgUp`, `PgDn` (`hold K40 SPC`).
- **Combos & Click** — `X+C` Left, `X+V` Middle, `C+V` Right click pad, plus `G+H` Caps Word.
- **Home-Row Mods** — opposite-hand `Ctrl`, `Shift`, and `Alt` chords (`A/S/D/F`, `J/K/L/;`).
- **Macros & Code** — `~/`, ```` ``` ````, `sudo !!`, `LGTM - APPROVED!`, `git commit -am WIP`.

### Practical Typing
- **Calculator** — arithmetic, totals, percentages, and currency mixing `NUM`, `SYM`, and `BASE`.
- **Python** — type hints, comprehensions, lambdas, dicts, and `#` comments.
- **HTML + CSS** — tags, closing slashes, attributes, selectors, hex colors, and `@media` rules.
- **C++** — includes, templates, `::`, `->`, `<<`, references, pointers, and loops.
- **Typing (lc)** — lowercase-only English prose for pure base-layer flow and rhythm.
- **Typing (Caps)** — English sentences with capitalization and punctuation for Shift / home-row mod practice.

## Metrics

- **WPM** & **Accuracy %**
- **Layer Switch Avg (ms)** — average time transitioning between `BASE` and a layer key.
- **Per-layer accuracy** breakdown for the current session.
- **Weakest keys / actions** & **Best WPM**, saved locally in `localStorage`.

## Controls

- **`Tab`** — start a new drill.
- **`Enter`** — next drill after completion.
- **`Guide: ON/OFF`** — toggle the live physical 3×6 key highlight map.
