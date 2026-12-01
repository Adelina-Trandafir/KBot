# SLICE-AV02-08 - «Modificare operatii»: panoul lateral ramane vizibil

Request of the operator, 28.11.2026.

- The page `ModificareOperatiiForm` keeps the side panel of the main window on screen beside it, whatever the setting «Meniul lateral sta in spatele
  machetelor» says; the page takes the width that is left. No other page changes.
- How: the marker interface `IKeepsSidebar` (`src/KBot.App/Views/Comune/IKeepsSidebar.vb`), read by `AvacontMain.ApplySidebarPlacement`. With the setting
  ticked the panel stands as on «Acasa»: unfolded, without the fold button.
- The tooltip of the setting (`SetariAplicatieView.Designer.vb`) names the exception.
- Column of the kind: no caption in the header (the Excel export keeps «Tip»); the icon has one colour per `TZ_Documente.Fel`: E brown, P green, manual
  (empty) orange, A dark purple, I black, ANG dark blue, VA blue, PC lighter blue, PN pale blue; any other kind keeps the accent of the theme. The hues
  live in `src/KBot.Theming/CategoryColors.vb` (a light and a dark value each).
- Letters in the icon, grid display only: salary kinds two letters in a wider frame (ANG «AN», VA «RE», PC «VI», PN «PN»); the others one letter.
- Operator's text read as: «manuale - albastru - un portocaliu» = orange; «ev» among the salary kinds = VA.
- Help: tag `AV02-08` in `panou-lateral.md`, `modificare-operatii.md`, `setari.md`.
