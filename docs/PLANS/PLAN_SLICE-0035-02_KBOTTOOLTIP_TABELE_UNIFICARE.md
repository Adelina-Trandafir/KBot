# SLICE-0035-02 — Tabele și tooltipuri desktop în `KBotToolTip`

**Stare** — închis în documentație. Implementare și probe locale finalizate.

## Comportament păstrat

- **Arbore.** Tooltipul se dimensionează după text sau după lățimea coloanelor și înălțimea rândurilor din tabel. [Documentația arborelui](../../src/KBot.Controls/Tree/AdvancedTreeControl.md#tooltips)
- **Grilă.** Cu `OverlayCell` activ, tooltipul se extinde din colțul stânga-sus al celulei. Păstrează înălțimea rândului când textul încape pe lățimea disponibilă și trece pe mai multe rânduri când e necesar. Grila transmite rotița unui tabel derulabil afișat. [Documentația grilei](../../src/KBot.Controls/DataView/KBotDataView.md#tooltips)
- **Notă manuală.** În Debit și Credit, celula afișează simbolul contului sau codul partenerului. Denumirea apare în tooltip, iar dropdownul afișează codul și denumirea.

## Interfața comună

`KBotToolTipContent.TableXml` acceptă formatul XML existent, cu antet, rânduri, subsol și formatarea celulelor. `ScrollTable` derulează rândurile de date. Arborele, grila și AvacontPush folosesc `KBotToolTip`. Grila folosește `CellTooltipTextProvider` pentru textul afișat peste celulă și `CellTooltipTableProvider` pentru conținutul afișat lângă cursor. [Referința componentei](../../src/KBot.Controls/ToolTip/KBotToolTip.md#table-tooltips--slice-0035-02)

## Probe locale

- Cinci cazuri au avut poziții, dimensiuni și capturi identice pixel cu pixel cu versiunea de referință, la scările aplicației de 100% și 150%. Au fost comparate două tabele de arbore, un tooltip de text în arbore și tooltipurile de grilă pe unul și pe mai multe rânduri.
- Proba a verificat și derularea prin componentă și prin rotița grilei, precum și închiderea tooltipului. Aplicația de probă și capturile temporare au fost șterse.
- `KBot.App` și `KBot.Sync` s-au compilat cu 0 erori și 0 avertismente. Auditul a verificat prefixul `p_` pentru 144 de parametri din codul lucrat.
