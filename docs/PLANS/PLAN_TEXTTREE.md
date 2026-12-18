# PLAN_TEXTTREE - KBotTextTree (slice TTRN-01)

A read-only, owner-drawn tree for PRE-FORMATTED TEXT. First user: the release notes (`NOUTATI.md`).
`KBotSqlBox` and every other text box stay as they are.

## The control
`src/KBot.Controls/TextTree/` - `KBotTextTree` (Control, IThemedControl, sealed, partial).

| Kind | In NOUTATI.md | Shape |
|---|---|---|
| Header | top line of the file | big bold line, no expander, parents nothing |
| Title | `## 1.1.7.5 (18.12.2026)` | bold, expander, level 0 |
| Subtitle | `### ADECHIT` | bold italic, expander, child of the last Title |
| Content | `- one change` | normal, bullet, child of the last Subtitle (or Title) |
| Plain | a headline / closing question | content font, no bullet, no expander, parents nothing |

- Nesting comes from the KIND order, not from indentation: `AddNode(kind, text)` finds the parent.
- Indent per depth (logical px, scaled with DeviceDpi / 96). Fonts per kind from the control Font, or pinned.
- Rows wrap to the width; a row is one node; rows have different heights.
- Own scrollbar (`KBotScrollBar`), wheel, keyboard scroll.
- Colours: palette only (Text / Accent / TextDim / InputBack), nothing hardcoded.

## Mouse and keys
- Click on the expander, or double click on a Title / Subtitle line, opens / closes the node.
- Drag on text selects characters, across rows.
- Right click on blank space: popup with
  `Restrange la Titlu`, `Restrange la Subtitlu`, `Restrange tot`, separator, `Desfa la Titlu`, `Desfa la Subtitlu`, `Desfa tot`.
  - Restrange la X = every node of kind X and below closed, the kinds above X opened (so X is what is seen).
    With no kind under Subtitle, `Restrange tot` and `Restrange la Titlu` end the same.
  - Desfa la X = every node of kind X and above opened; the kinds below X keep their state.
- Ctrl+C = selected text, plain, one node per line, no indent, no markers.
- Ctrl+Shift+C = same text, 2 spaces per depth, `- ` kept on Content lines.
- Ctrl+A = all visible rows. Only visible (open) rows are selected and copied.
- Opening or closing a node clears the selection.

## Where it is used
`SetariIstoricView` («Istoric versiuni»), the «Ce este nou» card on «Acasa», the update offer and «Ce e nou?» (`UpdateOfferForm`).
`ReleaseNotesText.FillTree` fills the tree from the release-notes paragraphs. History: newest version open, the rest closed; an update offer: every version open.

## Left out on purpose
Editing, focus rectangle on nodes, per-node colours, drag and drop, search.
