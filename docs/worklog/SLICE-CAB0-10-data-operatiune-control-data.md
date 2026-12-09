# SLICE-CAB0-10 - «Data operatiunii initiale» is the custom date control

## What changed and why

Operator request (09.12.2026): in the correction note window (CabNoteForm) the date box must be the custom date
control, not a text box.

- `txtDataOper` is now `KBotDatePicker` (was `KBotTextField`, read-only, typed text parsed with `TryParseExact`).
- `AllowEmpty = True`: an operation with no date keeps an empty field, as before (`Date.MinValue` in the draft).
- Row load: `ClearValue()` or `Value = OriginalOperationDate`. Draft: `HasValue ? Value.Date : Date.MinValue`.
- The draft follows `ValueChanged` (new handler `DataOper_ValueChanged`); `txtDataOper` left the shared
  `TextChanged` handler.

## Files touched

- `src/KBot.App/KBotForm/Views/NoteCab/CabNoteForm.Designer.vb`
- `src/KBot.App/KBotForm/Views/NoteCab/CabNoteForm.vb`
- Help: `HelpContent/contabil/notecab.md` (0000-247)

## Test results

No tests (operator rule). `dotnet build src/KBot.App` (to a separate output folder, K-BOT was running and locking the
normal one): 0 errors, 0 warnings.

## Left unverified or deferred

Not run on screen: the picker inside the card layout (row height 58), the empty state, and that a corrected date
still reaches the saved note.
