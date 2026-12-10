# SLICE-AV25-01 - butonul «Finantare.Org» din Clasificatii

Cererea Adelinei (10.12.2026). Slice automat (clasificatii = AVnn): AV25-01, primul numar de dupa cel mai mare folosit (AV11 era liber, dar scriptul a aratat o gaura).

## Ce s-a schimbat si de ce

In ribbonul din dreapta, la grupul «Clasificatii», un buton nou **«Finantare.Org»** (iconita pe care o are deja pagina Finantare.Org din Setari). La click:

1. Fisierele Excel de pe calculator se iau asa cum sunt; robotul aduce doar versiunile care nu sunt pe disc (prima data: toate), ca la «Descarca bugetele» din Setari.
2. Fiecare versiune: se citeste doar «Download Excel» (tot bugetul, pe trimestre). **Ce a schimbat o rectificare nu se descarca si nu se salveaza: se calculeaza** ca diferenta dintre bugetul ei si cel al versiunii dinaintea ei (ordine: data, apoi numarul de pe site; o linie lipsa dintr-o parte conteaza zero; liniile cu aceeasi sursa si aceleasi coduri se aduna). O rectificare fara versiune anterioara nu se poate compara si se spune in mesaj.
3. **Salvarea pe server** (omisa la prima varianta, adaugata dupa observatia Adelinei): fiecare versiune citita se salveaza intreaga, o singura data, cu trimestrele bugetului, legata de Clasificatii doar prin cheie (SS + cod functional + cod economic; venituri: SS + capitol/subcapitol/paragraf). O versiune cu o linie fara clasificatie unica se refuza (409) cu liniile numite; ea ramane totusi in comparatie.
4. Compararea cu clasificatiile anului (`FinantareComparator`): linia se potriveste dupa sector+sursa, cod functional si cod economic (doar chei).
5. Daca exista diferente, se deschide `FinantareDiferenteForm`: clasificatia, ce schimba, data, cat era, cat este, diferenta, diferenta pe fiecare trimestru. **Nu scrie nimic in clasificatii.** Fara diferente nu se deschide nimic (regula «fara bare informative»).

**De ce Excel si nu XML:** XML-ul F1103 da doar suma anuala (`cb_an_0`); Clasificatiile tin trimestrele, iar Excelul le are.

**Motivul** (coloana «Motiv» de pe site = numarul documentului rectificarii) se pastreaza la descarcare, in `versiuni.json` din folderul fiecarei rulari, pentru ambele roboti: noul (Excel) si cel vechi (XML, doar `motiv` in plus).

**Regulile comparatiei** (alese de mine, de confirmat):
- bugetul initial de pe finantare.org se compara cu versiunea de buget K-BOT in vigoare la data lui (in K-BOT se adauga ca rand nou, nu inlocuieste initialul de 1/12);
- o rectificare se compara cu rectificarile K-BOT care au acelasi document (Motiv), insumate pe trimestre; fara ele, «cat era» = 0;
- diferenta apare daca un trimestru difera cu cel putin un ban;
- venituri: nu se compara (numarate si lasate deoparte); o linie fara clasificatie in K-BOT apare cu «clasificatia nu exista in K-BOT»;
- se iau doar versiunile cu data din anul ferestrei; cele de pe disc se compara de fiecare data, deci o diferenta ramane vizibila pana o rezolvi.

## Fisiere atinse

