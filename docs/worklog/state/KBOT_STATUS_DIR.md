# K-BOT — STATUS, slice family DIR (the director)

Family DIR1 = everything about the director's K-BOT (operator, 30.10.2026): numbering `DIR1-01`, `DIR1-02`, ... Worklogs `SLICE-DIR1-nn-*.md`. The older slice 0081-06 («K-BOT-ul directorului», the list window) is the starting point; `DirectorForm` is still its window.

## Current focus
- **DIR1-01..03 CLOSED on 30.10.2026**, tested by the operator (logs read: refusal, automatic restore, signature in «Ordonator» uploaded). Open only: the restriction is client-side (the server accepts a director token on write routes), ORD / notes signing by a director not tried.

## Registry

| Slice | Name | Status | Worklog | Notes |
|------:|------|--------|---------|-------|
| DIR1-01 | The director's module: main window narrowed to DDF / ORD / CAB notes, no FOREXE, no writes | INCHISA, testata de operator | `SLICE-DIR1-01-modul-director.md` | Client-side only; help 0000-141. |
| DIR1-02 | «Documente de semnat»: ribbon button, current unit only, KBotDataView, document straight on its PDF page | INCHISA, testata de operator | `SLICE-DIR1-02-documente-de-semnat.md` | The tray (TRAY-01) opens documents in the same window. |
| DIR1-03 | The director signs only in «Ordonator» (other field: nothing uploaded, error shown, then the original is restored) | INCHISA, testata de operator (jurnale citite) | `SLICE-DIR1-03-semnare-doar-ordonator.md` | Doar DDF incercat; ORD / note pe acelasi cod. |
| DIR1-04 | The director's settings window: no «FOREXE» / «Extrase», no tabs «AVACONT» / «Finantare.Org», no groups «FOREXE» / «Avansat», advanced pages always hidden | Compiled (0 errors); not seen on screen | `SLICE-DIR1-04-setari-la-director.md` | Help 0000-230. «Descarcari multiple» still shows if the server allows it. |
| DIR1-05 | The director sees a DDF / ORD only once it waits for their signature (or is signed by them), never generates one; ORD and CAB notes in «Documente de semnat» and in the tray | Compiled (0/0); nothing run, **server NOT published** | `SLICE-DIR1-05-doar-ce-a-ajuns-la-director.md` | Help 0000-233. Director fixed on «Toate» (no selector); the list spans every director unit; kept signed copies carry their unit. |

**Next free number: DIR1-06.**
