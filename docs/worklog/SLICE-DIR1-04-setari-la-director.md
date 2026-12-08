# SLICE DIR1-04 - the settings window of a director (08.12.2026)

## What it does
With the role «Director», «Configurare K-BOT» shows only what the director needs:

- left navigation: no «FOREXE», no «Extrase»;
- «Aplicație»: no tabs «AVACONT» and «Finantare.Org»;
- «Aplicație» > «Generale»: no groups «FOREXE» and «Avansat»;
- the advanced pages («Documente», «Temă», «Căi fișiere») stay hidden even if the switch was saved as ticked on that PC (operator, 08.12.2026); the saved value is not changed.

Other roles are unchanged.

- `SetariForm`: `DirectorHiddenPageKeys`, `EsteDirector` (from `DirectorMode.IsActive`); a start page a director does not have falls back to «Informații».
- `SetariAplicatieView`: new optional constructor argument `k_director`; `AplicaModulDirector` hides the controls and the tabs.

## Not covered
- «Descărcări multiple» was not asked for: it still shows for a director if the server switches it on for the unit.
- The tray program is not part of the K-BOT package (TRAY-02); nothing changed there.

## Files touched
`src/KBot.App/Setari/SetariForm.vb`, `src/KBot.App/Setari/Views/SetariAplicatieView.vb`. Help: 0000-230 (`director`).

## Test results
`dotnet build src\KBot.App` (Debug): 0 errors, 0 warnings. Nothing run on screen.
