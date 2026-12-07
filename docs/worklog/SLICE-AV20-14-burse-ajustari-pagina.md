# SLICE-AV20-14 - Ajustari la pagina «Burse»: latimi, «Importa Stat», DGV beneficiari (03.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md). Dupa [AV20-13](SLICE-AV20-13-burse-partener-banca.md). Cerere: Adelina, 03.12.2026.

## Ce s-a facut

- **Coloana din stanga** (arborele si cele doua liste de sabloane) cu 25% mai ingusta: 560 -> 420 (logic, 144 dpi) in cele trei despartitoare; alinierea de sus (clasificatia, optiunile) ramane pe aceeasi linie (566 -> 426).
- **Ribbon**: «Importa Excel» -> **«Importa Stat»**; click-ul deschide un meniu (`CustomPopup`, la cursor) cu «Import din Excel» (iconita `cells`) si «Import din OPME» (iconita `xml_import`, adaugata ca resursa din `Surse\ICONS\xml_import.png`). Excel deschide fereastra de import de pana acum; **OPME arata un mesaj «nu este disponibil inca»** (importul OPME nu exista: planul il are la MAI TARZIU).
- **DGV beneficiari**: coloana «Nr.» scoasa (si `k_row("nrcrt")` din pagina); «Nr. OP» este prima coloana (dupa caseta de bifat); toate coloanele de date au filtrare (`ShowColumnFilter`), caseta de bifat nu; grupare (`EnableGrouping` + `AllowGrouping`) doar pe «Nume titular» si «Nume copil».
- **Ajutor**: `contabil/nomenclatoare/operatii.md`, sectiunea «Burse» (coloane, «Importa Stat»), etichetele `AV20-14, 0000-207`.

## Fisiere

`BursePage.Designer.vb`, `BursePage.vb`, `BursePage.Ribbon.vb`, `AvacontMain.Designer.vb`, `My Project/Resources.resx` + `Resources.Designer.vb`, `Resources/xml_import.png`, `HelpContent/contabil/nomenclatoare/operatii.md`.

## Verificare

Build `KBot.App` 0/0 (iesire separata: `bin\Debug` era blocat de K-BOT pornit). **NERULAT, NEVAZUT PE ECRAN.**

## Ramas

- Iconita pentru «Import din Excel»: in proiect nu exista una; s-a folosit `cells`. De inlocuit daca Adelina da alta.
- Importul din OPME: de definit (ce fisier XML, ce se importa).
- Capturile sectiunii `Burse` raman de facut.
