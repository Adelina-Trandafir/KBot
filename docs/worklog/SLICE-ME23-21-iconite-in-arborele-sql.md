# SLICE-ME23-21 - Arborele SQL: o iconita pe fiecare rand

18.12.2026. Cerere: randurile care sunt si grupuri (au alte randuri sub ele) nu aratau lacatul; fiecare rand sa aiba iconita lui.

- `sql_group.png`: aplicatiile, grupurile de nume, fisierele, functiile si apelurile fara SQL propriu (nu au ce edita).
- `sql_editable.png`: interogarea al carei SQL se poate edita (scriere inapoi in sursa posibila), si daca are alte randuri sub ea.
- `sql_locked.png`: interogarea blocata (ME23-18), si daca are alte randuri sub ea.
- Picturile vin din `Surse/ICONS` si sunt copiate in `src/KBot.App/Resources` (legate in `KBotAdmin.vbproj` ca `icon.sql_*`). Pictura veche
  (lacatul de la `icon.login`) nu se mai foloseste aici. Randurile de 22 px si iconitele de 16 px, ca in celelalte arbori din KBOTADMIN (la 18 px se atingeau). FileVersion KBotAdmin 1.2.0.40. Build 0 erori; nevazut pe ecran.
