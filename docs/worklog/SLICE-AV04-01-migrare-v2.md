# SLICE-AV04-01 - «Migreaza v2» in AVC.Migrator

26.11.2026. Slice dat de operator. **Cod gata, build AVC.Migrator 0/0. Script nerulat, buton neprobat, nicio bază atinsă.**

Din 27.11.2026 (ME01-43) nu mai exista un al doilea buton: regulile de aici sunt singurul drum al AVC.Migrator
([SLICE-ME01-43](SLICE-ME01-43-avc-migrator-un-singur-drum.md)); numele de fisiere si de butoane de mai jos sunt cele de dinainte.

## Ce face

Migrarea unica a configurarilor (subunitati, conturi, parteneri, jurnale, sabloane de operatii si de salarii), fara operatii
si fara sume. Hotararile: [PLAN_AV_MIGRARE_CONFIGURARI.md](../PLANS/PLAN_AV_MIGRARE_CONFIGURARI.md). Regulile pe pasi:
[README AVC.Migrator](../../src/AVC.Migrator/README.md).

## Fisiere

- `sql/AVACONT/Configurari/Migrare/AV04_01_chei_migrare_v2.sql` (nou): cheia contului = `SimbolCont`; cheia primara a
  jurnalelor = codul (`IdJurnal` ramane unic), `SursaSector` optional; coloanele cu numerele Access pe cele patru tabele de
  sabloane; cade cheia «o linie pe forma». Se ruleaza ca «Interogare unica», nu prin «Sincronizare schema» (ordinea la mutarea
  cheii primare).
- `src/AVC.Migrator/V2/` (nou): `AvcV2`, `AvcConturiV2Step`, `AvcParteneriV2Step`, `AvcJurnaleV2Step`.
- Sabloane: pasii existenti citesc `AvcContext.V2`; cititoarele mutate in `AvcSablonOperatiiSet.vb` / `AvcSablonSalariiSet.vb`
  (marimea fisierelor).
- `AvcCatalog.CreateV2`, `AvcSql.HasUniqueIndex`, `AvcPlanContSet.Validate(..., k_v2)`, `AvcPartnerRow.CodClient`,
  `Views/AvcMigratorForm.V2.vb` (butonul si scrierea, comuna cu «Migreaza»), designer, `.vbproj`.
- Citirea jurnalelor in pasii vechi suporta `SursaSector` gol.

## Scrierea pe grupuri (27.11.2026, cerută de operator)

**Cod gata, build AVC.Migrator 0/0. Nerulat dupa aceasta schimbare.**

Inainte (jurnalul din 27.11, `000_DEMO`, COMMIT): scrierea a durat 81 s, cate un drum de ~40 ms pentru fiecare rand si
pentru fiecare cautare.

- `V2/AvcBulk.vb` (nou): cate 200 de randuri intr-un INSERT, in mod strict; grup refuzat din cauza unui rand = reluat rand
  cu rand, randul numit, totul anulat.
- `V2/AvcKeyLookup.vb` (nou): partenerii si clasificatiile se cauta dintr-o intrebare; comparatia o face baza de date.
- Conturi, parteneri, jurnale: pe grupuri. Sabloane: `AvcSablonOperatiiStep.V2.vb` / `AvcSablonSalariiStep.V2.vb` (noi);
  pasii vechi scriu tot rand cu rand.
- O diferenta: doua coduri de partener din acelasi fisier Access pe care baza le socoteste egale (de exemplu difera doar prin
  diacritice) opresc acum migrarea cu randul numit; inainte al doilea era sarit.

## Serverul si ferestrele K-BOT (27.11.2026, cerute de operator)

**Cod gata; build KBot.App 0/0; fisierele Python compileaza. Nimic probat, serverul nepublicat.**

- Jurnale fara sector si sursa: `jurnale.py`, `JurnaleForm` (fara coloana «Sursa»), `JurnalInfo` / `ApiClient.Jurnale`.
- Sectorul si sursa unui sablon de operatii = ale subunitatii lui: `sablon_operatii.py` (si cheia clasificatiei la tip M),
  `NoteC_contari_ajutatoare.py`, `SablonOperatiiView`. Orice jurnal se poate alege: `NoteC_editor.py`, `note_manuale.py`.
- «Operatii diverse»: numai sabloanele subunitatii (un sablon fara subunitate nu mai apare si e refuzat): `NoteC_diverse.py`,
  `OperatiiDiversePage`.
- Conturile se vad dupa sector si sursa, nu dupa subunitate: `conturi.py`, `solduri.py`, `subunitati.py` (numaratoarea),
  `NoteC_reguli.py`, `note_manuale.py`, `modificare_date/operatii/lista.py`; `PlanContConturiView` spune cand un cont salvat are alta
  sursa decat subunitatea. Soldurile initiale sunt ale contului: doua subunitati cu aceeasi sursa vad aceleasi sume.
