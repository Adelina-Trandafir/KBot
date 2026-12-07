# SLICE-0034-03 - failed FOREXE login: buttons unlock; 2 minute waits (07.12.2026)

Operator: after «Conectare eșuată» the connect button stayed disabled until K-BOT was closed; raise the
connect waits to 2 minutes. Slice number chosen on her request.

## What changed and why

- Cause: the failed login left the hidden browser open, and `HasLiveSession` only looks at the browser.
- `ForexeController.ConnectAsync` (both overloads) now closes the session on a failed result
  (`CloseFailedSessionAsync`). The failed page can no longer be opened; log, console and history stay.
- `adlop - Conectare.wfl`: body, authentication link and CABWeb steps 120 s (authentication was already 120 s);
  new root attribute `startTimeout="120"` for the first page (`Workflow.StartTimeout`, parser, `Flow`).
- `Click` with `expectNewTab`: the new tab's load uses the step's timeout, never under 30 s (all workflows).
- The «Setări › FOREXE» multiplier also applies to these waits.
- KBot.Forexe FileVersion 1.0.29.0.

## Files touched

`ForexeController.vb`, `ForexeRunner.vb` (comment), `WorkflowModels.vb`, `WorkflowParser.vb`,
`WorkflowExecutor.Flow.vb`, `WorkflowExecutor.Actions.Click.vb`, `adlop - Conectare.wfl`,
`KBot.Forexe.vbproj`, `HelpContent/contabil/forexe/conectare.md` (0000-216).

## Test results

`dotnet build src\KBot.App` - 0 warnings, 0 errors. No tests run.

## Unverified

Not run against FOREXE; the failed-login flow not seen on screen.
