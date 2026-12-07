# SLICE-0093-08 - Arbore: text simplu in stanga subsolului; numarul de facturi in arborele «Facturi primite»

06.12.2026. Cererea operatorului: in arborele E-Factura / Primite sa se vada, in subsol, numarul de facturi existente in arbore, actualizat cand se pun filtre sau cand facturile dispar din ele. Continua [0093-07](SLICE-0093-07-arbore-repozitionare-dnd.md) (ultima felie care a atins controlul arbore).

## Ce s-a schimbat si de ce

- `AdvancedTreeControl.FooterLeftText` (categoria **K-BOT: Footer**, implicit gol, deci un arbore nou nu scrie nicio linie in designer): text simplu in stanga subsolului, ca `KBotDataView.FooterCaption` la grila. Nu apartine nici unei iconite si nu raspunde la clic; foloseste fontul si culoarea `FooterCaptionFont` / `FooterCaptionForeColor`.
- Desenul (`AdvancedTreeControl.Footer.vb`, `DrawFooterLeftText`): de la iconita din stanga (sau marginea) pana la textul din dreapta (`FooterCaption`) ori pana la iconita din dreapta; se taie cu puncte de suspensie daca nu incape. Cat timp `FooterCaption` e aliniat la stanga sau e simplu (`FooterCaptionStandalone`), textul din stanga nu se deseneaza (ar acoperi aceeasi zona).
- `FacturiCumparareView.BuildTree` apeleaza `ShowInvoiceCount(ShownItems().Count)`: «1 factura», «19 facturi», «20 de facturi», «169 de facturi». Orice filtru din meniul antetului, grupare, arhivare si orice recitire a listei trec prin `BuildTree`, deci numarul se schimba odata cu ele. `ClearAll` il goleste. «Actualizeaza» (eticheta iconitei de reimprospatare) ramane neschimbat.
- **Cautarea din antet intra in numar** (completat la cererea operatorului, 06.12.2026): controlul are evenimentul nou `SearchFilterChanged` (cautarea a pornit / s-a schimbat / s-a terminat: si la sub 3 caractere, si la inchiderea benzii; `SearchFinished` ridicat doar cand ruleaza o cautare) si doua membri de citire, `SearchFilterActive` si `IsShownBySearch(item)`, care aduc la zi multimile filtrului inainte de raspuns (randurile se pot fi schimbat sub o cautare deschisa). Cat filtrul de cautare e activ, `FacturiCumparareView` numara doar facturile al caror nod trece filtrul; o cautare fara rezultate nu ascunde nimic, deci numarul ramane cel intreg. `Tree_SearchFilterChanged` recalculeaza din ultima lista (`_countedInvoices`).
- **Optiune noua in meniul antetului arborelui: «Afisare facturi fara receptii»** (cererea operatorului, 06.12.2026): a patra alegere a grupului «Afisare» (fara operatii / cu operatii / fara receptii / din arhiva; exact una, un clic pe cea activa nu schimba nimic, regula 03EF-14). Arata doar facturile nearhivate ale anului ales care nu au nicio receptie legata (`EFacturaPrimita.Receptii` goala, lista vine deja de la server). `FacturiCumparareView`: `_onlyWithoutReceptii`, `OptFaraReceptii`, filtrul din `ShownItems`; numarul din subsol urmeaza optiunea.
- Documentatie: `AdvancedTreeControl.md` (sectiunea «Footer band + collapse»). Ajutor: `contabil/efactura/index.md`, sectiunea «E-Factura Cumparare: Facturi primite» (felia 0000-209).
- FileVersion: `KBot.Controls` 1.86.1.0 -> 1.86.1.2, `KBot.App` 1.1.6.2 -> 1.1.6.5.

## Fisiere

- `src/KBot.Controls/Tree/AdvancedTreeControl.Properties.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.Footer.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.Search.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.Events.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.md`
- `src/KBot.Controls/KBot.Controls.vbproj`
- `src/KBot.App/EFactura/Views/FacturiCumparare/FacturiCumparareView.vb` (numarul din subsol, optiunea «fara receptii»)
- `src/KBot.App/KBot.App.vbproj`
- `src/KBot.App/HelpContent/contabil/efactura/index.md`

## Verificare

Build: vezi rezultatul in `KBOT_STATUS_0090-0099.md` (randul 0093-08). Nimic rulat pe ecran.

## Nerezolvat / amanat

- Optiunea «fara receptii» nu a fost vazuta pe ecran; "fara receptii" inseamna lista de receptii legate goala (o legatura spre o receptie neadusa inca in K-BOT conteaza ca receptie).
- Numarul din timpul unei cautari nu a fost vazut pe ecran (nici golirea cautarii, nici inchiderea benzii).
- Filtrele pe coloane ale arborelui (`_colFilterActive`, doar in modul TreeListView) nu intra in numar; arborele de facturi nu le foloseste.
- Numarul si pluralul («de facturi») nu au fost vazute pe ecran.
- Nu s-a adaugat proprietatea in banca de proba `TreePlaygroundForm` (DevHarness).
