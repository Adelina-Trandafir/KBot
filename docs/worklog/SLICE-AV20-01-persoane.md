# SLICE-AV20-01 — persoanele fizice: tabelul `Persoane` si `Parteneri.IdOm` (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §5.3 (P1-P10) si §9 pasul 1. Felia `AV20` data de Adelina pentru burse (01.12.2026).

## Hotarari ale Adelinei (01-02.12.2026, scrise in plan)

- P1: in `Persoane` intra toti partenerii cu CNP valid, oricare ar fi `Tip`.
- P2: persoana isi pastreaza randul in `Parteneri` (`CodPartener`); `Parteneri.IdOm` trimite la persoana; operatiile nu se schimba.
- P3: `Tip` ramane in `Parteneri`; `Persoane` nu tine tip (varianta A).
- P4: `Parteneri_Conturi` se leaga si de persoane.
- P5: tabelul sta in baza fiecarei institutii. P6: `IdOm` = cheia, CNP-ul unic; dublurile din Access se leaga prin CNP de acelasi `IdOm`.
- P7: `Persoane` (`IdOm`, CNP, nume, adresa, `CreatedAt` / `UpdatedAt`). P8: `DenumirePartener` ramane pana se muta cititorii.
- P9: un partener fara CNP valid ramane fara `IdOm` si apare in raport. P10: felia `AV20-01`.

## Ce s-a facut

### Scripturi SQL

- `sql/AV20_01_01_persoane.sql` (interogare unica KBotAdmin, TOATE BAZELE, **nerulata**): tabelul `Persoane`, coloanele `Parteneri.IdOm`
  si `Parteneri_Conturi.IdOm` (cheie unica `IdOm` + `IBAN`, chei straine `RESTRICT`), apoi datele: fiecare partener fara persoana cu CNP
  valid primeste persoana (numele si adresa partenerului cu cel mai mic `IdPartener` care are nume), toate codurile aceluiasi CNP primesc
  acelasi `IdOm`, conturile de pe randurile lor trec la persoana (dublurile de IBAN unite, cel mult un cont «implicit»). Se poate rula din nou.
  Dupa el: KBotAdmin «Triggere» pe bazele cu jurnal.
- `sql/AV20_01_02_verificari.sql` (de mana, doar citire): ce s-a facut; lista P9 (partenerii `Tip` 3 sau cu cod de 13 cifre fara persoana);
  persoanele cu mai multe coduri; persoanele cu mai multe conturi fara «implicit».

CNP valid = regula `vercnp` asa cum e portata in `routes/adechit/domain.py` (13 cifre; luna pana la 12, ziua pana la 31, judetul pana la 52 sau
80 / 81; cifra de control cu 279146358279), **plus prima cifra diferita de 0** (altfel `0000000000000` ar trece). Aceeasi regula in SQL, in
Python (`utils/persoane.py`) si in VB (`AvcPersons.CnpOf`).

### Server (`PYTHON/`)

- Nou: `utils/persoane.py` (`cnp_of`, `ensure` cu `ON DUPLICATE KEY` ca doi utilizatori sa primeasca acelasi rand, `link_partner`).
- `utils/partner_accounts.py`: titularul unui cont poate fi si persoana (`Owner.id_om`); citirea conturilor unui partener ia si conturile
  persoanei lui (`AccountBook`, `accounts_of_partner`, `default_account_sql`); `merge_into_person` langa `merge_into_supplier` (acelasi cod).
- `routes/forexe/parteneri_edit.py`: la salvarea unui partener fara furnizor, un cod fiscal care e CNP valid il leaga de persoana (scrie
  numele si adresa salvate in `Persoane`), iar conturile randului trec la persoana. Raspunsul JSON nu se schimba.

### `AVC.Migrator`

- Nou: `Configurari/Parteneri/AvcPersons.vb`: aceleasi instructiuni ca partea de date a scriptului (`Link`), verificarea CNP, constatarile.
- `AvcParteneriStep`: dupa scrierea partenerilor si a conturilor, `AvcPersons.Link`; la verificare, cati parteneri noi primesc persoana si
  lista P9 (Atentie) a celor care par persoane fara CNP valid (`Tip` 3 sau cod de 13 cifre; si CNP valid fara denumire).
- `AvcPartnerEnsure` (partenerii creati pentru sabloane) si `AvcPartnerChanges` (partenerii adaugati la introducerea datelor): `Link` dupa
  scriere; `AvcPartnerEnsure` are si constatarile.
- `AvcPartnerAccounts`: «implicit» si conturile existente tin cont de `IdOm`. `AvcSupplierLink.StructureProblem`: lipsa structurii AV20-01
  opreste rularea (cu numele scriptului).

### Alte fisiere

- `CLAUDE.md`: sub tabelul `Tip` / `CodFiscal`, regula persoanelor (`IdOm`).
- `docs/PLANS/PLAN_AV_BURSE.md`: felia, §5.3, §9 pasul 1.

## Fisiere atinse

`sql/AV20_01_01_persoane.sql` (nou), `sql/AV20_01_02_verificari.sql` (nou), `PYTHON/utils/persoane.py` (nou), `PYTHON/utils/partner_accounts.py`,
`PYTHON/routes/forexe/parteneri_edit.py`, `src/AVC.Migrator/Configurari/Parteneri/AvcPersons.vb` (nou), `AvcParteneriStep.vb`, `AvcPartnerEnsure.vb`,
`AvcPartnerAccounts.vb`, `src/AVC.Migrator/Furnizori/AvcSupplierLink.vb`, `src/AVC.Migrator/IntroducereDate/AvcPartnerChanges.vb`, `CLAUDE.md`,
`docs/PLANS/PLAN_AV_BURSE.md`, statusul.

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 avertismente, 0 erori.
- Server: `py_compile` pe cele trei fisiere: fara erori. O singura verificare de mana a `cnp_of` pe trei valori (fara teste scrise sau rulate).
- Nimic rulat pe baza de date; scriptul nu a fost rulat; nevazut pe ecran.

## Ramas / de stiut

- **Ordinea: `AV20_01_01_persoane.sql` pe TOATE BAZELE inainte de publicarea serverului** (serverul citeste `IdOm`), dupa `AV19_05_05`.
  `AVC.Migrator` refuza o baza fara structura.
- Nicio schimbare vizibila: fereastra «Parteneri» arata aceleasi conturi (acum ale persoanei). Fara sub-felie de ajutor.
- Un partener al carui CNP se schimba in alt CNP trece la alta persoana; conturile raman la persoana veche. Un cod schimbat din CNP in altceva
  pierde `IdOm` si nu mai vede conturile persoanei. Neacoperit: nu s-a cerut.
- «Curatare parteneri» poate lasa in `Persoane` persoane fara niciun partener; nu le sterge nimic.
- Partenerii creati de alte rute ale serverului (VERCON, E-Factura) nu primesc `IdOm` la creare: sunt firme; o persoana ajunsa pe acolo se
  leaga la urmatoarea salvare din «Parteneri» sau la o noua rulare a scriptului.
- `DenumirePartener` ramane (P8); mutarea cititorilor pe `Persoane.Nume` este alt pas.
- Script rulat de Adelina pe toate bazele (02.12.2026), dupa ce serverul publicat a cerut `Parteneri.IdOm` pe `047_GR47` (ordinea fusese
  scrisa numai in acest worklog).
- Urmeaza (alta sub-felie AV20): tabelele `TZ_Burse*`, scoaterea unicitatii `UK_TZ_OPuri_Oper`, pasul de burse din `AVC.Migrator` (plan §9 pasul 1).
