# SLICE-AV25-04 - Finantare.Org: ce e nou se decide din ORG_Buget, fisierele se sterg

Cererea Adelinei (11.12.2026): verificarea daca o versiune exista deja NU are ce cauta pe disc; se verifica tabelul `ORG_Buget`, de acolo se stie si ultima versiune descarcata; fisierele de pe disc se sterg automat dupa descarcare. Comparatia: daca aduce toate odata, compara toate; daca aduce un singur fisier, compara numai pe acela.

Eroarea care a pornit-o: `[WaitForJS] Timeout dupa 10s. Ultimul rezultat: '0'` (pasul care numara versiunile): cand nu era nimic nou de adus, numarul era 0, iar modul `truthy` al executorului (`WorkflowExecutor.Actions.WaitForJS.vb`, linia cu `<> "0"`) refuza textul `"0"`.

## Ce s-a schimbat

- `finantare - Buget Excel.wfl`: pasul `Numar` accepta orice numar (`compare="regex"`, `expectedValue="^\d+$"`), deci 0 nu mai e eroare.
- `FinantareClasificatiiFlow`: lista „cunoscute" = `k_istoric.IdSalvate` (din `ORG_Buget`, prin `GET /api/forexe/finantare/bugete-trim`), nu fisierele de pe disc. Dupa citire si salvare, `FinantareExcelRobot.DeleteFiles()` sterge subfolderele rularilor (si pe cele vechi); daca nu poate, problema se arata in mesajul operatorului.
- `FinantareExcelRobot`: `LocalVersions` si `versiuni.json` nu mai exista; `DeleteFiles` e nou.
- **Versiunea dinaintea unei rectificari se citeste de pe server, nu din fisier:** `GET /api/forexe/finantare/bugete-trim?linii=1` (`finantare_buget_trim.py`, `_linii_versiune`) trimite, pentru cea mai noua versiune salvata, liniile de cheltuieli din `ORG_BugetCheltuiala` (sursa, ClsfF, ClsfE fara puncte, Trim1..4). `ApiClient.GetFinantareTrimAsync` le pune in `FinantareTrimIstoric.LiniiUltima`; `FinantareComparator.Compare(..., k_before)` le foloseste ca "versiunea dinainte" a primei versiuni de comparat (o rectificare = bugetul ei minus acesta). `LineKey` compara codurile fara puncte (fisierul scrie `65.04.02`, serverul `650402`). Veniturile nu se compara, deci nu sunt trimise.
- Ajutor: `contabil/nomenclatoare/clasificatii.md`, sectiunea «Bugetul de pe Finantare.Org» (0000-254).


## Fisiere

`finantare - Buget Excel.wfl`, `FinantareExcelRobot.vb`, `FinantareClasificatiiFlow.vb`, `FinantareTrim.vb`, `PYTHON/routes/forexe/finantare_buget_trim.py` (`py_compile` ok; **trebuie publicat de Adelina**), `ApiClient.FinantareTrim.vb`, `FinantareComparatie.vb`, `HelpContent/contabil/nomenclatoare/clasificatii.md`. Copii inainte de modificare: `_undo/AV25-04/` (cu `undo.ps1`).

## Verificare

`dotnet build src/KBot.App` (iesire separata, aplicatia rula): 0 erori, 0 avertismente. Nimic rulat, nu s-au rulat teste.

## Neverificat

- Nu s-a rulat robotul: nici cazul 0 versiuni noi, nici cazul cu o rectificare noua. Ruta noua (`?linii=1`) nu e publicata si nu a fost rulata; cu serverul vechi, `linii` lipseste si o rectificare noua primeste mesajul «nu exista versiunea dinaintea ei».
- Cele 16 versiuni de ieri au fost descarcate cu codul vechi; daca ele nu sunt in `ORG_Buget` (salvarea pe server cere SQL `AV25_01` rulat si ruta `finantare_buget_trim.py` publicata - vezi AV25-01), urmatoarea rulare le aduce din nou pe toate.
- Daca pagina arata randurile inainte de a afisa datele, primul pas poate intoarce o lista goala prea devreme (vechi, necorectat aici).
- Robotul XML din Setari («Finantare.Org») are acelasi tipar (`FinantareBugetRobot.LocalVersions`, pe disc); nu a fost atins.
- Nimic comis.
