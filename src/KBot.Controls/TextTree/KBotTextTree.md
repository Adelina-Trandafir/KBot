# KBotTextTree

Read-only, owner-drawn tree of pre-formatted text (slice TTRN-01). First user: the release notes («Istoric versiuni»).

`TextTree/` — `KBotTextTree.vb` + `.Layout.vb` + `.Painting.vb` + `.Input.vb` + `.Designer.vb`, `KBotTextTreeNode.vb` (node + `KBotTextTreeKind`). `Control` · sealed · partial · Toolbox · `IThemedControl`. Conventions: [C1..C9](../CONTROLS.md). Status: **look screen-verified by the operator (18.12.2026)**; selection, copy and the menu not recorded separately.

## Kinds and nesting
`KBotTextTreeKind` = `Header` (big line, no expander, parents nothing) · `Title` (level 0) · `Subtitle` (under the last Title) · `Content` (bullet, under the last Subtitle, else the last Title) · `Plain` (a plain line on its own: content font, no bullet, no expander, parents nothing). `AddNode(kind, text)` decides the parent from the kind and the rows before it; **no indentation is parsed**. Release notes: version = Title, group = Subtitle, change = Content.

## API
- Data: `AddNode`, `Clear`, `Nodes` (roots), `BeginUpdate`/`EndUpdate`, `NewNodesExpanded = True`; node: `Kind`, `Text`, `Parent`, `Children`, `Depth`, `HasChildren`, `Expanded`, `Tag`.
- Levels: `CollapseTo(kind)` (that kind and below closed, kinds above opened), `ExpandTo(kind)` (that kind and above opened), `ExpandAll`.
- Look: `IndentWidth = 18` (logical px), `Font`, `HeaderFont` / `TitleFont` / `SubtitleFont` / `ContentFont` (Nothing = derived from `Font`: header 1.25x bold, title 1.1x bold, subtitle bold italic, content as is). Colours: palette only (Header and Subtitle = accent, the rest = text).
- Selection: `SelectAll`, `ClearSelection`, `HasSelection`, `SelectedText(indented)`, `CopySelection(indented)`.

## Behaviour
- Rows wrap to the width and have different heights; own `KBotScrollBar`; wheel; Up/Down/PageUp/PageDown/Home/End scroll.
- Click on the triangle, or double click on a Title / Subtitle line, opens / closes it. Opening / closing clears the selection.
- Drag on text selects characters across rows; only OPEN rows are selected.
- `Ctrl+C` = selected text, plain, one row per line. `Ctrl+Shift+C` = 2 spaces per depth, «- » kept on Content lines. `Ctrl+A` = all open rows.
- Right click on blank space: «Restrânge la Titlu», «Restrânge la Subtitlu», «Restrânge tot», separator, «Desfă la Titlu», «Desfă la Subtitlu», «Desfă tot». A Header has no expander, so «Restrânge tot» ends the same as «Restrânge la Titlu».

## Where it stops
No editing, no per-row focus or keyboard open/close, no search, no drag and drop, no per-row colours.
