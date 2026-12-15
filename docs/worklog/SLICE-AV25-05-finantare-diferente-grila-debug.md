# SLICE-AV25-05 - Finantare.Org: grila de diferente si fisierele pastrate in Debug

Cererea Adelinei (11.12.2026), pentru fereastra «Finantare.Org - diferente fata de Clasificatii»: grila fara «Denumire», SS prima si dublata ca latime, filtrare / grupare pe Clasificatie si SS, «Ce schimba» redenumit «Document» (coloana de umplere), Data cu 50% mai lata si grupabila (zi / luna), grupare automata din grila (SS, apoi luna). In plus, doar in Debug: fisierele descarcate se pastreaza si se refolosesc cu mesaj de confirmare, ca la descarcarea angajamentului. Release ramane ca pana acum.

## Ce s-a schimbat

- `FinantareDiferenteForm.Designer.vb`: coloana «Denumire» scoasa; ordinea SS, Clasificatie, Document, Data, Cat era, Cat este, Diferenta, Dif. trim. 1-4; SS 60 -> 120; Data 100 -> 150, `ValueType = DateTime` + `Format = ShortDate`; `FillColumnKey = "schimba"` (coloana «Document», redenumita); `ShowColumnFilter` pe SS, Clasificatie si Data; `EnableGrouping = True`; doua niveluri de grupare in designer: `ss`, apoi `data` cu `DatePart = Month` (gruparea porneste din grila, nu din cod; din meniul antetului Data se poate trece pe zi sau an). Niciun nivel nu are subsol (nu exista agregate).
- `FinantareDiferenteForm.vb`: fara `ColDenumire`; data se pune ca data reala (`DataVersiune.Date`), nu ca text, ca grila s-o poata grupa.
- **Doar Debug** (`#If DEBUG`): `FinantareExcelRobot.Collect` scrie `versiuni.json` langa fisiere; `FinantareExcelRobot.TryLoadKept` gaseste cea mai noua rulare pastrata cu toate fisierele; `FinantareClasificatiiFlow.AskReuseKept` intreaba (Da = folosesc fisierele de pe disc, Nu = descarc din nou; textul e dupa «Angajamentul ... a fost deja descarcat din FOREXE»). La Nu (sau cand nu e nimic pastrat) fisierele vechi se sterg si robotul ruleaza; dupa rulare fisierele **nu** se mai sterg. In Release: ce e nou nu s-a atins (se sterg dupa citire si salvare, cum a fost in AV25-04).
- Ajutor: `contabil/nomenclatoare/clasificatii.md`, sectiunea «Bugetul de pe Finantare.Org» (0000-255); refolosirea fisierelor e doar Debug, deci nu e in ajutor.

## Fisiere

`FinantareDiferenteForm.vb`, `FinantareDiferenteForm.Designer.vb`, `FinantareClasificatiiFlow.vb`, `FinantareExcelRobot.vb`, `HelpContent/contabil/nomenclatoare/clasificatii.md`.

## Verificare

`dotnet build src/KBot.App -c Debug`: compilare curata, 0 erori si 0 avertismente BC; copierea in `bin` a esuat doar pentru ca `KBot.App` rula (PID 22124) si Visual Studio tinea DLL-urile. Nimic rulat, nu s-au rulat teste.

## Neverificat / amanat

- Fereastra nu a fost vazuta pe ecran: latimile, antetele de grup si meniul de grupare (zi / luna) de pe coloana Data sunt de confirmat de Adelina.
- Refolosirea fisierelor (Debug) nerulata: mesajul, reluarea dupa «Da» si stergerea la «Nu».
- Slice ales de mine: AV25-05 (lucrarea e a butonului Finantare.Org din Clasificatii); daca Adelina o vrea in alta familie, se redenumeste.
