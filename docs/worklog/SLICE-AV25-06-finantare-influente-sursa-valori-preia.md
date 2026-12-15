# SLICE-AV25-06 - Finantare.Org: influentele rectificarilor, «Sursa valori», butonul «Preia», coloane XML scoase

Cererea Adelinei (11.12.2026). Slice automat (clasificatii = AVnn). Ajutor 0000-256.

## Ce s-a schimbat si de ce

1. **Coloana «Sursa valori»** in Clasificatii: `Clasificatii_Buget.SursaValori` si `Clasificatii_Rectificari.SursaValori` (TINYINT, implicit 1): **1 = manual, 2 = preluat din Finantare.Org, 3 = preluat si modificat manual**. Se arata ca ultima coloana de date in grila de buget si in cea de rectificari (`ClasificatiiBugetView`). Serverul decide valoarea: rand nou = 1; la UPDATE, daca randul era 2 si cele patru trimestre se schimba, devine 3 (`clasificatii_edit.py`, conditia e in `SET`, pusa INAINTE de trimestre ca sa citeasca valorile vechi). Clientul nu trimite niciodata sursa.
2. **Butonul «Preia»** in fereastra «Finantare.Org - diferente» (`FinantareDiferenteForm`, acum `KBotModalForm` deschisa prin `AvacontMain.ShowModalAsync`, cu **«Preia» in ribbon, capatul din dreapta**, cheia `finantare_preia` facuta in designerul `AvacontMain`, plus «Inchide» al ribbonului; fara bara de jos): casete de bifat pe randuri (si pe antetele de grup); randurile cu clasificatie pornesc bifate. «Preia» (dupa o intrebare Da/Nu) scrie randurile bifate prin `POST /api/forexe/nomenclatoare/clasificatii/preia-finantare` (`clasificatii_preia_finantare.py`, tot-sau-nimic, sursa = 2). Buget initial: versiune de buget cu data versiunii (daca exista una cu aceeasi data, se inlocuieste pe loc; nu se sterge nimic). Rectificare: daca clasificatia are exact una cu acelasi document, se inlocuieste pe loc; niciuna = rand nou; mai multe = refuz cu mesaj. Dupa succes: `DataChangeBus.Raise(Buget)`, randurile preluate dispar din fereastra.
3. **Rectificari = influente.** Robotul apasa «Download influente excel» la rectificari (lista din `finantare - Buget Excel.wfl` are acum `buton` si `tip` cu rezerva dupa butonul din rand) si «Download Excel» la initial. Se salveaza in ORG_* **doar influentele** (aceleasi coloane Trim1..Trim4). Comparatorul nu mai scade doua versiuni: influentele fisierului se compara direct cu rectificarile K-BOT cu acelasi document. Scoase: `LiniiUltima`, `?linii=1`, `_linii_versiune`, `Difference`.
4. **Coloanele XML scoase.** Scriptul `sql/AV25_06_modificari_sursa.sql` (partea 2) sterge din `ORG_BugetCheltuiala` si `ORG_BugetVenit` coloanele CodProgBug, Sect, CbAn0..CbAnUlt, CaAn0, LimitaCaAn0 (cele din poza). Codul vechi XML scos: `finantare_buget.py` (helperii mutati in `finantare_buget_trim.py`), `FinantareBugetRobot`, `F1103.vb` (`NormalizeCui` mutat in `FinantareExcelReader`), `ApiClient.FinantareBuget.vb`, `finantare - Buget.wfl`, metodele XML din `IFinantareApi`, tipurile `FinantareIstoric/-Salvat/-Linie`. Pagina Setari > Finantare.Org ramane **doar cu contul** (e-mail + parola; robotul foloseste contul): scos arborele istoricului si butonul «Descarca bugetele».

## Scripturi pe SURSA (de rulat de Adelina; «Interogare pe SURSA» > «Ruleaza pe SURSA», apoi «Sincronizeaza unitatile»)

