# SLICE-AV22-01 — chei straine pe `EF_PrimiteOperatii`, legaturi doar cu operatia lor (03.12.2026)

Cerut de Adelina (03.12.2026), dupa intrebarea de ce `EF_PrimiteOperatii` nu are cheie straina pe `IdOperatie`, `IdClsf`, `IdUnitate`.
Regula generala (memorie): cheie straina pe orice coloana ID unde se poate, RESTRICT simplu (fara `ON DELETE` / `ON UPDATE`); un rand de legatura
fara tinta nu are rost.

## Ce s-a facut

- **Script nou** `sql/AV22_01_primite_operatii_fk.sql` (numai structura, pentru «Interogare pe SURSA» din KBotAdmin, apoi sincronizarea ei pe unitati):
  `IdOperatie` `NOT NULL` fara `DEFAULT 0`, trei chei (`FK_EF_PrimiteOperatii_Operatie` ▸ `TZ_Oper`, `_Clsf` ▸ `Clasificatii`, `_Unitate` ▸ `Unitati`),
  apoi `TZ_Oper__Clsf` si `Clasificatii__Unitati` refacute fara `CASCADE` (RESTRICT). `IdOperatieAccess` ramane. Verificarea orfanilor (numai citire) si
  stergerea optionala a copiilor vechi sunt in `sql/AV22_01a_verificare_primite_operatii.sql`, de rulat in clientul SQL al Adelinei pe baza unitatii
  (KBotAdmin nu arata randurile unei interogari).
- **`sql/AV22_01b_stergere_legaturi_fara_operatie.sql`** (cerut de Adelina, 03.12.2026, dupa ce a observat ca datele EFT_O fusesera migrate fara operatii): un singur
  `DELETE` pentru «Interogari unice» pe TOATE BAZELE. Prima versiune (cu `IdOperatieAccess IS NOT NULL`) a rulat pe toate cele 28 de baze si nu a sters
  nimic: pe baza verificata de Adelina toate cele 381 de randuri aveau `IdOperatieAccess` gol, `IdOperatie` nenul si nicio operatie in `TZ_Oper` (copii vechi,
  dinainte de 00EF-66, cu numarul Access in `IdOperatie`). Adelina a pus la indoiala si a doua varianta (orice rand fara `IdOper` potrivit): o copie veche al carei numar Access egaleaza
  intamplator un `IdOper` ar fi ramas, legata de alta operatie. Versiunea 3 (nerulata) tine o legatura doar dupa chei exacte: venita din Access = `IdOper` cu acelasi
  `IdOperatieAccess`; facuta in K-BOT = `IdOper` al unei operatii cu `UN` completat (`NoteC_scriere.py` il scrie, migratorul il lasa gol); orice altceva se sterge.
  Verificarea 1c din `AV22_01a` numara ce s-ar sterge in fiecare baza.
- **`EfImporter`** (`AVC.Migrator`): `IdOperatie` se scrie cu cheia reala din `TZ_Oper` (cautata dupa numarul Access + unitate, incarcata de
  `LoadOperationKeys`), nu cu 0. Inainte de copiere, la scriere, `CheckLinkOperations` da o constatare **BLOCANTA**, cu randul numit, pentru fiecare
  rand EFT_O al unei facturi pastrate care nu are numar de operatie, nu are unitate (nici din Sursa) sau a carui operatie nu e in `TZ_Oper`; cat
  timp ceva blocheaza, nu se scrie nimic. `PointLinksAtOperations` (UPDATE de dupa copiere) a disparut.
- **`AvcEftLinks.Check`** (verificarea din Access): o legatura spre o operatie care nu e in `Oper` nu mai e avertisment, ci refuz blocant (inlocuieste
  decizia din ME01-44); o legatura pe care importul o scrie fara unitate e refuzata si ea (fara dublura cu refuzul vechi).
- **`AvcOperatiiStep`**: ultima instructiune (`PointInvoiceLinks`) a fost scoasa; ordinea din catalog (Operatii inainte de E-Factura) o face inutila.
- **`PYTHON/routes/efactura/primite_access.py`** (`_operatii`): fara operatie gasita (numar, unitate, `TZ_`) mesajul e refuzat cu motivul (apare la `erori`),
  nu se mai scrie cu `IdOperatie = 0`. `avacont_wipe.py`: doar textul din docstring (golirea merge cu `FOREIGN_KEY_CHECKS=0`, neschimbata).
- **`sql/AVACONT/IntroducereDate/Operatii/AV02_01b_...sql`**: pasul 1b (care punea inapoi numerele Access) inlocuit cu 2a: legaturile venite din Access
  se sterg INAINTEA operatiilor (cheia straina nu mai lasa stergerea); E-Factura le scrie din nou.
- `src/AVC.Migrator/README.md`: paragraful despre legaturile facturilor pus la zi.

## Fisiere atinse

`sql/AV22_01_primite_operatii_fk.sql` (nou), `sql/AV22_01a_verificare_primite_operatii.sql` (nou), `sql/AV22_01b_stergere_legaturi_fara_operatie.sql` (nou), `sql/AVACONT/IntroducereDate/Operatii/AV02_01b_stergere_migrare_operatii_si_sabloane.sql`,
`src/AVC.Migrator/Core/EFactura/EfImporter.vb`, `src/AVC.Migrator/IntroducereDate/EFactura/AvcEftLinks.vb`,
`src/AVC.Migrator/IntroducereDate/Operatii/AvcOperatiiStep.vb`, `src/AVC.Migrator/README.md`,
`PYTHON/routes/efactura/primite_access.py`, `PYTHON/routes/admin_cli/avacont_wipe.py`.

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj` (Debug): 0 avertismente, 0 erori. `py_compile` pe cele doua fisiere Python: ok.
- Rulat de Adelina (03.12.2026): stergerea `AV22_01b` pe toate bazele, structura `AV22_01` pe SURSA si sincronizarea pe unitati. Pe o baza de unitate cu operatii,
  interogarea din `information_schema` arata cele 5 chei (`FK_EF_PrimiteOperatii_Operatie` / `_Clsf` / `_Unitate`, `TZ_Oper__Clsf`, `Clasificatii__Unitati`), toate
  `RESTRICT` / `RESTRICT`. Celelalte baze nu au fost verificate una cate una.
- Migratorul (executabilul din `_AvcMigrator`) nu a rulat inca cu codul nou: nerefacut, neprobat.

## Ramas / neverificat

- **Proba cerută de Adelina**: pe o baza care ARE operatii. Ordinea: verificarea din scriptul SQL (toate numerele 0; daca raman legaturi cu `IdOperatie = 0`,
  pasul 1b din script), apoi cheile, apoi pasul «E-Factura» din migrator. Un rand fara operatie trebuie sa apara BLOCANT, numit.
- Verificarea (fara scriere) a pasului E-Factura nu vede operatiile din `TZ_Oper` daca ele se scriu in aceeasi rulare: acolo refuzul vine din
  `AvcEftLinks.Check` (dupa operatiile din Access, doar unitatile bifate); rand al unei unitati nebifate e prins abia la scriere, de `CheckLinkOperations`.
- «Fara cheie straina peste tot unde se poate» (celelalte tabele cu coloane `Id*` fara FK) = alta felie, neinceputa; lista se face din `MariaDB_Schema/`.
- `MariaDB_Schema/` (dump) nu e reimprospatat: se reface de mana dupa rularea scriptului.
- Ajutorul K-BOT nu se schimba (instrument intern, nimic nou pentru operator in aplicatie).
