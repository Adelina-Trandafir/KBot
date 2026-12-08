# SLICE-ADB0-03 - fara salvare automata dupa semnatura

## Ce s-a schimbat si de ce

Operator, 08.12.2026: cu bifa pornita, mesajul «salvat pe server» intarzie mult. In `adobe_preview.log` din aceeasi zi:
K-BOT cerea Ctrl+S dupa semnatura si astepta 8 s o schimbare a fisierului (DDF 42 A si B, ORD 52 la 11:57: fisierul nu
s-a schimbat); cu bifa oprita (ORD 53) incarcarea pleaca in 0,3 s.

- `ReaderHostPreview`: sesiunea de semnare nu mai primeste cererea de salvare (`SaveAfterSignatureOn = False`),
  pentru ambele moduri de afisare. Codul Ctrl+S ramane; `True` il readuce.
- `SetariAplicatieView`: bifa «ActiveX - salvare automata dupa semnatura» scoasa; `AppSettings` nu mai are
  `AcroPdfSaveAfterSignature` (o valoare ramasa in fisierul de setari e ignorata).
- Bancuri: bifa din bancul ActiveX porneste debifata; in bancul Sectiunea B prima optiune spune ca e oprita.

## Fisiere

`ReaderHostPreview.vb`, `PdfSigningSession.vb` (doar comentariu), `SetariAplicatieView.vb` + `.Designer.vb`,
`AppSettings.vb`, `ActiveXPdfHarnessForm.Designer.vb`, `DdfSectiuneaBHarnessForm.Designer.vb`, `AdobeReaderHost.md`,
`HelpContent/avansat/documente.md`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`, cu proiectele de care depinde): 0 erori, 0 avertismente.

## Neverificat sau amanat

- Salvarea a fost adaugata in 0078-05 (29.09.2026, fereastra gazduita) pentru ca scripturile de dupa semnatura ale
  formularului deblocau semnatarul urmator. De probat fara ea: DDF ordonator dupa B, ORD a doua semnatura, pe
  documentul redeschis de pe server.
- In logul din 08.12.2026, 10:54 (ORD 52), Ctrl+S a schimbat totusi fisierul; ce anume a schimbat nu s-a verificat.
