<p align="center">
<a href="https://systemdrawing-nt.org"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../../docs/images/banner/fonts-dark.svg"><img src="../../../../docs/images/banner/fonts-light.svg" alt="Same fonts, fair comparison: GDI+ and SDM draw with the same Noto Sans Arabic, Hebrew and Devanagari files." width="100%"></picture></a>
<br>
<a href="https://systemdrawing-nt.org/doom"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../../docs/images/banner/doom-dark.svg"><img src="../../../../docs/images/banner/doom-light.svg" alt="Doom" width="25%"></picture></a><a href="https://systemdrawing-nt.org/performance"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../../docs/images/banner/performance-dark.svg"><img src="../../../../docs/images/banner/performance-light.svg" alt="Performance" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/examples/svg/"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../../docs/images/banner/examples-dark.svg"><img src="../../../../docs/images/banner/examples-light.svg" alt="Examples" width="25%"></picture></a><a href="https://systemdrawing-nt.org/docs/"><picture><source media="(prefers-color-scheme: dark)" srcset="../../../../docs/images/banner/docs-dark.svg"><img src="../../../../docs/images/banner/docs-light.svg" alt="Docs" width="25%"></picture></a>
</p>

# Fonts of the complex-script cases

`ComplexText.cs` loads these files through `PrivateFontCollection`, so Windows (GDI+ goldens) and Linux (SDM) draw
with the same font files and the comparison measures the shaping and layout, not a font difference.

| File | Family | Source |
|---|---|---|
| NotoSansArabic-Regular.ttf | Noto Sans Arabic | Noto project |
| NotoSansHebrew-Regular.ttf | Noto Sans Hebrew | Noto project |
| NotoSansDevanagari-Regular.ttf | Noto Sans Devanagari | Noto project |

The hinted TTF builds published by the Noto project (`fonts/<Family>/hinted/ttf`),
unmodified. Copyright 2022-2024 The Noto Project Authors, licensed under the SIL Open Font License 1.1 (`OFL.txt`).
