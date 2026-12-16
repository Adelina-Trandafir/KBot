# SLICE-0066-04 — Scalare la 100% / 125% / 150% (15–16.12.2026) — ÎNCHIS

Ferestre salvate la 150% se tăiau sau arătau altfel la 100% / 125%. Confirmat de operator: **merge**.

## Cauze găsite și regula care a rămas

| Cauza | Regula de acum |
|---|---|
| Un setter din designer (`AutoFitToTheme`, `ScaleAbsoluteStyles`) făcea tabelul să-și fotografieze măsurile înainte să existe formularul: dpi citit 96, iar rândurile rămâneau aceiași pixeli pe orice ecran. | `KBotTableLayoutPanel` nu fotografiază cât nu are deasupra un container care scalează (sau handle). |
| Banda `Dock = Top/Bottom` are înălțimea din designer, rândurile pot crește peste ea. | Banda crește singură până la rânduri + padding, doar când nu încap. |
| `ScaleAbsoluteStyles = False` ținea rândurile nescalate. | Scos din 9 designere. Nu se mai pune pe tabele cu câmpuri. |
| Fiecare câmp avea regula lui de mărime (combo își impunea înălțimea, data nu spunea niciuna, lățimea întinsă se cerea înapoi și coloana nu mai scădea). | `FieldMetrics` (`KBot.Theming`), singura: locul dă înălțimea, minim o linie de text + aer; un câmp întins nu cere lățime. |
| Tabel, arbore și grilă aveau fiecare formulele lor. | `DpiScaler` (`KBot.Theming`), singurul care citește scara, convertește, rotunjește și citește dpi-ul din designer. |
| `KBotNavList` măsura butonul doar cu semibold, deși Calibri 9pt e mai lat: «…» la 100%. | Butonul se măsoară cu cel mai lat dintre fontul obișnuit și semibold. |

## Cum se probează

- `.\tools\DpiShots\Run-DpiShots.ps1` (cu aplicația închisă): construiește Debug în `tools\DpiShots\out\bin`, schimbă scalarea ecranului principal la 100 / 125 / 150%, fotografiază ferestrele, scrie raportul în `out\run-<timp>\` și pune scalarea la loc. Apelul Windows folosit (`SPI_SETLOGICALDPIOVERRIDE`) nu e documentat: `SPI_GETLOGICALDPIOVERRIDE` dă **minus indicele scalării recomandate**, nu pasul curent, de aceea scriptul verifică după fiecare schimbare.
- În DevHarness: «Raport DPI» (sonda la 96 / 120 / 144, `Logs\dpi_report.txt`).
- În Debug, `KBotNavList` scrie în `Logs\nav_text_fit.log` când taie un text.

## Rezultat final (16.12.2026)

- 11 ferestre reale la 100 / 125 / 150%: **0 `FAIL`**, câmpurile de pe același rând egale. `FAIL`-urile din raport sunt numai ale sondei (texte de bară puse intenționat prea lungi).
- După mutarea pe `DpiScaler`: 36 din 42 de poze identice pixel cu pixel cu rularea de dinainte; diferă numai cele două ferestre corectate atunci în designer (`SalariiPage`, `FacturiPlatiPage`).
- `KBot.Controls` 1.86.19.0, `KBot.Theming` 1.14.3.0. Build `KBot.App` 0 erori, 0 avertismente. Nicio suită de teste rulată.
- Help: nimic de scris.

## Rămas în afara probei

- Ferestrele care cer server nu se pot fotografia: login, o parte din Setări, filele din «Aplicație».
- Restul controalelor cu măsuri proprii nu au fost luate unul câte unul (rotunjesc deja prin `DpiScaler` unde folosesc `ScaleDpi`).
- `KBotFilterPopupFilterView` păstrează `ScaleAbsoluteStyles = False` (popup fără scalare proprie, numerele sunt la 96 dpi).

## Unde e codul

`KBot.Theming`: `FieldMetrics.vb`, `DpiScaler.vb`. `KBot.Controls`: `Table/`, `Tree/…Dpi.vb`, `DataView/…Dpi.vb`, `NavList/`, `Combo/`, `TextField/`, `Calendar/KBotDatePicker.vb`. `KBot.DevHarness`: `Internal/Dpi*`, `DpiShotRunner.vb`, `Tests/DpiReportHarnessTest.vb`. `KBot.App`: `Program.vb` (`--dpi-shots`, doar Debug) și designerele ferestrelor corectate. `tools\DpiShots\`.
