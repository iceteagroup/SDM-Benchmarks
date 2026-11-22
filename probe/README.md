# Text-measuring probe

Records how GDI+ (System.Drawing.Common 8) and headless Chromium (Playwright) on a Windows runner measure text, so
that the SDM can be tuned to match. Run by `.github/workflows/probe-text.yml` (manual only); results are the
`probe-text-<sha>` artifact (everything under `probe/out`).

- `cases.json`: the shared inputs (fonts, sizes, strings, script texts, fallback candidates). Both probes read it.
- `gdi/`: the GDI+ probe (net8.0-windows console app). `GdiProbe measure|env|smoothing|set-smoothing`.
- `chrome/probe.js`: the Chromium probe (`node probe.js <cases.json> <out.json> [label]`, needs `playwright`).
- `run.ps1`: builds and runs both, twice: as the runner is, then after `SPI_SETFONTSMOOTHINGTYPE` (ClearType, or
  standard when the runner already uses ClearType), each measurement in a new process.

## Output (`probe/out`)

| File | Content |
|---|---|
| `env.json` | Windows version, gdiplus.dll/DWrite.dll versions (loaded modules), Chromium version, font smoothing before, during and after, step times |
| `fonts.json` | `C:\Windows\Fonts` files, the registry font list, FontLink\SystemLink, FontSubstitutes |
| `gdi-asis.json`, `gdi-<mode>.json` | GDI+ measurements (below) |
| `chrome.json`, `chrome-<mode>.json` | Chromium measurements (below) |
| `smoothing-*.json` | HKCU\Control Panel\Desktop FontSmoothing* and SPI_GETFONTSMOOTHING* at each point |

### gdi-*.json

All values are float pixels on a 96-dpi `Graphics` from a `Bitmap`, fonts in `GraphicsUnit.Point`.

- `families`: `FontFamily.Families` names; `fontsPresent`: name -> bool for every font of `cases.json`.
- `strings.text` (the three strings, then 0x20-0x7E one character each) and `strings.symbol` (the three strings,
  0x20-0xFF, U+F020-U+F0FF) give the index order of the `w`/`h` arrays.
- `familyMetrics[font]`: `IsStyleAvailable` and, for Regular and Bold, em height, cell ascent/descent, line spacing.
- `measureString[]`: `{font, sizePt, style, strings, fontInfo, hints: {<hint>: {<format>: {w: [], h: [] | number}}}}`,
  `MeasureString(s, font, PointF.Empty, format)`; formats `typographic`, `default` (GenericTypographic and
  GenericDefault clones) and the same `+trailing` (with MeasureTrailingSpaces). `h` is one number when all are equal.
- `measureCharacterRanges[]`: `{font, sizePt, hints: {<hint>: {default|typographic: {given: [[x,y,w,h]], perChar: [...]}}}}`
  for `measureCharacterRangesInfo.text` in a 1000x100 layout rectangle.
- `wrap[]`: `{font, sizePt, widths: {<width>: {<hint>: {default|typographic: {chars: [], lines: [], w, h: []}}}}}`,
  arrays over the layout heights `wrapInfo.heightMin..heightMax` (1 px steps).
- `scripts.base[]` / `scripts.fallback[]`: `{font, hints: {<hint>: {typographic|default: {<script key>: [w, h]}}}}` at
  12 pt; a fallback font with `missing: true` is not installed.

### chrome*.json

CSS pixels (deviceScaleFactor 1, px = pt * 96 / 72), spans with `white-space: pre; display: inline-block;
line-height: normal`, `getBoundingClientRect`.

- `measure[]`: `{font, sizePt, px, weight, strings, w: [], h}` (same string lists as GDI+).
- `fontSamples[]`: the platform fonts (`CSS.getPlatformFontsForNode`: family, PostScript name, glyph count) used for
  "Hello World" (and the symbol ranges of the symbol fonts) per font and weight: shows which fonts exist and whether
  bold is real or synthesized.
- `scripts[]`: `{group, font, weight, key, w, h, fonts: [...]}` for every script string.
- `bitmap[]`: `{font, px, weight, w: [], h}` per character of `strings.bitmap` at 12-16 px (embedded bitmap strikes).
