# `Parteneri` — what `Tip` and `CodFiscal` mean

Moved out of `CLAUDE.md`. Operator, 19.11.2026. The two columns are read together:

| `Tip` | `CodFiscal` | The partner is |
|---|---|---|
| 1 | a CUI | a supplier, a firm (found in ANAF) |
| 1 | a CNP | a natural person (beneficiary of Salarii, Transport...) |
| 2 | IGNORED | an internal partner (burse, funds, ...): not a firm and not a person |
| 3 | a CNP | a scholarship beneficiary, the account holder (Access «OP-uri / Burse»), not a supplier (operator, 01.12.2026) |

**Natural persons (SLICE-AV20-01, operator 02.12.2026):** a partner of ANY `Tip` whose `CodFiscal` is a valid CNP points at its person,
`Parteneri.IdOm` -> `Persoane` (in each unit database; `IdOm` = key, CNP unique). `IdOm` says the partner is a person, `Tip` says what
kind of partner the code is; `Persoane` holds no type. The doubles from Access (one CNP on several codes) point at the same `IdOm`, and
the person's accounts are `Parteneri_Conturi.IdOm`. Read a person by `IdOm`, not by the shape of `CodFiscal`. Plan `PLAN_AV_BURSE.md` §5.3.

The internal partners carry in the CodFiscal cell the code of the UNIT (the database in use), not one of their own, so **a CodFiscal equal to the unit's code
links nothing** — never match, group or de-duplicate partners on it. Old rows may still be of another `Tip` with that code; they are to be set to Tip 2, and until
then the equality with the unit's code is what recognises them (unit code: `AVACONT_COMUN.Unitati_Date.CodFiscal`, else `Unitati.CF`). Built into KBotAdmin
«Facturi si plati pe CodFiscal» (SLICE-ME06-01).
