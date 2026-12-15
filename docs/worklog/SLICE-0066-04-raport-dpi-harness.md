# SLICE-0066-04 — Raport DPI în DevHarness: sonda pentru ferestrele care se taie la 100% / 125% (15.12.2026)

Cerere (operator, 15.12.2026): aceeași fereastră («Dispoziții bugetare», salvată la 144 dpi) arată corect la 150%, dar la 100% și 125% banda de sus se taie (casetele NUMĂR / DATA / CCB / CAP). Grila e bine, tabelele cu casete / combo / date nu. Cerut: (1) un formular de test în harness care scrie un raport ce se **adaugă** la fișier (nu se șterge singur, buton de ștergere), pe care îl citește Claude; (2) mai târziu, **un singur obiect de calcul** prin care trec toate controalele custom. Planul: `docs/PLANS/PLAN_DPI_ONE_CALCULATOR.md`. Slice dat de Adelina (`0066-04`, fiindcă `0066-03` era deja luat).

## What changed and why
Acesta e **pasul 1 din plan: măsurătoarea**. Nu s-a schimbat niciun control și nicio fereastră a aplicației; doar DevHarness (Debug).

- Test nou în harness: «Raport DPI — casete, combo, date, tabele, containere (0066-04)». Deschide `DpiReportForm`: butoane **Rulează măsurătorile (96/120/144)**, **Șterge raportul**, **Reîncarcă**, **Deschide folderul**, **Închide**, textul raportului dedesubt.
- «Rulează» deschide `DpiProbeForm` de trei ori. Sonda reia **exact** structura lui `DispozitiiForm` (formular modal > tabel > panou > `SplitContainer` > tabelul `tlyAntet` cu `AutoFitToTheme = False`, rânduri 34/46, padding 10/6/2/8, `Dock = Top` cu înălțime fixă 100, apoi grila), plus o coloană de casete (`KBotTextBox`, `KBotTextField`, `KBotComboBox`, `KBotDatePicker`, `KBotButton`) o dată într-un tabel cu rânduri fixe (`tlyLeft`) și o dată libere într-un panou (`pnlLoose`, mărimi și poziții fixe). Valorile din Designer sunt la 144 dpi, ca în fereastra reală; constructorul le **restampilează** la 96 sau 120 (înmulțește toate mărimile, marginile, padding-urile, rândurile/coloanele fixe, splitterul și scrie `AutoScaleDimensions`) înainte de prima autoscalare, ca și cum formularul ar fi fost salvat pe alt ecran.
- După două ture de mesaje (potrivirea temei, textul, trecerile tabelului) sonda se citește singură (`DpiMeasure`) și se închide. Regula unică a valorilor așteptate: **autorat × DeviceDpi / ștampilă × zoom**.
- Fiecare rulare **adaugă** secțiuni în `<AppDir>\Logs\dpi_report.txt`; fișierul nu se șterge decât cu butonul. Fiecare linie e OK / WARN / FAIL cu valoarea măsurată lângă cea așteptată.

Ce verifică raportul: pentru fiecare tabel `designDpi` citit față de ștampilă (`DESIGN-DPI`), valoarea logică capturată a fiecărui rând (`ROW-LOGICAL`), rândul live față de cel așteptat (`ROW`, `ROW-SHRUNK`, `ROW-GROWN` cu cererea fiecărui copil), padding-ul, coloanele fixe, înălțimea benzii față de regulă (`BAND-HEIGHT`) și **dacă rândurile + padding-ul încap în bandă** (`BAND-FIT`), copiii tăiați de părinte (`CLIPPED`), mărimea controalelor libere (`SIZE`), poziția splitterului, înălțimea casetei față de cât cere textul (`TEXT-HEIGHT`), fontul (`FONT`).

**Ipoteza de verificat cu primul raport** (nu e dovedită; din citirea codului și din cele trei capturi): primul rând rămâne ~34 px la toate scalările, ceea ce se potrivește cu `KBotTableLayoutPanel.ReadDesignDpi` care citește `AutoScaleDimensions` ale formularului **după** ce platforma l-a actualizat la dpi-ul curent. Atunci `DesignDpi` ar ieși 96 / 120 în loc de 144, valoarea logică ar fi 34, iar rândurile n-ar mai scala, în timp ce înălțimea benzii (`Dock = Top`) e scalată de platformă. Raportul spune asta direct pe linia `DESIGN-DPI` și `ROW-LOGICAL`.

## Files touched
- `docs/PLANS/PLAN_DPI_ONE_CALCULATOR.md` (nou)
- `src/KBot.DevHarness/Internal/DpiProbeForm.Designer.vb`, `DpiProbeForm.vb` (sonda)
- `src/KBot.DevHarness/Internal/DpiMeasure.vb` (măsurătorile și regulile)
- `src/KBot.DevHarness/Internal/DpiReportStore.vb` (fișierul raportului)
- `src/KBot.DevHarness/Internal/DpiReportForm.Designer.vb`, `DpiReportForm.vb` (fereastra raportului)
- `src/KBot.DevHarness/Tests/DpiReportHarnessTest.vb` (intrarea din harness, descoperită prin reflecție)

## Test results
`dotnet build src\KBot.DevHarness\KBot.DevHarness.vbproj -c Debug`: **0 erori, 0 avertismente**; tipurile noi sunt în `KBot.DevHarness.dll`. **Sonda NU a fost rulată** (nicio suită, nicio fereastră deschisă); nici o cifră din raport nu există încă.

## Unverified / deferred
- Raportul nu există până nu-l rulează Adelina la 100%, 125% și 150%. Apoi Claude îl citește și se hotărăște ordinea pașilor 2–6 din plan.
- Ipoteza de mai sus (citirea design dpi) e doar o ipoteză.
- Nu s-a modificat versiunea `FileVersion` a `KBot.DevHarness` (proiect de test, Debug).
- Help: nimic de scris (fereastră doar de dezvoltare).
