# SLICE-AV20-05 — pasul de burse din `AVC.Migrator` (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §5.1, §5.4, §6, §9 pasul 1. Dupa [AV20-03](SLICE-AV20-03-burse-tabele.md) (tabelele) si
[AV20-04](SLICE-AV20-04-cititori-ordin-pe-operatie.md). Sub-felie data de Adelina (02.12.2026).

## Ce s-a facut

Un pas nou, `BurseDate` (`Etapa 4 - Burse`, dupa «Operatii» si «Plati»): `BURSE_LUNI`, `BURSE_BANCI`, `BURSE_COPII`, `BURSE_Oper` si `BURSE_Opuri` devin
`TZ_BurseLuni`, `TZ_BurseBanci`, `TZ_BurseCopii`, `TZ_BurseOper` si `TZ_BurseOpuri` ale subunitatii unitatii. Nu are legatura cu pasul vechi «Burse» (`AvcBurseStep`,
`Tip` 3 al partenerilor), care ramane.

- **Datele ca in Access** (regulile «migrare: datele asa cum sunt» si «primeste orice rand»): toate randurile, dublurile incluse; cheile Access in coloanele `*Access`;
  fara verificare de IBAN / CNP (doar raportate); nu se creeaza parteneri; nu se adauga chei. Anul din doua cifre (`26`) devine 2026.
- **`AmprentaRand`**: singura valoare calculata, SHA-256 din `CNP|COPIL|IBAN|SUMA|EXPLICATIE` (textul exact e in plan §5.1; `AvcBurseFingerprint`).
- **Partenere**: `IdPartener` al bancilor si al burselor se cauta dupa cod; cod gol, `XXX` sau negasit = fara partener (negasit apare ca Atentie).
- **Legaturi**: `BURSE_Oper.IdOperatie` ▸ `TZ_Oper.IdOper` (dupa `IdOperatieAccess`), `BURSE_Opuri.IDOP` ▸ `TZ_OPuri.IdOP` (dupa `IdOPAccess`).
- **Opreste migrarea si se numeste** (ca la «Plati»): luna care nu e luna sau suma goala / cu a treia zecimala, valoare mai lunga decat coloana, bursa fara luna sau banca,
  legatura fara bursa, tip de legatura altul decat E / P, operatia sau ordinul legaturii lipsa din tinta, tabele lipsa, unitate fara subunitate.
- **Raportate ca Atentie, nu opresc**: IBAN cu alta lungime decat 24, CNP care nu trece validarea (`AvcPersons.CnpOf`), coduri de partener negasite.
- **Repetare**: adauga doar ce lipseste (dupa cheile Access).
- Verificarea vede si ordinele pe care pasul «Plati» le scrie in aceeasi trecere: `AvcContext.PlannedOrders`, umplut de `AvcPlatiStep.Verify`, golit de `AvcRunner.Verify`.

## Fisiere atinse

`src/AVC.Migrator/IntroducereDate/Burse/AvcBurseSet.vb` (nou), `AvcBurseDateStep.vb` (nou), `AvcCatalog.vb`, `AvcContext.vb`, `AvcRunner.vb`,
`IntroducereDate/Plati/AvcPlatiStep.vb`, `src/AVC.Migrator/README.md`, `docs/PLANS/PLAN_AV_BURSE.md` (§5.1: textul exact al amprentei), acest worklog, statusul.

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 avertismente, 0 erori.
- Nerulat pe niciun fisier Access si pe nicio baza; nevazut pe ecran; fara teste scrise sau rulate. Citirea Access a fost scrisa dupa structura reala din
  `baza2026_BURSE.accdb` (coloane si tipuri citite cu ACE), dar codul in sine nu a rulat.

## Ramas / de stiut

- **Amprenta**: serverul (importul din Excel) trebuie sa calculeze EXACT acelasi text; pana atunci nimic nu o citeste. Verificat doar pe hartie: descompunerea Unicode scoate `ș ț ă â î` si `ş ţ` (cu sedila).
- Nu se aduc `BURSE_COPII.IDBU` (completat in toate randurile din proba) si `BURSE_COPII.IDOP` / `IdOper` (legaturile vin din `BURSE_Opuri` / `BURSE_Oper`). De lamurit ce inseamna `IDBU`.
- Anul curent: planul spune «anul curent»; pasul aduce toate lunile din fisier (in proba sunt toate din 2026).
- `Total` din luni si din banci e gol in proba; se aduce daca exista.
- Nu s-a facut nimic pentru bazele cu jurnal: tabelele noi cer «Triggere» in KBotAdmin (la Adelina).
