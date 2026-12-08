# SLICE-0131-05 -- tests no longer expect the «Salarii» flag

## What changed and why

Operator, 08.12.2026. Slice 0131 replaced the flag with the type of the angajament; the tests still asked for it, so
`KBot.Api.Tests` did not compile.

- `ApiClientTests`: the tree row carries `IdTip` and `TipAngajament`; the DDF header carries no «salarii».
- `test_forexe_tree.py`, `test_forexe_ddf.py`: the same two contracts on the server side.

## Files touched

`tests/KBot.Api.Tests/ApiClientTests.vb`, `PYTHON/tests/test_forexe_tree.py`, `PYTHON/tests/test_forexe_ddf.py`.

## Test results

`KBot.Api.Tests` builds with 0 warnings, 0 errors; the two Python files pass a syntax check. No test was run.

## Left unverified or deferred

The two Python tests need the host database.
