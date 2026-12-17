# AdvancedTreeControl

Owner-drawn tree: nodes with expanders, checkboxes/radios, left+right icons, a rich-text caption, an optional header band with a search bar, an optional footer band, a collapse button with a hover flyout, and a TreeListView mode that turns rows into columns.

`Tree/` contains the partial `AdvancedTreeControl`, `TreeNodeDefinition` (+ collection), `ColumnDef`, `TreeNodeFlyout`, `TreeImageKeyConverter`, `TreeLogger`, `NodeDebugInfo` and `FrmNodeDebug`. `Control` · Toolbox · `IThemedControl`, `IDpiScaledControl`. Conventions [C1..C9](../CONTROLS.md). The designer surface was verified on screen on 2026-08-08 (slice 0027). Harnesses include `AdvancedTreePlaygroundTest` and `AdvancedTreeVisualTest`.

Imported from TREEVIEW_VBA with the Access bridge cut (host form, `TrimiteMesajAccess`, the `/frm /acc /idt /log` arguments, the `SET_CHECKBOX||NodeID||State` string API). What is left is the reusable control with native events.

## Two ways to fill it
1. **Code** — `AddItem(pKey, pCaption, [pParent], [pLeftIconClosed], [pLeftIconOpen], [pRightIcon], [pTag], [pExpanded], [pLazyNode]) As TreeItem`, `Clear()`, `SelectAndReveal(node)`.
2. **Designer** — `Nodes: TreeNodeDefinitionCollection`, a FLAT list linked by `ParentKey`, with `NodeImages: ImageList` resolving every image KEY (`ImageKey`, `OpenImageKey`, `RightImageKey`, and the header/footer/search/collapse key properties) through `NodeImage(key)`. A `ParentKey` that is not found promotes the node to root. `TreeNodeDefinition` also carries `Caption`, `Tooltip`, `Tag`, `Expanded`, `HasCheckBox`, `LazyNode`.

## TreeItem (runtime node — public fields, not properties)
`Key`, `Caption`, `Children`, `Parent`, `Level`, `Expanded`, `CheckState` (`TreeCheckState`), `LeftIconClosed`, `LeftIconOpen`, `RightIcon`, `LazyNode`, `Bold`, `Italic`, `NodeForeColor` / `NodeBackColor` (Empty = inherit / transparent), `IsLoader`, `IsRadioSelected`, `Tooltip` (always shown when set), `HasCheckBox`, `ShowRightIconOnHover`, `ColHeaderText` (pipe-separated column names for dynamic columns), `Cells: Dictionary(Of String, CellData)` where `CellData` = `Value` + `BackColor` + `ForeColor`, `Tag`, `IsLastSibling`, `SetExpanded(value, [expandParent])`.

