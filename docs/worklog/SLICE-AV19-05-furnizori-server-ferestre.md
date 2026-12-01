# SLICE-AV19-05 — furnizorul in server si in ferestre, beneficiarii platii (01.12.2026)

Plan: [`docs/PLANS/PLAN_FURNIZORI.md`](../PLANS/PLAN_FURNIZORI.md), §7, §10, §11 (H28-H32, H34).

## Hotarari ale Adelinei (01.12.2026, scrise si in plan)

- `Parteneri_Angajamente.IdFurnizor` obligatoriu (NOT NULL), unic cu `CodAng`.
- `Parteneri_Beneficiari`: id propriu (`IdLegBen`) si pereche unica emitent-beneficiar.
- Un singur pas `AV19-05`, un singur worklog; oprire doar la sfarsit.

## Scripturi SQL (de rulat odata cu publicarea serverului, in ordine)

1. `sql/AV19_04_01_conturi_furnizor.sql` (din AV19-04, daca nu a fost rulat pe baza respectiva).
2. `sql/AV19_05_01_legaturi_furnizor.sql` (interogare unica): `IdFurnizor` pe legaturile de angajament; se opreste daca o
   legatura nu are furnizor.
3. `sql/AV19_05_02_beneficiari.sql` (pe SURSA): creeaza `Parteneri_Beneficiari`.
4. `sql/AV19_05_03_mutare_conturi_vechi.sql` (interogare unica): muta `ContIBAN` / `ContBancar` vechi in `Parteneri_Conturi`,
   pe furnizor.

5. `sql/AV19_05_04_furnizori_toate_bazele.sql` (interogare unica pe TOATE BAZELE, nerulata): da furnizor partenerilor Tip 1 cu cod
   fiscal valid (VER_CF, nu cel al unitatii) fara a intreba ANAF si fara Access: scrie in `Furnizori` codurile care lipsesc, cu
   denumirea si adresa partenerului (nesincronizat pana la «Sincronizeaza ANAF»), pune `IdFurnizor`, muta conturile partenerilor la
   furnizor. **Ordinea pe fiecare baza: `AV19_04_01`, `AV19_05_04`, `AV19_05_01`, `AV19_05_03`.** Inlocuieste «Pregatire furnizori» + migrarea
   pe bazele deja migrate; curatarea nu e necesara acolo.

6. **`sql/AV19_05_05_furnizori_complet.sql` = TOATE cele de mai sus intr-un singur fisier (1, 2 fara SURSA, 5, 3, 4 in aceasta ordine), singura interogare unica de rulat pe TOATE BAZELE.** Cele patru fisiere raman ca explicatia fiecarei parti.

7. Prima rulare pe TOATE BAZELE (01.12.2026): 13 baze s-au oprit la o legatura fara furnizor (coduri CNP, coduri care nu sunt ale unei firme), iar
   `100_ISJP` nu avea coloana `Parteneri.IdFurnizor`. Scriptul complet are acum partea 0 (coloana, din AV19_02_02) si, in partea 4, salveaza
   legaturile fara furnizor (cu indicatorii) in `Parteneri_Angajamente_FaraFurnizor` / `..._Indicatori_FaraFurnizor` inainte sa le scoata. Tabelele de
   salvare se scot in AV19-06, dupa ce operatorul a vazut ce contin.

## Server (`PYTHON/`)

- Nou: `utils/furnizori.py` (cautare, creare, sincronizare cu ANAF in `AVACONT_COMUN.Furnizori`), `utils/partner_beneficiari.py`.
- Rescris: `utils/partner_accounts.py` (titular furnizor sau cod), `partner_links.py` (legaturi pe `IdFurnizor`),
  `parteneri_edit.py` (JSON `id_furnizor`, `furnizor`, `beneficiari`, `anaf_sincronizat`), `parteneri_anaf_sync.py` (scrie la
  furnizor, coduri 2-10 cifre), `routes/inregistrare/anaf.py` (`lookup(..., with_entry=True)`).
- Adaptat: `primite_parteneri.py` (fara `EF_FurnizorPartener`, fara `leaga`), `primite_vercon.py`, `primite_contari_routes.py`,
  `primite_ke.py`, `NoteC_contari*.py`, `NoteC_partener.py`, VERCON `partners.py` si `supplier_create.py`, `ord_edit.py`
  (`beneficiari_plata`).
- Scos: `routes/parteneri.py` (`/api/parteneri/syncdb`, `/upsert`), `routes/forexe/parteneri_access.py`; `main.py`,
  `forexe/__init__.py`, `actiuni.py`, `security.py` curatate.

## Client

- `KBot.Domain`: `PartenerFurnizor`, `PartenerBeneficiar`, `Partener.IdFurnizor/Furnizor/Beneficiari`,
  `PartenerSaveRequest.Beneficiari`, `OrdDraftBenePlata`; scos `PartenerPreluare`. `KBot.Api`: campurile noi, scos
  `PreiaParteneriAccessAsync`.
- «Parteneri»: patru vederi (`ParteneriConturiView`, `…CoduriView`, `…SolduriView`, `…BeneficiariView`, fiecare cu
  designerul lui) alese dintr-o lista de navigare; linia cu furnizorul; vederea «Beneficiari» (ultimul rand gol, alegere
  din furnizorii unitatii). Codurile merg pe furnizor (cod fiscal de 2-10 cifre). Scos «Preia date din Access»
  (`ParteneriForm.Access`, butonul din ribbon, `RunParteneriAccess`).
- Ordonantare, pagina beneficiarilor: lista «Plătit către» (emitentul facturii si beneficiarii lui); nimic nu se alege singur;
  alegerea schimba denumirea, codul fiscal si conturile oferite; contul si banca se aleg din nou.

## Corectura (Adelina, 01.12.2026, H35)

Cititorii (E-Factura, contare, operatii, ORD, VERCON, legaturile de angajament, conturile dupa cod fiscal, beneficiarii) vad numai
furnizorii care au un partener in unitatea curenta: `furnizori.id_in_unit` / `in_unit`, si `EXISTS` pe `Parteneri` in
interogarea din `primite_ke.py`. Un furnizor din `Furnizori` fara partener in unitate nu exista pentru ei; mesajul trimite in
«Parteneri». Serverul compilat; nerulat.

## Verificare

- `dotnet build src/KBot.App/KBot.App.vbproj`: 0 avertismente, 0 erori. Serverul compilat (py_compile). Nimic rulat, nevazut
  pe ecran; niciun test.
- Ajutor: `0000-203`.

## Ramas / de stiut

- **Serverul din lucru nu se publica fara scripturile de mai sus** (foloseste structura noua).
- `tests/test_legacy_retired.py` mai numeste `/api/parteneri/syncdb` si `/upsert` (rutele nu mai exista): doua linii de scos;
  testele nu s-au atins.
- Contul de serviciu al serverului trebuie sa poata scrie in `AVACONT_COMUN.Furnizori` (drepturi neverificate).
- Campul «Cod fiscal» din formularul `AVC.Migrator` ramane 2842919 (de pus 21015411 inainte de o rulare reala).
- E-Factura: serverul nu mai creeaza partener; clientul nu a avut nevoie de schimbari (verificat prin compilare).
- Urmeaza `AV19-06` (scoaterea a ce nu mai e folosit: coloane vechi, `EF_FurnizorPartener`), ajutorul ramas (vezi `0000-203`)
  si sumele negative (§6.4).
