# SLICE-ME23-15 — KBOTADMIN: fereastra de parametri ca grilă, cu tipul din MariaDB

Cerut de operator (17.12.2026): explicațiile de lângă parametri nu aveau logică și erau scrise mărunt. A cerut o grilă cu
Nume, Tip, Valoare (listă cu tastare, casetă sau calendar) și Explicație; numele și valoarea câte 20%, explicația restul.

## Ce s-a schimbat și de ce

- `Dialogs/QueryParamsForm`: cele șase rânduri fixe au fost înlocuite cu o `KBotDataView` (Nume 20%, Tip 12%, Valoare 20%,
  Explicație restul; font 11; fereastra se poate mări). Folosește [DGV0-20](SLICE-DGV0-20-tip-pe-celula-si-text-pe-mai-multe-randuri.md).
- `Server/ApplicationSqlColumnTypes.vb` (nou): din textul interogării află cu ce coloană se compară (sau în care se scrie)
  fiecare parametru și îi citește tipul și comentariul din `information_schema` (o singură citire). Ce nu poate așeza rămâne
  cu tipul declarat.
- Numele devine numele coloanei; la două valori pe aceeași coloană apar «(de la)» și «(până la)». Coloanele de dată au
  calendar, `enum` are listă. Cu tipul cunoscut nu mai e nevoie de prefixele `int:` / `num:`.
- Explicația spune în română ce face valoarea. Textul vechi (bucăți din catalog și instrucțiuni tehnice) a dispărut.
- Aceeași fereastră servește și grupul «_Interogari» din pagina «Tabele»; acolo explicațiile din fișiere rămân.

## Verificare

Probat de operator pe copia locală (`tools/KBotAdminLocal`, `000_DEMO`): listă + an, `FOR UPDATE` cu doi parametri, două date, text scris în listă.
Pagina «Tabele» → «_Interogari» **nu a fost probată**. **ÎNCHIS 18.12.2026** (KBOTADMIN nu se publică).

## Ajutor

KBOTADMIN nu are ajutor pentru clienți.