## Caption markup
`<b> <i> <u> <color=#RRGGBB> <back=#RRGGBB>` (own parser, `AdvancedTreeControl.ParseRichText`, `Friend Shared` — the general engine is [KBotRichText](../ToolTip/KBotToolTip.md), which is deliberately separate). `~~~` splits the caption into a left and a right part; `LeftTextWidth` / `RightTextWidth` (0 = dynamic) and `PaddingSeparatorGap` control the split. `RightTextColumn` (slice 0087, logical px from the control's left edge, 0 = off) overrides them: the right part starts at that X on EVERY row, left-aligned, whatever the level -- a real second column (code | name); the left part is cut before it.

## Selection, checks, radios
`SelectedNode`, `OldSelectedNode`, `CheckBoxes = False`, `SetItemCheckState(item, state)` with `TreeCheckState` = `Unchecked` | `Checked` | `Indeterminate`, `RadioButtonLevel = -1` (the level that gets radios; -1 = off), `SetRadioSelected(item)`, `HasNodeIcons = True`.

### Several rows at once (`MultiSelect`, slice 0061)
`MultiSelect = False`. Turned on, Ctrl and Shift pick several rows the way Windows does: Ctrl toggles one, Shift takes the range from the anchor. `SelectedNodes` (screen order, never Nothing), `SelectedNodeCount`, `IsNodeSelected(node)`, `SelectNodes(nodes)`, `ClearNodeSelection()`, event `SelectedNodesChanged`.

- **One root at a time.** A group never spans two roots (a root = the level-0 ancestor). Ctrl/Shift on a row of another root starts a new group there instead of extending.
- `SelectedNode` stays what it always was — the focus row, always inside the group, and the only row that gets the selection BORDER (the rest only get the fill). Writing it from outside collapses the group to that one row.
- A plain click inside a group collapses it on mouse **up**, not down, so that the press can start a drag of the WHOLE group. `DragGroupFor` feeds `TreeDragStartEventArgs.Items` (which the host may trim) and the target reads `Sources` on the drag-over / drop args — one row or many, the host writes one loop.
- Keyboard: Shift + arrows/Home/End/PgUp/PgDn stretch the range; Ctrl+A takes the focus row's whole root (root row itself excepted). Both are inert with `MultiSelect` off.
- `Clear()` forgets the group — the rows it named are gone anyway.

### Where the dragged row would land (`SetDropPreview`, slice 0061)
For trees where the position of a row is NOT the operator's choice (a receipt chain is ordered by the snapshot's hour), a frame around the row under the cursor lies. During the drag the host can call `SetDropPreview(root, ghosts)` with `TreeDropGhost(index, caption)` positions computed in the RESULTING order: the root lights up whole (dashed, in `DragHighlightColor`) and a ghost row appears at each position. `ClearDropPreview()` takes them down, and `CancelDrag` / `OnDragLeave` already call it, so a drop, an ESC or leaving the window all clean up on their own. Ghosts are real `TreeItem`s (`IsDropGhost = True`) inserted in the root's `Children`, so they paint, scroll and measure like every other row; a drag-over that lands on one is reported to the host as its parent.

### Moving nodes within a tree (`RepositionByDND`, slice 0093-07)

`RepositionByDND` is available under **K-BOT: DND** and defaults to `False`. Set it to `True` to drop a node or a selection onto another node in the same control. The destination becomes their parent and opens to show the moved rows. Selected descendants travel with their selected ancestors. A destination that is within a moved subtree or is still waiting for its children is refused. `NodeDragStarting` can cancel or trim the selection. For a valid destination, `NodeDragOver.Allow` starts at `True` and the host can veto the drop.

The destination's children sort by Romanian caption text by default. When captions are compound, or the tree is sorted by numbers, dates or in descending order, set `RepositionComparer` at runtime to compare the underlying values in the screen's chosen order. The comparison runs before any node is detached.

`NodesRepositioned` fires once per completed move. `MovedNodes` lists the nodes moved directly, `PreviousParents` maps each to its previous parent, and `NewParent` is the destination. `Hierarchy` captures the loaded tree in display order, with a `Node` and its `Parent` on each entry. It includes collapsed and filtered branches and excludes temporary rows. The host can use this event to save the resulting relationships in its data model.

## Events
`NodeMouseDown` · `NodeMouseUp` · `NodeDoubleClicked` · `NodeChecked` · `NodeRadioSelected(nodeOn, nodeOff)` · `RequestLazyLoad(sender, item)` · `RightIconClicked` · `HeaderRightIconClicked` · `FooterRightIconClicked` · `FooterLeftIconClicked` · `SearchFinished(matchingItems, searchText)` · `SearchFilterChanged` (the search filter turned on, changed or went off, also when the text drops under 3 characters or the band closes; read `SearchFilterActive` / `IsShownBySearch(item)` then) · `CollapsedChanged(collapsed)` · `SelectedNodesChanged` · drag: `NodeDragStarting` / `NodeDragOver` / `NodeDropped` (host-managed drop) / `NodesRepositioned` (move within the tree).

## Geometry (all logical px, C2)
`ItemHeight = 22`, `Indent = 10`, `ExpanderSize = 12`, `CheckBoxSize = 16`, `LeftIconSize`, `RightIconSize`, `RootExpander = True`, `SetAutoHeight()`, and the `Padding*` family in `.Paddings.vb`: `PaddingHeaderLeft`, `PaddingTreeStart`, `PaddingSelectionLeft`, `PaddingTreeTop`, `PaddingTreeEnd`, `PaddingExpanderGap`, `PaddingTreeLineHMargin`, `PaddingCheckBoxGap`, `PaddingIconGap`, `PaddingSeparatorGap`, `PaddingTooltipIconHit`, `RightIconRightPadding`, `SearchClearButtonPadding`.

