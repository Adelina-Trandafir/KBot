# KBotCaptionBar

Title bar for borderless forms (`FormBorderStyle.None`): icon + title on the left, control box on the right, window drag from the free area. All colours from the active scheme.

`CaptionBar/KBotCaptionBar.vb` (+ `.ThemeButton.vb`, `.Selectors.vb`, `ThemeSchemeChangedEventArgs.vb`) `Control` · sealed · partial · Toolbox · `IThemedControl`, `IPopupAnchor` Conventions: [C1..C9](../CONTROLS.md). Status: covered by `KBotCaptionBarOptionButtonTests`, `KBotCaptionBarThemeButtonTests`.

## API — bar
- `IconImage: Image` — Empty leaves the title flush left.
- `ShowClose = True` (slice 0112) — False hides the X completely (the message box does it for questions that must be answered); the other buttons keep their slots.
- `ShowMinimize = False`, `ShowMaximize = False` (maximize also enables double-click on the drag area). A dialog gets close only.
- `ShowHistoryButton = False` (0097-09) — optional history shortcut, leftmost in the caption-button group (before options/theme/help). `HistoryButtonClick`, `HistoryButtonHoverChanged`, `HistoryButtonBounds`, `HistoryButtonHot`. The host supplies the history; an `IPopupAnchor` popup opened synchronously from the click keeps this button lit. AVACONT's application settings control it independently of the ribbon history shortcut; the caption shortcut is off by default.
- `ApplyTheme(scheme)`

## API — options button (left of the control box)
- `ShowOptionsButton = False`, `OptionButtonImage`, `OptionButtonPadding`, `TintOptionButtonImage = True` (recolours the glyph so it follows the theme; turn off for a coloured icon)
- `OptionButtonActive`, `OptionButtonBounds` (read-only), `OptionButtonClick` event.

## API — theme button (`KBotCaptionBar.ThemeButton.vb`)
Second icon button, left of the control box, that drops the scheme menu.
- `ShowThemeButton = False` — one flag is all a host needs.
- `ShowTextScaleSlider = True` — the text-size slider row at the top of the menu, shown only while `ThemeManager.WritesFormFont` is on. It snaps at `TextScaleSnapPoints` (100 / 110 / 125 %).
- The menu is slider + separator + selectable schemes, nothing else (operator request, 20.09.2026). "Font din temă", "Opțiuni temă…" and "Stiluri…" left the menu; the first two live in the settings window, page "Temă".  `ShowThemeOptions` / `ShowThemeEditor` no longer exist.
- `ThemeButtonImage`, `ThemeButtonPadding = 2`, `TintThemeButtonImage = True`
- `ThemeButtonActive`, `ThemeButtonBounds` (read-only)
- `ShowThemeMenu()`, `ThemeSchemeChanged As EventHandler(Of ThemeSchemeChangedEventArgs)`

The menu builds itself here, not in the host: `MainForm` used to own ~100 lines of it that a second bordered form would have had to copy.

## API — title selectors (`KBotCaptionBar.Selectors.vb`, slices 0097 / 0097-03)
Painted drop-downs after the title, addressed by name: `SelectorUnit` (drawn with 2+ choices), `SelectorYear`, `SelectorSector`, `SelectorKind` (1+ choices; each has a dim label before the box). `SelectorKind` («Tip factură») is the invoice-kind selector of the E-Factura window (sales / purchases); it is not drawn until the host gives it choices.
- `SetSelectorItems(selector, items, key)`, `ClearSelector(selector)` (overloads without a name = unit)
- `GetSelectorKey`, `SetSelectorKey` (does not raise the event), `SetSelectorShown` (host hides one), `SetSelectorConcealed` (slice 0113-07: never drawn nor picked, shown-only borrowed choices included (pickable borrowed ones are still drawn); it keeps its choices and key, so the host still uses it as a state holder; the application's bar conceals `SelectorSector`)
- `SelectorChanged` — `Selector` + `Key`; the selector moves only when the host sets the key.

## API — maximised popup window (`KBotCaptionBar.PopupWindow.vb`, slice 0113-05)
Run-time only. The application's bar uses it while a popup window is maximised and has no caption bar of its own.
- `PopupWindowTitle` — bold, after the title and the selectors.
- `CloseButtonEnabled`, `HistoryButtonEnabled` — False draws the button dimmed and inert.
- `SelectorsLocked` — True: only a borrowed selector that may be picked opens; the others are drawn dimmed.
- `BorrowSelector(selector, items, key, canPick)`, `ClearBorrowedSelectors()` — other choices drawn in place of the bar's own, which stay as the host holds them. A pick raises `BorrowedSelectorChanged`, not `SelectorChanged`.
- `IsSelectorOffered`, `GetSelectorItems`, `PickSelector`, `SelectorsStateChanged` — what a host needs to mirror another bar.

## Behaviour
- The host does NOT re-apply the theme after a choice — `ThemeManager.SetScheme` broadcasts to every open form. `ThemeSchemeChanged` is for EXTRA work only (a scheme-dependent icon).
- The slider row uses an `@`-prefixed key (`@TextScale`) so a user scheme cannot collide with it.
- Implements `IPopupAnchor`, so the button stays lit while its menu is open.

## Limits
- Needs a borderless form; on a form with a system frame you get two title bars.
- Button tooltips are supplied by the host through hover events (options and history); the other caption buttons have no built-in tooltips.
- The optional history button uses its own slot; all other caption buttons and the title limit move together.
