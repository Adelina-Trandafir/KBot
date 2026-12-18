# SLICE-ME23-21 - Arborele SQL: o iconita pe fiecare rand

18.12.2026. Cerere: randurile care sunt si grupuri (au alte randuri sub ele) nu aratau lacatul; fiecare rand sa aiba iconita lui.

- `sql_group.png`: randurile care sunt DOAR grup: aplicatiile, grupurile de nume, fisierele fara SQL propriu (cele care nu sunt bold), functiile, apelurile fara SQL propriu.
- `sql_editable.png`: interogarea al carei SQL se poate edita, si fisierul cu SQL propriu (bold) care are cel putin o interogare editabila; si daca au alte randuri sub ele.
- `sql_locked.png`: interogarea blocata (ME23-18) si fisierul cu SQL propriu ale carui interogari sunt toate blocate; si daca au alte randuri sub ele.
- Picturile vin din `Surse/ICONS` si sunt copiate in `src/KBot.App/Resources` (legate in `KBotAdmin.vbproj` ca `icon.sql_*`). Pictura veche
  (lacatul de la `icon.login`) nu se mai foloseste aici. Randurile de 22 px si iconitele de 16 px, ca in celelalte arbori din KBOTADMIN (la 18 px se atingeau). FileVersion KBotAdmin 1.2.0.41. Build 0 erori; nevazut pe ecran.
