# SLICE-AV20-03 — tabelele burselor si scoaterea unicitatii `TZ_OPuri.IdOper` (02.12.2026)

Plan: [`docs/PLANS/PLAN_AV_BURSE.md`](../PLANS/PLAN_AV_BURSE.md), §4, §5.1, §5.4, §6 si §9 pasul 1. Numarul feliei: dat de Adelina (02.12.2026).

Ipoteza de lucru (spusa in chat): felia cuprinde scriptul de structura si scoaterea refuzului din migrator care apara de mai multe ordine pe o operatie.
Pasul de burse din `AVC.Migrator` (aducerea datelor `BURSE_*`) ramane pentru o felie urmatoare.

## Ce s-a facut

- `sql/AV20_03_01_burse.sql` (interogare unica KBotAdmin, TOATE BAZELE, **nerulata**, se poate rula din nou):
  - `TZ_OPuri`: indexul unic `UK_TZ_OPuri_Oper` devine index simplu `IX_TZ_OPuri_Oper`; cel simplu se face INTAI, ca cheia straina
    `TZ_OPuri__Oper` sa aiba pe ce sta;
  - cinci tabele, unul la unul cu cele din Access: `TZ_BurseLuni`, `TZ_BurseBanci`, `TZ_BurseCopii`, `TZ_BurseOper`, `TZ_BurseOpuri`.
    Fiecare are `Id…Access` (unic doar impreuna cu subunitatea / luna, ca la `TZ_OPuri`), `CreatedAt` / `UpdatedAt`, `utf8mb3_general_ci`,
    chei straine `RESTRICT`. `TZ_BurseCopii.AmprentaRand` are index simplu, NU unic (§5.1). IBAN-ul si CNP-ul nu au nicio verificare in baza (§5.4).
  - Fata de planul §6, bancile si lunile poarta `IdSubunitate` (in Access bancile erau comune; in K-BOT sablonul e pe subunitate).
- `AVC.Migrator` (`IntroducereDate/Plati/AvcPlatiStep.Plan.vb`): scoase cele doua refuzuri «Mai multe ordine pe aceeasi operatie de plata» si
  «Operatia de plata are deja alt ordin in TZ_OPuri», impreuna cu `OpPeOper` si `k_seenOper`, devenite nefolosite. Alocarile unei plati cu mai multe
  ordine ramasera deja numarate separat (`AlocariCuOpAmbiguu`): ordinul nu li se leaga, ca pana acum.

## Fisiere atinse

`sql/AV20_03_01_burse.sql` (nou), `src/AVC.Migrator/IntroducereDate/Plati/AvcPlatiStep.Plan.vb`, acest worklog, statusul.

## Verificare

- `dotnet build src/AVC.Migrator/AVC.Migrator.vbproj`: 0 avertismente, 0 erori.
- «Interogare pe SURSA» (02.12.2026): rulat pe `AVACONT_SURSA`, 82 de obiecte verificate, toate in regula; dump refacut. «Sincronizeaza unitatile»
  (`schema_sync`) **a esuat** pe prima instructiune (errno 1553 pe `000_DEMO.TZ_OPuri`): sincronizarea face toate `INDEX DROP` inaintea oricarui
  `INDEX CREATE`, iar cheia straina `TZ_OPuri__Oper` mai are nevoie de indexul unic. Nimic nu s-a schimbat pe unitati (0 reusite, 441 neatinse).
- Apoi Adelina a rulat scriptul prin «Interogari unice», TOATE BAZELE (02.12.2026): ordinea din script (indexul simplu, apoi scoaterea celui unic)
  merge acolo. Rezultatul rularii nu l-am vazut eu.
- Nevazut pe ecran; nicio schimbare vizibila pentru operator (fara ajutor).

## Ramas / de stiut

- **Locurile care citesc ordinul dupa operatie** (plan §4): editorul «Notă manuală» (`NoteC_editor.py`), stergerea plății (`NoteC_plati.py`),
  blocarea OP-ului, «Modificare operații» (`modificare_date/operatii/citire.py`), lista din «Facturi și plăți» (`facturi_plati.py`),
  `NoteC_contari_calcul.py`, `admin_cli/facturi_plati_cui.py`. **Nu sunt revazute**: pana la revizuire, pentru o operatie cu mai multe ordine
  ele pot arata doar unul. Rand de revizuit inainte ca bursele sa se salveze din K-BOT (pasul 3 din plan).
- Dupa script: KBotAdmin «Triggere» pe bazele cu jurnal (cinci tabele noi).
- Urmeaza: pasul de burse din `AVC.Migrator`; apoi serverul (import, luni, banci, beneficiari) si pagina.
- `IDBU` din `BURSE_COPII` (completat in toate cele 1646 de randuri) nu are loc in tabel; de lamurit ce inseamna inainte de migrare.
