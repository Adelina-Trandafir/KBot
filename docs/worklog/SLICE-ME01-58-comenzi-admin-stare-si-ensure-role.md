# SLICE-ME01-58 — două comenzi de administrare care se opreau cu eroare

Cerut de operator (17.12.2026). Greșeli vechi, găsite în timpul SLICE-SQ01-09
([lista](../SLICE-SQ01-09-erori-gasite.md)). Ramura: `SLICE-SQ01-09-etichete`.

## Ce s-a schimbat și de ce

`PYTHON/routes/admin_cli/admin_cli.py`:

- **`status`** se oprea cu `invalid choice: 'ps'`. Modulul avea două funcții `_run`: cea care rulează o comandă de sistem
  și punctul de intrare al programului, definit mai jos, care o înlocuia. Prima se numește acum `_shell_output`.
- **`ensure-role`** se oprea cu `NameError`: `_role_id` nu era importat din `admin_rights.py`.

Catalogul SQL: numai pozițiile din acest fișier (linii, octeți, amprente); niciun SQL schimbat.

## Verificare (local, în WSL)

- `status` întoarce datele serverului (cod 0); `ensure-role --cod AD_EDIT_INCHISA` creează rolul (cod 0).
- Testele: aceleași rezultate ca înainte (720 trecute, 30 picate, 77 erori). Niciun test nu acoperă cele două comenzi.
- Catalogul se potrivește cu fișierele (0 nepotriviri).

## Rămas

- Nepublicat pe server, neînregistrat pentru publicare (așteaptă proba Adelinei). Se încarcă `admin_cli.py` și catalogul.
