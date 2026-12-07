# DGV + tree bands (KBotDataView AND AdvancedTreeControl)

Moved out of `CLAUDE.md`. Same in EVERY grid/tree, App and EFactura (operator, 07.11.2026).

Header and footer are 30px (`HeaderHeight` default 30, `FooterHeight` follows it), font Calibri 9pt Bold,
and the band colours come from the THEME in `KBotDataView.Theming.vb` (Classic: `Control` back +
`ActiveBorder` separator; Modern/others: the derived defaults, separator = accent).

SLICE-0130 border rule, Classic + Modern only (Dark/Colorful unchanged): a control's OUTER frame =
`SystemColors.ActiveBorder` (`ThemeScheme.OuterBorder`), the INNER grid lines (cells, column headers) =
`ThemeScheme.SoftBorder` #D2D2D2 (`ThemeScheme.InnerLine`; InactiveBorder #F4F7FC was too pale); never pin
`BorderColor` / `Header|FooterColumnSeparatorColor` in a designer.

A new or edited DGV therefore sets NONE of `HeaderHeight`, `FooterHeight`, `HeaderFont`, `FooterFont`,
`HeaderBackColor`, `FooterBackColor`, `HeaderSeparatorColor`, `FooterSeparatorColor` (nor a column
`HeaderFont`; on a tree also not `FooterCaptionFont`, `FooterCaptionBackColor` (caption text is always
transparent), `HeaderSeparatorWidth`, `FooterSeparatorWidth`) in its designer or code; if a designer wrote
them, delete the lines. Change the look only in the control, never per grid.

On a tree, the footer/header caption that labels an icon is PART of that icon's button: same hover plate,
and a click on the text raises the icon's event (`FooterRightIconClicked` / `FooterLeftIconClicked` /
`HeaderRightIconClicked`). Footer: the caption belongs to the right icon (left icon if only it exists, or
if both exist and the text is left-aligned). Header: only a RIGHT-aligned caption counts as a label;
left/centre captions are plain titles. Do not add a separate caption-click event.