- Stergerea unei subunitati ramane blocata de conturile adaugate in ea (cheia straina pe `IdSubunitate`).
- **Doua linii de aceeasi forma raman refuzate** la salvarea sablonului si la facturi / plati (operator, «RAMANE REFUZAT»).
  Migrarea le aduce in continuare. Refuzul **nu** atinge sabloanele «Diverse» (tip A): liniile lor nu au forma (migratorul
  o lasa goala, grila nu o arata), deci au oricate linii; sablonul «compensare united west/bing go solution» se poate salva.
  Il poate primi numai un sablon cu clasificatie (tip M), iar in cele doua fisiere niciunul de facturi / plati nu are doua
  linii pe aceeasi forma (verificat 26.11.2026).

Pentru proba: fisierele Python pe server, aplicatia publicata, iar fiecare baza folosita cu scriptul AV04_01 rulat.

## Modificare pe loc (27.11.2026, cerute de operator)

**Cod gata; build KBot.App 0/0; fisierele Python compileaza. Nimic probat, scriptul nerulat, serverul nepublicat.**

Regula operatorului: in contabilitate datele nu se modifica prin stergere si recreare.

- Script nou `sql/AVACONT/IntroducereDate/Operatii/AV04_01_oper_linie_sablon.sql` («Interogare unica», SURSA + unitati,
  **inaintea** fisierelor de pe server): `TZ_Oper.IdSablonLinie`, cheie straina la `TZ_SablonOperatiiLinie.IdLinie`
  (RESTRICT). Operatiile mai vechi raman cu coloana goala; nu se potriveste nimic dupa cont.
- `sablon_operatii.py`: randul cu cheie se modifica, cel nou se adauga, se sterge numai randul pe care cererea nu il mai are;
  un rand cu operatii nu se sterge (refuz care il numeste); GET spune `areoperatii`. `NoteC_scriere.py`: operatia facuta
  dintr-un sablon retine linia (diverse, facturi, plati, contari); nota manuala nu.
- Fereastra «Sabloane»: `SablonOperatiiView.UsedLines.vb` (nou) refuza stergerea unui rand / a unei operatii cu operatii
  inainte sa dispara din ecran si cere ambele conturi pe un asemenea rand. Modificarea ramane libera; debitul si creditul
  operatiilor nu se ating.
- `forexe/partner_links.py` (coduri de angajament ale partenerului): randul schimbat se modifica pe cheia lui; codul de
  angajament schimbat pe toate randurile unei legaturi o redenumeste (daca noul cod nu are deja una), altfel randurile trec
  la cealalta cu cheile lor; se sterge numai ce a scos operatorul (rand, indicator golit, legatura ramasa fara niciun rand).

Celelalte locuri care sterg si rescriu (FOREXE, e-Factura, VERCON) raman cum sunt deocamdata (operator).

## Transferul operatiilor pe o baza v2 (27.11.2026, cerute de operator)

**Cod gata, build AVC.Migrator 0/0. Nerulat.**

- `AvcOperatiiLookups` (folosit de «Operatii» si «State de salarii»): jurnalul dupa cod, contul dupa `SimbolCont`; nu se mai
  trece prin sector+sursa sau prin subunitatea contului.
- **«State de salarii» pe o baza adusa cu «Migreaza v2»** (aprobat de operator): randul de stat isi gaseste randul de sablon
  in baza, dupa numerele Access pastrate de v2 (`AvcSalTemplateRef.LoadByAccessKeys`: unitate + `IDS`; fel + `IDVA` / `IDPC` /
  `IDPN`), sau intre cele aduse de pasul «Sabloane de salarii» din aceeasi rulare. Bifa CM si pozitia: din sablonul din baza.
  Datele (copii `Surse\RawExport`): ISJ 10 state, 51 ANG, 170 VA, 214 PC, 24 PN, 99 EDUSAL; LOCAL nimic; numerele de sablon
  ale tuturor randurilor se regasesc intre cele scrise de v2 (jurnalul `20261127_103719`).
- Legatura operatie - rand de sablon (cod gata, aprobat de operator; build 0/0, nerulat): «Operatii» scrie `IdSablon` dupa unitate
  + `IDA` si `IdSablonLinie` dupa randul din `DefaNote` cu acelasi debit si credit (`AvcSablonLinks`, apoi `IdLinieAccess`). Ce nu
  iese exact ramane gol si apare la verificare ca avertisment. Cere scripturile `AV04_01_chei_migrare_v2` si
  `AV04_01_oper_linie_sablon`. Pe copii: din 400 de operatii cu `IDA`, 397 dau exact un rand, 3 niciunul, 0 mai multe.