Noi: `src/KBot.Domain/Finantare/FinantareExcel.vb` (cititor .xlsx fara biblioteca), `FinantareComparatie.vb`; `src/KBot.App/Finantare/FinantareExcelRobot.vb`; `src/KBot.App/Avacont/Nomenclatoare/FinantareClasificatiiFlow.vb`, `FinantareDiferenteForm.vb` + `.Designer.vb`; `src/KBot.Forexe/Workflows/finantare - Buget Excel.wfl`.
Modificate: `src/KBot.Domain/Finantare/FinantareBuget.vb` (Motiv, Tip, EsteInitial, Data), `src/KBot.App/Finantare/FinantareBugetRobot.vb` (citeste `motiv`), `src/KBot.Forexe/Workflows/finantare - Buget.wfl` (`motiv` in lista), `WorkflowCatalog.vb`, `KBot.Forexe.vbproj`, `src/KBot.App/Avacont/Nomenclatoare/ClasificatiiForm.vb`, `Avacont/AvacontMain.Designer.vb`, `AvacontMain.vb`, `KBotForm/Navigation/KbotForm.Nomenclatoare.vb`, `HelpContent/contabil/nomenclatoare/clasificatii.md` (ajutor 0000-249).
Server (NEPUBLICAT, NERULAT): `sql/AV25_01_org_buget_trimestre.sql` **adauga doar coloane in tabelele existente** (fara tabele noi): `ORG_Buget`.`DataVersiune` / `Motiv` / `Tip`, iar `ORG_BugetCheltuiala` si `ORG_BugetVenit`: `Trim1..4` (NULL-abile). `PYTHON/routes/forexe/finantare_buget_trim.py` (GET/POST `/api/forexe/finantare/bugete-trim`, importat in `routes/forexe/__init__.py`): o versiune care nu e in `ORG_Buget` se insereaza; una deja salvata din XML se **completeaza pe loc** (UPDATE, fara stergere si recreare), cu conditia ca fiecare clasificatie sa aiba o singura linie in versiune si una in Excel (altfel 409 LINII_DUBLE). `DataVersiune` NULL = trimestrele inca nesalvate. Client: `KBot.Domain/Finantare/FinantareTrim.vb`, `KBot.Api/ApiClient.FinantareTrim.vb`, `IFinantareApi` (doua metode noi). **Ordinea: scriptul pe SURSA + «Sincronizeaza unitatile», apoi publicarea `finantare_buget_trim.py` si `__init__.py` cu repornire. Pana atunci butonul spune ca coloanele nu exista.**

## Rezultate de verificare

`dotnet build src/KBot.App` (folder separat): 0 erori, 0 avertismente. `ast.parse` curat pe `finantare_buget_trim.py` si `__init__.py`. Nimic rulat (fara teste, fara robot, fara server, fara ecran).

## Neverificat sau amanat

- **Robotul Excel nu a rulat.** Selectoarele («Download Excel», `td[data-title-text='Motiv']`, titlul `Tip buget: ...`) vin din `Surse/Finantare.Org/finantare.org.html`. Nu se stie daca butoanele (directiva `excel-export`) declanseaza o descarcare pe care Playwright o prinde ca la XML.
- Cititorul de Excel a fost scris dupa cele doua fisiere din `Surse/Finantare.Org` (antetele: `CodFiscal`, `Sursa`, `CF`, `CE`, `Trimestrul 1..4`); nepornit pe ele.
- Fisierele de proba sunt ale altei unitati (CUI 2845575): robotul se opreste la prima descarcare a altei unitati, ca la XML.
- Fereastra de diferente nevazuta pe ecran (Designer scris dupa `BudgetCheckForm`, latime 1800 la 144 dpi).
- Excelul nu are sector: se foloseste sectorul robotului (02). Sursa vine din coloana `Sursa`.
- Venituri necomparate (nu exista citire a bugetelor de venituri pe toate clasificatiile dintr-o data).
- Fara diferente nu apare niciun mesaj (regula fara bare informative); daca o vrei, e o singura linie.
- Scrierea in Clasificatii (rand nou de buget initial, rectificari) NU e facuta: cererea cerea doar fereastra cu diferentele. Initialul nu poate avea aceeasi «Data inceput» ca cel de 1/12 (cheia unica `IdClsf+An+DataInceput`), deci data lui trebuie hotarata cand se scrie.
- Salvarea pe server nerulata: scriptul SQL si ruta nu au rulat nicaieri. Sectorul `02` e scris in ruta (`_SECTOR`) ca in robot; Excelul nu are sector. O versiune cu trimestrele salvate nu se rescrie. Pagina Setari > Finantare.Org va arata fara sume anuale liniile unei versiuni create de butonul din Clasificatii (nu are XML); neverificat cum arata arborele atunci.
- Nimic comis.
