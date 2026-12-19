# SLICE-POP0-01 - custom popup: one height for every element, hover look from the icon bar, input rows

Date: 19.12.2026. Family **POP** (custom popup menu, `CustomPopup`). Operator requests in the session «Custom popup element styling».

## What changed and why

- **One height.** `ItemHeight` default is now 30 (logical px) and it is the height of EVERY element: rows, sliders, combo, text box (an input row
  used to take the height of its control and came out taller). 0 keeps the old "from the font" behaviour. Control height = row - 2 x 2 px air.
- **No air above the first / below the last row** (`PadYLogical` 4 -> 0): the lit first / last row reaches the frame like in any menu.
- **Hover look** (`CustomPopup.Hover.vb`): the lit row is filled with the icon-bar colour fading to the popup colour, on the side opposite the
  bar, and the fill slides in from the bar side over `HoverSlideMilliseconds` = 300 (0 = at once, ease-out). Text keeps `ItemForeColor`
  (`HighlightBackColor` / `HighlightForeColor` now serve only the slider and the preview tiles). The only timer runs just during a slide.
- **Input rows (combo, text box):** the pointer over the control or the air around it lights the WHOLE row (`SetInputHover`, the real controls
  report enter / leave, `OnMouseMove` covers the air). Their rounded corners are painted with the colour of the lit fill:
  new `IBackdropProvider` (KBot.Theming), read by `ThemeShapes.BackdropColor`, implemented by `CustomPopup`.
- **Text box in a popup:** never vertical padding (`TextPadding` top/bottom 0) and single line (`Multiline = False`), so the text is centred and not cut.
- **Combo in a popup:** `KBotComboBox.HoverLook` (new, default True) is False there: the lit row shows the hover, the box adds no outline / face of its own.

## Files touched

`src/KBot.Controls/Popup/`: `CustomPopup.vb`, `CustomPopup.Hover.vb` (new), `CustomPopup.Inputs.vb`, `CustomPopup.Input.vb`, `CustomPopup.Painting.vb`,
`CustomPopup.RowFont.vb`, `CustomPopup.md`; `src/KBot.Controls/Combo/KBotComboBox.vb`; `src/KBot.Controls/KBot.Controls.vbproj`;
`src/KBot.Theming/IBackdropProvider.vb` (new), `src/KBot.Theming/ThemeShapes.vb`.

## Test results

`dotnet build` of KBot.Controls and KBot.App: 0 errors, 0 warnings. Tested by the operator on screen (19.12.2026). No unit tests written (rule).

## Known limits

- The corner colour of a combo / text box is ONE colour per control (the fade sampled at the middle of the control), so the two corners can differ slightly from the exact gradient.
- Help: recorded in 0000-274 (the right-click menu of the CFPP editor); no help text describes the hover colour.
