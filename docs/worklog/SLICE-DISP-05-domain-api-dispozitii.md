# SLICE-DISP-05 - KBot.Domain and KBot.Api: the budget credit orders

14.12.2026. Plan: `docs/PLANS/PLAN_AV_DISPOZITII_BUGETARE.md` (sections 6 and 10, step 4).

## What changed and why

- Models of the orders, their context and the unlinked statement lines.
- `IDispozitiiApi`, implemented by `ApiClient`: context, list, one order, save, delete, the statement lines (read / link what fits), link, unlink.
  Kept out of `IApiClient`, as the other accounting interfaces (the window takes it with `TryCast`).
- `ImportExtraseRezultat.LiniiDbNoi`: the new «DB» lines of a statement import (server DISP-04), for step 6.
- FileVersion: `KBot.Domain` 1.2.28.0, `KBot.Api` 1.0.40.0.

## Files touched

- `src/KBot.Domain/Avacont/IntroducereDate/DispozitiiBugetare/DispozitiiInfo.vb` (new)
- `src/KBot.Domain/ImportExtraseRezultat.vb`, `src/KBot.Domain/KBot.Domain.vbproj`
- `src/KBot.Api/Avacont/IntroducereDate/DispozitiiBugetare/IDispozitiiApi.vb`, `ApiClient.Dispozitii.vb` (new)
- `src/KBot.Api/ApiClient.vb`, `src/KBot.Api/UpsertAngajamenteRequest.vb`, `src/KBot.Api/KBot.Api.vbproj`

## Test results

`dotnet build src\KBot.Api\KBot.Api.vbproj`: 0 warnings, 0 errors. No test, no run.

## Left unverified or deferred

- The wire names were matched by reading the server code; no call was made.
- No screen uses it yet (steps 5 and 6), so no help change.