## Right icon
`ShowRightIconOnHover = False` (per control) and `TreeItem.ShowRightIconOnHover` (per node). A hover-only icon does NOT reserve caption width — the text runs full width and narrows under the cursor. `ReserveRightIconSpace = True` buys the fixed gutter back.

## Header band
`HeaderVisible = False`, `HeaderHeight = 32`, `HeaderCaption`, `HeaderTextAlign`, `HeaderFont`, `HeaderLeftIcon` / `HeaderRightIcon` / `HeaderSearchIcon` (+ their `*IconKey` designer counterparts, `HeaderIconSize`, hover colours, tooltips), `HeaderBackColor`, `HeaderForeColor`, `HeaderBackStyle` (`Solid` or gradient) + `HeaderGradientEndColor`, `HeaderSeparatorColor/Width`.

## Search band
`SearchShow = False` — with a `HeaderSearchIcon` present the icon opens/closes the band; without one the band is permanent. `SearchDefaultText`, `SearchType` (`En_Tree_SearchType`: `SearchType_Contains` | `SearchType_StartsWith`), `SearchIn` (`En_Tree_SearchIn`: `SearchIn_Caption` | `SearchIn_Tag` | `SearchIn_Both`), `SearchMode` (`En_Tree_SearchMode`: `SearchMode_Tree` | `SearchMode_List`), `SearchShowAllLeaves = False` (a found row also shows its direct leaf children even when they do not match; branches under it still need a match; column filters still apply), `SearchBackColor`, `SearchBoxBackColor`, `SearchBarLabelText` (default `"Cautare: "`), `SearchBarLabelForeColor/Font`, `SearchBarFont` (+ `SearchBarFontName` / `SearchBarFontSize`), `SearchClearButton` + `SearchClearButtonImage` / `…ImageKey` / hover colour / padding (ESC clears), `SearchSeparatorColor/Width`.

## Footer band + collapse
`FooterVisible = False`, `FooterHeight = 28`, `FooterCaption` (+ own font, fore/back colour, `FooterTextAlign`), `FooterLeftText` (plain text on the left, no click, same font and colour as the caption; it fills the room up to the caption or the right icon, is cut with an ellipsis, and is not drawn while the caption is left-aligned or `FooterCaptionStandalone`), `FooterLeftIcon` / `FooterRightIcon` (+ `*IconKey`, `FooterIconSize`, hover colours, tooltips), `FooterBackColor`, `FooterForeColor`, `FooterBackStyle` + `FooterGradientEndColor`, `FooterSeparatorColor/Width`, `ShowFooterLeftIcon` / `ShowFooterRightIcon` / `Footer*Rect` (read-only). The caption belongs to the icons: with no visible icon (none set, or the collapse button took their side) the caption is hidden too and `FooterCaptionClicked` is not raised. Collapse: `FooterCollapseButton = False`, `FooterCollapseButtonSize = 16`, `FooterCollapseButtonPosition` (`Right` | `Left`), `FooterCollapseExpandedImage` / `…CollapsedImage` (+ their `*Key`), `MinimumCollapsedWidth = 100`, `Collapsed`, `ToggleCollapse()`, `HostOwnsWidth`, `ExpandedWidth`, `CollapseButtonTooltip` / `ExpandButtonTooltip`. Flyout while collapsed: `CollapsedFlyout = True`, `FlyoutSelectedNode = False`, `FlyoutDelay = 250` ms, `FlyoutSlideDuration = 120` ms — `TreeNodeFlyout` floats the hovered row out to the right.

## TreeListView mode
`TreeListView = False` (master switch), `DynamicColumns = True` (columns resolved per node from `TreeItem.ColHeaderText`) or `False` + `ColumnsLevel = -1` (one static band at that level), `ConfigureListMode(columns As IEnumerable(Of ColumnDef))`. `ColumnDef` = `Name`, `Header`, `Width`, `ColType` (`Text|Number|Date|Boolean`), `Align`, `Format`, plus header styling (`HeaderBackColor`, `HeaderForeColor`, `HeaderBold`, `HeaderItalic`, `HeaderUnderline`, `HeaderAlign` with `ColAlign_Inherit`). Column lines: `ColumnSeparatorColor/Width`, `ColumnHeaderSeparatorColor/Width`.

