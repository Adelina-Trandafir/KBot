# PLAN 0131 - the type of an angajament

Operator, 07.12.2026. New functionality (nothing in Access).

## Decisions

- An angajament has ONE type or none. One type has many angajamente, so it is a column: `FX_Angajamente.IdTip`, FK to
  `AVACONT_COMUN.FX_TipAngajament`. No link table.
- `IdTip` DEFAULT NULL. NULL = an ordinary angajament, per supplier.
- Types: 1 Salarii, 2 Burse, 3 Alocatii CES, 4 Transport elevi, 5 Transport cadre.
- Salaries move to `IdTip`. The old columns `FX_Angajamente.Salarii` and `FX_DDF.Salarii` stay in the tables, unused.
- The «Salarii» flag leaves the program; the type of the angajament takes its place.

## Sub-slices

| Sub-slice | Content |
|-----------|---------|
| 0131-01 | SQL: the list of types (AVACONT_COMUN), the column + FK (SURSA), the move of the salaries (one-time query) |
| 0131-02 | Server: DDF editor, DDF read, tree; route of the list of types |
| 0131-03 | Client: the type in the DDF editor header and in the internal information window |
| 0131-04 | Right click on an angajament of the main tree: the list of types, saved at once |

## Later (not in these sub-slices)

What each type changes: salaries (receptions, ordinances), scholarships (receptions, payment orders), CES allowances,
pupils' transport, staff transport.

## Order of installation

1. `sql/0131_01_comun_tip_angajament.sql` on AVACONT_COMUN.
2. `sql/0131_01_sursa_idtip.sql` on SURSA, then synchronise the units.
3. `sql/0131_01_interogare_unica.sql` on every unit.
4. Publish the server files, then the client.
