# SLICE-AV03-02 - tabelele statului de salarii

Data: 25-26.11.2026. Doar scripturi de tabele: niciun cod. Scripturile le ruleaza operatorul.

## Ce s-a facut si de ce
Prima sub-felie de cod a etapei 3 (plan `docs/PLANS/PLAN_AV03_SALARII.md`, fisa
`docs/access-map/avacont/salarii-state-lunare.md`). Regula operatorului: nimic nu ajunge in baza fara validare prin
cheie (FK / PK); potrivirea la import poate fi dupa text sau valori, dar ce se salveaza sunt chei.

Structura si numele hotarate de operator (26.11.2026): antet, un tabel de randuri ANG si un tabel de linii VA / PC / PN.
Doar ANG are clasificatie; liniile o iau pe a randului ANG (verificat pe `baza2026.accdb`: cele 214 randuri PC si 24 PN
au clasificatia randului ANG, nicio linie VA / PC / PN fara rand ANG, un stat are pana la 8 clasificatii).

Script (unul singur, se ruleaza intreg): `sql/AVACONT/IntroducereDate/Salarii/AV03_02_salarii.sql`. Incepe prin a scoate
de pe `AVACONT_SURSA` ce a creat prima varianta (rulata numai acolo, operator 26.11.2026); cheile coloanelor noi din
`TZ_Oper` / `TZ_Documente` sunt ultimele (sectiunea 3). Apoi «Sincronizare schema».

Sectiunea 1 (pe `AVACONT_SURSA`, apoi «Sincronizare schema»):
- `TZ_Salarii` (cheie `IdSalariiH`) - antetul (Access `SalariiH`): subunitate (FK), forma = `ClsfF` (FK
  `AVACONT_COMUN.DefaClsfF`), an, luna (1..12), explicatie, `Zecimale` (0 sau 2, alese pe fiecare stat; Access `Zec2`); `IdUnitateAccess` + `IdSalariiAccess` pentru migrare.
- `TZ_Salarii_Stat` (cheie `IdSalarii`) - randurile ANG (Access `Salarii`): FK spre antet, articolul de sablon,
  clasificatie, conturile compuse (`TZ_PlanCont.IdCont`) si partenerii, suma. Un articol o singura data pe stat.
- `TZ_Salarii_Stat_Linii` (cheie `IdSalariiLinie`) - liniile VA / PC / PN: FK spre randul ANG, linia de sablon, felul
  (aceleasi valori ca `TZ_SablonSalariiLinie.Tip`), la PC linia VA platita (`IdSalariiLinieVA`), conturi, parteneri,
  CM, suma. Cheile verifica: linia are rand ANG; linia de sablon e a articolului acelui ANG si are acelasi fel; linia VA
  platita e sub acelasi ANG. Ca linia aratata e VA verifica serverul.
- `TZ_SablonSalariiLinie` primeste indexul unic (linie, articol, fel), cerut de cheia de mai sus.
- `TZ_SalariiEdusal` - liniile de plata din fisierul Edusal (Access `SalariiED`), fiecare cu FK spre linia PC pe care o
  plateste (statul se afla prin ea) si spre clasificatia gasita dupa IBAN.
  O plata are exact una din doua chei: linia PC, sau - doar la randurile vechi aduse din Access, care nu au linie -
  antetul (`IdSalariiH`). Randurile scrise de K-BOT cer linia (CHECK). Nu se creeaza linii ca sa iasa cheia.
- `TZ_SalariiEdusalLegatura` - legaturile tinute minte linie Edusal -> linie de sablon: textul si IBAN-ul beneficiarului
  pentru potrivirea la import; legatura salvata cu FK spre subunitate, clasificatie si linia de sablon.
- `TZ_Documente.IdSalariiH` (FK spre antet).
- `TZ_Oper.IdSalarii` (FK spre `TZ_Salarii_Stat`, doar la `Fel` ANG) si `TZ_Oper.IdSalariiLinie` (FK spre
  `TZ_Salarii_Stat_Linii`, doar la VA / PC / PN), cu CHECK pe fel. Suma deja inregistrata a unui rand = suma
  operatiilor cu acea cheie.

Sectiunea 2 (pe `AVACONT_COMUN`): `TZ_SalariiCuvinteCheie` - cuvintele care dau felul liniei Edusal (aceleasi
pentru toate unitatile), cu cele trei valori din Access («card pentru luna», «numerar pentru luna», «Plat» cu regula
«nu contine»).

