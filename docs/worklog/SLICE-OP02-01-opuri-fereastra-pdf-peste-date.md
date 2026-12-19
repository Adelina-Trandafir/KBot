# SLICE-OP02-01 - «Ordine de plata»: the tree moves to its own window, the PDF of the order is shown over the data

Date of the work: 09.12.2026 (first committed in `8b6c34faa` together with OP01-01 and AV02-10..16). **This worklog was written afterwards (19.12.2026)**,
from the code, the git commit and the deployment registry (`docs/deployment/pending`, slice `SLICE-OP02-01`), because no worklog existed and the help
already cited the slice. It is a reconstruction, not the author's own notes.

## What changed and why (operator's request as the registry records it)

- **The tree of the orders moved out of the page into `OpuriForm`**; `OpuriPage` («OP Cod Bare») keeps only the data of the order selected. The window and the
  page talk through `OpuriEventArgs.vb` (list read -> the window builds the tree from `Lines`; PDF written -> the window shows it) and `OpuriPage.Orders.vb`.
  `OpuriForm.Ribbon.vb` / `OpuriRibbon.vb` carry the ribbon of the window.
- **The PDF «Ordin de plata» of the order selected is shown in the window, over the data, the tree staying** (`OpuriForm.Page_PdfReady`: a `FacturaPdfViewer` in `pnlPdf`,
  made the first time a PDF is shown; `HidePdf` gives the data back). The PDF is written by `Pdf/OpPdfWriter.vb` (+ `OpPdfLayout`, `NumberWordsRo`, `Pdf417Shapes`),
  with black boxes and lines and the text centred vertically.
- **Payer filled when «+» is pressed; the payer's bank is «Trezoreria Statului»** (`OpuriPage.Parteneri.vb`, constant `PayerBank`).
- **The commitment code comes after the beneficiary** on the page.
- **Missing treasury code:** the button «Completeaza codul» sends the operator to `SubunitateEditForm` with the cursor in «Cod trezorerie»
  (`FocusTreasuryCode`); the field (`SursaCont`) must look like `24A` (two digits and the letter of the chosen source), checked on save.

## Files touched

`src/KBot.App/Avacont/IntroducereDate/Operatii/`: `OpuriForm.vb` / `.Designer.vb` / `.Tree.vb` / `.Ribbon.vb`, `OpuriPage.vb` / `.Designer.vb` / `.Orders.vb` / `.Parteneri.vb`,
`OpuriEventArgs.vb`, `Pdf/OpPdfWriter.vb`; `src/KBot.App/Avacont/Configurari/PlanCont/Views/SubunitateEditForm.vb` (+ `.Designer.vb`); `src/KBot.App/KBot.App.vbproj`;
help `contabil/nomenclatoare/ordine-de-plata.md` (tag `OP02-01`).

## Not verified in this write-up

The drawing details of the PDF and the exact flow of «Completeaza codul» were not re-read line by line; the description above is what the code, its comments and the registry say.
Whether the operator tested it on screen is not recorded anywhere I could find.
