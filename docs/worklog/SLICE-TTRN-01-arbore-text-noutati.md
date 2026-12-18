# SLICE-TTRN-01 — KBotTextTree: arbore de text preformatat, primul loc «Istoric versiuni»

Cerut de operator (18.12.2026): un control care imbina arborele cu caseta de text, ca datele preformatate (noutatile) sa se vada ca un arbore cu header, titlu si continut, expander in fata, indent pe nivel si fonturi diferite pe nivel. `KBotSqlBox` ramane neatins. Plan: `docs/PLANS/PLAN_TEXTTREE.md`. **Inchis 18.12.2026, dupa ce Adelina l-a vazut pe ecran.**

## Starea finala

- **Control `KBotTextTree`** in `KBot.Controls/TextTree/` (doar citire, desenat de noi, `IThemedControl`; documentat in `KBotTextTree.md`):
  - Tipuri de rand `KBotTextTreeKind`: `Header`, `Title` (versiunea), `Subtitle` (grupul ADECHIT / VERCON / KBOT), `Content` (o schimbare), `Plain` (adaugat in TTRN-02). Parintele il hotaraste tipul si ordinea la `AddNode`; nicio indentare nu se citeste din text.
  - Triunghi in fata randurilor cu copii, punct la `Content`; indent pe nivel (`IndentWidth`, pixeli logici); font pe tip; randurile se rup pe latime; `KBotScrollBar`; rotita si tastele de derulare.
  - Clic pe triunghi sau dublu clic pe un Titlu / Subtitlu desface / strange.
  - Selectie pe litere, peste mai multe randuri; `Ctrl+C` = text simplu, `Ctrl+Shift+C` = cu indent (2 spatii pe nivel, «- » la continut), `Ctrl+A` = tot ce e deschis. Se copiaza doar randurile deschise.
  - Clic dreapta pe spatiul gol: meniu `CustomPopup` cu «Restrânge la Titlu», «Restrânge la Subtitlu», «Restrânge tot», separator, «Desfă la Titlu», «Desfă la Subtitlu», «Desfă tot».
- **«Istoric versiuni»**: `SetariIstoricView` (pagina `IstoricVersiuniPage`) foloseste controlul; `ReleaseNotesText.FillTree` il umple din `NOUTATI.md` (versiune = Titlu, grup = Subtitlu, schimbare = Continut); doar ultima versiune porneste desfacuta. Pagina e in fereastra principala, deci arborele sta intr-un panou care se redimensioneaza cu ea (fara SplitContainer cu un panou gol).
- Fisiere: `TextTree/KBotTextTree.vb`, `.Layout.vb`, `.Painting.vb`, `.Input.vb`, `.Designer.vb`, `KBotTextTreeNode.vb`, `KBotTextTree.md`; `KBot.Controls.vbproj` (3 `<Compile Update>`, comentariul de familii, `FileVersion` 1.86.25.0); `CONTROLS.md`; `Update/ReleaseNotesText.vb`; `Setari/Views/Comune/SetariIstoricView.vb` + `.Designer.vb`; ajutor `HelpContent/contabil/actualizare.md` (eticheta `TTRN-01`).

## Verificare

`dotnet build`: 0 erori, 0 avertismente. Aspectul: **vazut pe ecran de Adelina, arata bine.** Selectia pe litere, copierea, meniul de pe spatiul gol, schema intunecata, DPI mare: rulate si verificate de operator (18.12.2026).

## Nefacut / ramas

- `FileVersion` din `KBot.App` nebumpat (il intreaba `push-update.ps1`).
- Ajutorul: sub-slice `0000-NN` nealocat; descrierea sta in sectiunea existenta, cu eticheta `TTRN-01`. Captura `istoric-versiuni` e veche (arata RichTextBox).
- Tastele sageti doar deruleaza (nu exista nod curent).