## Tooltips

`KBotToolTip` renders text and XML tables from `TreeItem.Tooltip`. The tree owns hover tracking and exposes `TooltipShow = True`, `TooltipDelayMs = 600`, `AutoHideTooltipMs`, `TooltipBackColor` / `TooltipForeColor` (also `TT_BackColor` / `TT_ForeColor`), `TooltipShowOnlyOnLeftIcon`, `TooltipShowOnlyOnRightIcon` and `TooltipPopupHandle`. The header and footer buttons use `ButtonTooltip` with `HeaderSearchIconTooltip`, `HeaderRightIconTooltip`, `FooterLeftIconTooltip` and `FooterRightIconTooltip` (C8).

## Other
- Drag: `DragEnabled = False` enables host-managed drops when set to `True`. `RepositionByDND` handles moves within the same tree. Both use `DragHighlightColor`, `DragForbiddenColor` and `DraggedItem`.
- Colours: `BackColor`, `ForeColor`, `Font`, `BorderColor` (Transparent = none) + `BorderWidth`, `HoverBackColor`, `SelectedBackColor`, `SelectedBorderColor`, `LineColor`, the `*IconHoverColor` family, `SelectionCornerRadius`, `BandColorsFromThemeOnly`, `ApplyTheme(scheme)`.
- Popup mode: `IsPopupTree = False`, `PopupGraceMs = 1500` (no node double-click is raised).
- Scrollbar: a `KBotScrollBar` (owner-drawn, `IThemedControl`), handed the scheme from `ApplyTheme`, so track/thumb/arrows come from the palette — the native `VScrollBar` + `SetWindowTheme` pair only ever bought the system dark grey, and a designer pin of `Default` left it light on the dark scheme. `ScrollBarThickness = 12` (logical px, scaled with the tree). The vertical bar sits INSIDE the border frame (inset by `BorderWidth`), so the frame stays closed next to it; `ScrollBarWidth` counts bar + border strip. `AutoScrollPosition` / `AutoScrollMinSize` are shadowed.
- Diagnostics: `TreeLogger` (Init + Debug/Info/Warn/Err/Ex/Perf, `LogFilePath`), `NodeDebugInfo` + `frmNodeDebug.ShowForNode(...)` — a full per-node dump (bounds, metrics, cells, host form) for the node inspector.
- `ProcessPropertyRequest(cmd)` — string property bridge kept from the FOREXE integration, alongside `RightClickFunction`.

## Limits
- **One font.** `Font` sizes the row AND draws the nodes; the old `TreeFont` / `FontName` / `FontSize` are gone. Do not pin `"Segoe UI, 9"` — that is the default, and writing it defeats `ApplyBaseFont`.
- The side the collapse button sits on belongs to it: that end icon is **neither drawn nor clickable** (`FooterCollapseButtonPosition = Left` hides `FooterLeftIcon`).
- With `HostOwnsWidth` (a docked/anchored host) the control does **not** write `Width` — it flips state and raises `CollapsedChanged`, and the host moves the splitter. Writing `Width` against a docking parent only flickers. `MainForm.tree_CollapsedChanged` also has to drop `Panel1MinSize` for the duration: a min size set for dragging vetoes the programmatic collapse too.
- The TreeListView column band is hover-blind on purpose (`ReservedRightIconWidth`) — a whole-control geometry must not re-lay out under the cursor.
- Vertical scrolling only for the node area; no virtualization — every visible node is walked on paint.
- General tree sorting and in-place editing are host responsibilities.
- Multi-select (0061) is **one root deep and one tree wide**: no group across two roots, no group carried between two trees, and no rubber-band selection. The drop preview does not scroll the tree to show a ghost that fell outside the viewport.
- `WndProc` is deliberately left unwrapped (the global `Application.ThreadException` net catches it) — wrapping it risks breaking the window-message contract.
