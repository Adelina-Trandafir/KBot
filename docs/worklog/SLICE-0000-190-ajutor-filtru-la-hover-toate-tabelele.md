# SLICE-0000-190 - help: the filter funnel on hover in every table, and its signs

**CLOSED 28.11.2026.** Feature slice DGV0-03.

## Final state
- `HelpContent/contabil/liste.md`, section on the column funnel: it appears under the mouse and stays on filtered columns, in all tables; a table of the four signs (plain, green plus, pencil, A and Z). Tags `DGV0-03, 0000-190`.
- Tours `tur-plati`, `tur-receptii`, `tur-rezervari`, `tur-sumar`, `tur-istoric`: the funnel step says the same.
- `contabil/nomenclatoare/modificare-operatii.md`: one word («pâlnia filtrului»).
- `help-version.txt` 2026-11-28; watermark in `KBOT_STATUS_0000-0009.md`.

## Files touched
The help files above and `docs/worklog/state/KBOT_STATUS_0000-0009.md`.

## Test results
`Check-Help.ps1 -Coverage -Map`: still fails on older messages (unknown old 0000-nn tags, the `parteneri` tutorial controls); none names `DGV0-03` or `0000-190`. `KBot.App` build 0/0.

## Unverified / deferred
- Captures that show tables with funnels were not marked for re-shoot.
