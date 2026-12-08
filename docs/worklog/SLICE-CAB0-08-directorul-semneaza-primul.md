# SLICE-CAB0-08 - the director signs the CAB note first

## What changed and why

Operator, 08.12.2026: the director is the FIRST signer of a CAB correction note, so they must see it before its document
exists.

- The director's list (server route of DIR1-05) holds every note with no S1 signature and not sent to FOREXE, with or
  without a PDF on the server.
- NoteCabView, for a director: an unsigned note's PDF is made on opening, without a button.
- A director's signature on a note is accepted only in the first field (S1). Before, only «Ordonator» was accepted, so a
  director could not sign a note at all.
- NoteCabView got `ArboreAscuns` / `ArataNota` for the list window.

## Files touched

KBot.App: KBotForm/Views/NoteCabView.vb, Director/DirectorMode.vb, Documents/Signing/PdfSigningSession.vb (refusal text).
PYTHON/routes/forexe/ddf_director.py. Help 0000-233 (director pages, contabil/notecab).

## Test results

Build 0 warnings, 0 errors. Nothing run, nothing signed.

## Left unverified or deferred

- That S1 is the box the director must use in the F1135 form is taken from «the director signs first».
- K-BOT does not stop an accountant from signing the first box before the director.