Nimic inventat (operator, 26.11.2026): coloanele de date nu au valoare implicita (ramas implicit doar `CreatedAt` si
`Contine` al cuvintelor cheie); `TZ_Salarii_Stat.Suma` poate fi goala doar pe un rand migrat.

Toate cheile straine sunt RESTRICT. Fiecare tabel nou are `CreatedAt` / `UpdatedAt`. Lasate afara cu motiv (scris in
antetul scriptului): `CodAngajament` (angajamentele de salarii = `FX_Angajamente.Salarii`), `AA` (nefolosit in formularele si interogarile de salarii), `IDDF` / `IDREV` si
indicatorii FOREXE din Access (DDF / ORD vin in AV03-08 / AV03-09).

## Fisiere
- `sql/AVACONT/IntroducereDate/Salarii/AV03_02_salarii.sql`
- `docs/worklog/SLICE-AV03-02-tabele-salarii.md`, `docs/PLANS/PLAN_AV03_SALARII.md`,
  `docs/worklog/state/KBOT_STATUS_AV.md`, `docs/worklog/KBOT_STATUS.md`

## Verificari
- Tabelele si coloanele spre care arata cheile, citite in `MariaDB_Schema/AVACONT_SURSA.sql` (12.11.2026):
  `TZ_Subunitati`, `TZ_SablonSalarii`, `TZ_SablonSalariiLinie`, `TZ_PlanCont`, `Parteneri`, `Clasificatii`,
  `TZ_Documente`, `TZ_Oper` (fara coloane `IdSalarii*` / `IdStat` dinainte); `AVACONT_COMUN.DefaClsfF`.
- Salvarea sablonului (`PYTHON/routes/avacont/configurari/sablon_salarii/sablon_salarii.py`) actualizeaza liniile pe loc:
  cu cheia noua, schimbarea felului unei linii folosite de un stat e refuzata de baza; neschimbat, trece.

## Test
Fara build: nu s-a schimbat cod.
- Prima varianta, rulata de operator (25.11.2026): `[1901]` la coloana generata din vechiul `TZ_SalariiStatRand`;
  corectata atunci, rezultatul rularii a doua neraportat. Varianta de acum nu mai are coloane generate.
- Varianta de acum: NERULATA.

## Neverificat / amanat
- Scriptul scoate la inceput tot ce a creat o rulare anterioara pe `AVACONT_SURSA`; daca a ajuns deja prin
  «Sincronizare schema» in bazele unitatilor, acolo coloanele modificate trebuie verificate.
- **«Sincronizare schema» nu copiaza regulile CHECK** (`PYTHON/routes/schema_sync`: citeste coloane, indexuri si chei
  straine, nimic din `CHECK_CONSTRAINTS`). In bazele unitatilor cheile (inclusiv cele compuse) si indexurile unice
  ajung; CHECK-urile (luna, zecimale, linia VA doar la PC, `TZ_Oper` fel <-> cheie) exista doar pe `AVACONT_SURSA`.
  Pana la o corectura, serverul trebuie sa le verifice el.
- Nerulate pe MariaDB: cheile compuse (inclusiv cea spre acelasi tabel), cheia pe coloana `enum`, CHECK-urile pe
  `TZ_Oper`.
- La stergerea unui stat serverul sterge intai liniile PC, apoi liniile VA pe care le arata, apoi randurile ANG.
- Daca prima varianta a ajuns prin «Sincronizare schema» in bazele unitatilor, trebuie scoasa si de acolo inainte.
- **Migrare (AV03-10):** hotararile si propunerea sunt in plan, sectiunea «Migrarea». Hotarat 26.11.2026: la 10.03.06,
  date existente = migrarea se opreste; doar sablon = avertisment si se aduce numai partea normala (cod intr-o felie
  AVC.Migrator).
- AVC.Migrator de acum merge si cu tabelele noi: nu scrie coloanele noi (raman goale, CHECK-urile trec), iar
  «Golire date contabile» goleste toate tabelele `TZ_` cu verificarea cheilor oprita (`avacont_wipe.py`).
- Operatiile de salarii deja migrate din Access (`TZ_Oper.Fel` ANG / VA / PC / PN) raman fara cheie spre stat pana la
  AV03-10; de atunci serverul nu mai scrie o operatie de salarii fara cheie.
- Tabelele `TZ_SalariiEdusal`, `TZ_SalariiEdusalLegatura`, `TZ_SalariiCuvinteCheie` si-au pastrat numele; daca operatorul
  le vrea ca `TZ_Salarii_...`, se schimba inainte de rulare.
- Fara ajutor `0000-NN`: nimic vizibil operatorului.
- Nimic salvat in git (regula operatorului).