- `sql/AV25_06_modificari_sursa.sql` - **un singur script de structura**: adauga `SursaValori` la Clasificatii_Buget / Clasificatii_Rectificari si scoate coloanele XML din ORG_BugetCheltuiala / ORG_BugetVenit. Se ruleaza, apoi se publica fisierele Python noi (pana atunci nu merge doar descarcarea veche cu XML).
- `sql/AV25_06_org_sterge_date.sql` - **date, o singura data, in «TOATE BAZELE»** (nu trece prin sync): goleste ORG_BugetCheltuiala, ORG_BugetVenit, ORG_Buget, ca robotul sa aduca toate versiunile din nou (initial = tot bugetul, rectificare = influente). Nu atinge contul (ORG_FinantareCont), Clasificatii_Buget si Clasificatii_Rectificari. Inlocuieste scriptul de reluare doar pe rectificari, scos.

## Fisiere

Server: `PYTHON/routes/forexe/clasificatii_edit.py`, `clasificatii_preia_finantare.py` (nou), `finantare_buget_trim.py`, `__init__.py`; `finantare_buget.py` sters.
Client: `KBot.Domain/Nomenclatoare.vb` (`SursaValori`, `Sursa`), `Finantare/FinantareComparatie.vb`, `FinantareTrim.vb`, `FinantareBuget.vb`, `FinantareExcel.vb`; `KBot.Api/ApiClient.Nomenclatoare.vb`, `ApiClient.FinantareTrim.vb`, `INomenclatoareApi.vb`, `IFinantareApi.vb`; `KBot.App/Avacont/Nomenclatoare/ClasificatiiBugetView(.Designer).vb`, `FinantareDiferenteForm(.Designer).vb`, `FinantareClasificatiiFlow.vb`, `Finantare/FinantareExcelRobot.vb`, `Setari/Views/SetariFinantareView(.Designer).vb`; `KBot.Forexe/WorkflowCatalog.vb`, `KBot.Forexe.vbproj`, `finantare - Buget Excel.wfl`. Sterse: vezi punctul 4. Ajutor: `contabil/nomenclatoare/clasificatii.md`, `contabil/setari.md`.

## Verificare

`dotnet build src/KBot.App -c Debug` (in folder separat): 0 erori, 0 avertismente. `ast.parse` curat pe cele trei fisiere Python. Nimic rulat (nici teste, nici robot, nici server, nici ecran).

## Neverificat / amanat

- **Robotul nu a rulat cu «Download influente excel».** Se presupune ca apasarea deschide aceeasi fereastra («Exportam si coloanele cu Credite de Angajament», butonul «Salveaza») ca la «Download Excel»: fisierul de proba `Surse/Finantare.Org/Rectificare 15 influente.xlsx` are si coloanele de credite de angajament, deci probabil da. Daca fereastra nu apare, pasul «Astept fereastra» expira cu mesaj.
- Cititorul de Excel citeste coloanele «... Trimestrul 1..4» si pe fisierul de influente (antet «Influente Trimestrul N»), dar nu a fost pornit pe el.
- **Limita:** fisierele se sterg dupa citire si salvare, iar urmatoarea rulare aduce doar versiunile pe care serverul nu le are. Deci diferentele unei versiuni apar **o singura data**, in rularea care a adus-o; daca inchizi fereastra fara «Preia», rularea urmatoare nu le mai arata. De hotarat daca comparatia trebuie refacuta si din versiunile deja salvate in ORG_*.
- Nimic nu a fost vazut pe ecran (coloana «Sursa valori», casetele, butonul «Preia» din ribbon, fereastra de diferente ca fereastra modala peste «Clasificatii», una peste alta). Cheia unica la buget (IdClsf+An+DataInceput) face ca un buget initial preluat in aceeasi zi cu unul existent sa-l inlocuiasca.
- Scriptul de stergere a coloanelor este si pentru `ORG_BugetVenit` (aceleasi coloane); poza arata o singura tabela. Daca sync-ul nu duce `DROP COLUMN` pe unitati, de verificat dupa rulare.
- Nimic comis, nimic publicat pe server.
