# SLICE-ME01-48 - AVC.Migrator: «Verifica» vede sabloanele de operatii pe care le scrie acelasi pas

Data: 04.12.2026. Cerere: la «Verifica», 1282 de operatii apareau cu «sablonul operatiei nu este in baza cu numarul din Access:
operatia ramane fara sablon si fara rand», desi pasul «Sabloane operatii» era bifat in aceeasi rulare.

## Cauza

Verificarea ruleaza toti pasii bifati inainte sa se scrie ceva. «Operatii» cauta sablonul in `TZ_SablonOperatii` dupa
(unitate, IDA din Access), dar pasul de sabloane nu anunta ce va scrie (spre deosebire de salarii, `PlannedPayroll`). Pe o baza
fara sabloane (de exemplu dupa golire) fiecare operatie cu IDA primea mesajul. La scriere ordinea din `AvcCatalog` pune sabloanele
inaintea operatiilor, deci scrierea nu avea problema; mesajul era un alarm fals din verificare.

## Ce s-a facut

- `AvcContext.PlannedTemplates` (nou): (unitate, IDA) -> id-urile Access ale liniilor, pentru sabloanele fara probleme pe care
  le va scrie pasul de sabloane. Golit la inceputul fiecarei verificari (`AvcRunner.Verify`).
- `AvcSablonOperatiiStep.Verify` il completeaza cu sabloanele `k_clean` (cele fara probleme).
- `AvcSablonLinks.Load` primeste `k_planned` (optional); `Apply`: un sablon care nu e inca in tinta dar e planificat este legat
  (cu cheie-marcaj `PLANNED_ID = -1`, care exista doar in planul verificarii), iar randul sablonului e legat daca linia e in setul
  planificat. Sablon sau linie nici in tinta, nici planificate: acelasi mesaj ca inainte.
- `AvcOperatiiStep.Verify` pasa `k_context.PlannedTemplates`; `Write` NU il pasa: scrierea citeste doar tinta, deci marcajul
  nu ajunge niciodata in baza.

- Cerere ulterioara (acelasi slice): mesajul de dupa «Migreaza» (Migrare terminata + randuri + jurnale) nu mai apare intr-o
  fereastra; rezultatul se scrie in «Constatari» (`AvcMigratorForm.Run.vb`, `ShowRunResult`), in locul constatarilor
  verificarii, care dupa scriere nu mai sunt valabile. Mesajul «Migrare oprita; nu s-a scris nimic» ramane.

## Test

- `dotnet build` pentru `AVC.Migrator.vbproj`: 0 erori, 0 avertismente. Nimic rulat.

## Neverificat / amanat

- De probat: «Citeste», apoi «Verifica» cu «Sabloane operatii» si «Operatii» bifate pe o baza fara sabloane: mesajul de 1282 de
  operatii trebuie sa dispara, iar raportul «X operatii primesc sablonul, dintre ele Y si randul de sablon» sa urce.
- Un sablon planificat care nu se scrie la rulare (jurnal sau cont analitic care tot lipseste) face ca operatiile lui sa primeasca
  sablonul la verificare dar nu la scriere; pasul de sabloane il anunta deja separat («se cauta din nou la scriere»).
- Nu se modifica ajutorul K-BOT (migratorul nu e vazut de clienti).
