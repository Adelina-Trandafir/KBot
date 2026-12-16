# KBotToolTip

The K-BOT floating label is an `IExtenderProvider` with a header, a body and a footer. It renders rich text, images and XML tables with themed chrome and per-control styles (C8). Tree nodes, grid cells and painted buttons use the same component.

`ToolTip/` — `KBotToolTip.vb` (+ `KBotToolTipContent`), `KBotToolTipStyle.vb` (+ `KBotToolTipBand`, `KBotToolTipSeparator`), `KBotToolTipWindow.vb`, `KBotRichText.vb` `Component` · `IExtenderProvider` Conventions: [C1..C9](../CONTROLS.md). Status: code-green (slice 0035), never seen on screen.

## Two ways to use it
1. **Real child controls** — drop the component in the form's `components` and set `SetToolTipText` / `SetToolTipHeader` / `SetToolTipFooter` / `SetIconFor` in `InitializeComponent` (Romanian, like every operator-facing string).
2. **Regions WE paint** (tree/grid header icons, chart markers — painted areas, not `Control`s, so there is nothing to extend): call `ShowAt(owner, KBotToolTipContent, screenPos)` and `HideNow()` from the hover tracking the control already has.

## Component API
- `Style: KBotToolTipStyle` (read-only) — the default look.
- `Active = True`, `InitialDelay = 500` ms, `AutoPopDelay = 8000` ms (0 = only on mouse-out)
- Extender: `Get/SetToolTipText`, `Get/SetToolTipHeader`, `Get/SetToolTipFooter`, `SetIconFor(ctrl, icon)`, `Get/SetStyleFor(ctrl, style)`, `CanExtend(o)`
- `ShowAt(owner, content, screenPos)`, `HideNow()`

**A content object may be REWRITTEN between calls, and it is.** Every drawn-region caller owns one `KBotToolTipContent` and rewrites its fields before each `ShowAt`, so what decides "this label is already up" is the TEXT, not the object identity. A guard on the reference alone stuck the label on the first thing a control ever showed: on the lane surface, moving from one marker to another inside the same lane left the previous marker's name standing, and only leaving the whole control put it right. Two consequences, both deliberate:
- a request whose text differs from what is on screen always goes through, same object or not;
- when the label is already open, the swap happens **immediately**, without the initial delay — a second delay would leave one thing's name standing over another for half a second.

**Different looks on one form**: `SetStyleFor(ctrl, Style.Clone())` — the style is a VALUE, not a component. Do not widen a control's internal tooltip object.

## A click silences the label — SLICE-0035-03

A mouse button going down (any button) puts out every label on screen and drops the ones waiting. The clicked object gets no label until the pointer leaves it, or the wheel moves something else under it. `KBotToolTipClickBlock.vb` does it with one message filter per UI thread; hosts wire nothing.

For an ordinary control the «object» is the control. A control that paints its own items MUST implement `IKBotToolTipZones` (`ToolTipObjectAt(clientPoint)` returns what a label would describe there, Nothing = nothing), otherwise a click would silence the whole control. `ShowAt` with `owner = Nothing` is never silenced (a message shown in answer to a click).

## KBotToolTipContent
`Text`, `BodyImage` and `TableXml` supply the body. `HeaderText`, `FooterText`, `HeaderIcon`, `FooterIcon` and `Style` can override the style. When present, `TableXml` takes precedence over `Text` and the table supplies its own optional header and footer rows.

## Table tooltips — SLICE-0035-02

Set `TableXml` to the existing `<table>` format with `<header>`, `<row>` and `<footer>` elements containing `<cell>` elements. Widths, padding and row heights are logical pixels at 96 DPI. The parser accepts an optional XML declaration. Invalid XML produces an explanation in the tooltip.

```vb
Dim content As New KBotToolTipContent With {
    .HeaderText = "Disponibil",
    .TableXml = "<table><header><cell>Cont</cell><cell>Valoare</cell></header>" &
                "<row><cell>401</cell><cell>125,00</cell></row></table>"}
tips.ShowAt(grid, content, Cursor.Position)
```

Long tables keep their table header and footer visible when the host forwards wheel input via `ScrollTable(rows)`. A `True` return means the table consumed the wheel movement. The tooltip window itself stays transparent to mouse hit testing.

## KBotToolTipStyle
`BackColor`, `ForeColor`, `BorderColor` (Empty = theme, C1), `BorderWidth = 1`, `CornerRadius = 6`, `Font` (unset = the requesting control's font), `Padding`, `MaxWidth = 420` (wraps beyond it), `Header` / `Footer` (`KBotToolTipBand`), `Separator` (`KBotToolTipSeparator`), `Clone()`. All px are logical (C2).

- `KBotToolTipBand`: `Kind`, `Visible = True`, `Text`, `Font` (unset = body font; the header bolds itself), `ForeColor`, `BackColor` (Transparent = the label background), `TextAlign = MiddleLeft`, `Icon`, `IconSize`, `IconGap = 6`, `Padding`, `HasContent`.
- `KBotToolTipSeparator`: `Visible = True`, `ForeColor`, `Width = 1`, `Inset = 0`, `Margin = 4`, `IsDrawn`. Drawn ONLY between two sections that are both visible.

## KBotRichText — the markup engine (`Public Module`, pure)
Markup: `<b>`, `<i>`, `<u>`, `<color=#RRGGBB>`, `<back=#RRGGBB>`, each closed by its pair. An UNRECOGNISED tag stays on screen as literal text, so a typo is visible instead of vanishing. API: `Parse(rawText, baseFont, baseColor)` → `List(Of RichRun)`; `Layout(runs, g, maxWidth)` → `RichLayout` (lines + size); `Draw(g, layout, bounds, align)`; `DisposeDerivedFonts(runs, baseFont)`.

## Limits
- Sizes come out in the DPI of the `Graphics` you pass — the engine scales NOTHING; the caller must already have picked the right font (C2).
- Derived fonts are created by `Parse`: the caller MUST call `DisposeDerivedFonts` (the base font is borrowed and is never disposed).
- The tree has its OWN parser (`AdvancedTreeControl.ParseRichText`, `Friend Shared`, tied to its internals). Same markup, separate code — do not route one through the other.
- No links, no images inside the body, no per-run alignment, no tail/arrow pointing at the target.
- `KBotToolTipWindow` is `WS_EX_NOACTIVATE`: the label never takes focus and cannot be interacted with.
