# SLICE-ME23-16 — KBOTADMIN: tabelul marcatorilor `{{...}}`, cu explicație și înlocuire

Cerut de operator (17.12.2026): un DGV cu toți parametrii `{{...}}`, ce înseamnă fiecare și cu ce se înlocuiește corect.

## Ce s-a schimbat și de ce

- `tools/SqlReplacements` (nou): calculează din codul Python ce pune programul în locul fiecărui marcator (și al câmpurilor
  `{nume}`), apoi verifică fiecare interogare completată cu `EXPLAIN` pe baza locală. Unde programul alege valoarea abia la
  rulare (baza, tabela, coloana, o condiție din bucăți) este dat un exemplu scris după codul de acolo (`examples.py`).
  Rulează numai în Linux-ul local; cursorul primit de codul aplicației acceptă doar citiri.
- Rezultatul: `KBotAdmin/Json/sql_inlocuiri.json` și lista completă [docs/SQL_INLOCUIRI.md](../SQL_INLOCUIRI.md).
- Fereastra «SQL de probă»: deasupra tabelul (Parametru, Se înlocuiește cu — listă cu scriere liberă, Ce este), dedesubt
  SQL-ul completat, care se reface la fiecare schimbare. Înlocuiește legenda din SQ01-09.
- Regulă nouă în `docs/rules/SQL_APLICATII_CATALOG.md`: după schimbarea catalogului se regenerează fișierul.

## Cifre (17.12.2026)

608 interogări cu marcatori: 553 completate trec verificarea, 5 nu (tabela `EF_TOKEN` lipsește pe copia locală; o bucată de
subinterogare; o instrucțiune cu `%s` pentru numele bazei; un fragment `WITH`), 50 nu se pot verifica (`CREATE`, `DROP`,
`GRANT` etc.). 948 de marcatori: 733 calculați din cod, 215 cu exemplu, 0 fără valoare.

**«Trece verificarea» înseamnă că MariaDB acceptă interogarea completată, nu că valoarea este singura posibilă.** La marcatorii
cu mai multe valori lista le arată pe toate cele găsite.

## Probă

Copia locală: interogări cu 1, 4 și 7 marcatori; cea din `forexe/tree.py` a rulat (34 de rânduri).
