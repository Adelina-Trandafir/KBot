# PDFV-01 — PDFV2: vizualizator PDF cu capcana pe evenimente

Singurul loc unde e scris acest slice (nu e în worklog, KBOT_STATUS, Ajutor sau NOUTATI; decizia Adelinei, 09.12.2026).
Stare (10.12.2026): **funcționează în banc și e controlul PDF al aplicației** (feliile PDF01-01 / PDF01-02: `ReaderHostPreview` — DDF, ORD, nota CAB, factura —
și `DdfFisierPreview`). `AcroPdfViewer` și `AdobeReaderHost` sunt deprecated; fereastra găzduită nu se mai oferă în Setări. Neprobat încă în aplicație.

## Ce este

O copie a controlului ActiveX `AcroPdfViewer`, cu capcana de dialoguri Adobe condusă de **evenimente** (cârlige WinEvent), nu de
un sweep la 200 ms. Folosește părțile fără stare din `Adobe\` (`AdobeNativeMethods`, `AdobeSaveDialogFilter`,
`AdobeScriptAlertFilter`, `AcroPdfHost`, `AdobeSaveLock`, `AdobeProcessRegistry`, `AdobeWindowTeardown`, `AdobePrintWatcher`).

## Fișiere (`src\KBot.Controls\PdfV2\`)

| Fișier | Rol |
|---|---|
| `PdfV2Events.vb`, `PdfV2WinEvent.vb` | hubul unic de evenimente (cârlige desktop-wide, filtru ieftin, abonați) |
| `PdfV2Deadlines.vb` | singurul timer: termene cu nume, de o tragere, armat doar cât așteaptă ceva |
| `PdfV2SaveTrap*.vb` | capcana: `.vb` ciclul de viață, `.Events`, `.SaveAs` (Salvare ca / confirmare / întrebarea de închidere), `.Script` (alertele de script), `.Waits` |
| `PdfV2Viewer*.vb` | vizualizatorul: `.vb` (încărcare / închidere), `.SaveTrap`, `.Events` (abonarea la hub), `.Keys` (size nudge, Ctrl+H, Ctrl+2 = `FitWidthAfterReadMode`, setarea «lățimea paginii») |
| `PdfV2SaveLock.vb` | blocarea intrării după salvare (copia lui `AdobeSaveLock`), fără timer |
| `PdfV2Tests.vb` | TOT ce e doar pentru banc / diagnostic: `PdfV2Log` (jurnalul `Logs\pdfv2.log`, contoare, scorecard), `LoadThroughSrc`, `MarkOperatorSeen`, `SnapshotAdobeWindows` |

Banca (doar Debug): `src\KBot.App\HarnessTests\PdfV2HarnessForm*.vb` + `PdfV2HarnessTest.vb` (categoria «Adobe/PDF»).

**Fișiere existente modificate:** `KBot.Common\AppSettings.vb` (lista alertelor închise automat, versiunea 3), `KBot.Controls\Adobe\AdobeNativeMethods.vb`
(`GetDefaultDialogId`, `DM_GETDEFID`, `DC_HASDEFID`, `VK_RETURN`; membri noi), `AcroPdfViewer.vb` / `AdobeReaderHost.vb` (doar marcajul DEPRECATED) și, în aplicație,
`ReaderHostPreview.vb`, `DdfFisierPreview.vb`, `SetariAplicatieView.vb` (motorul PDF și opțiunile ferestrei găzduite ascunse). Slice-urile: `docs\worklog\SLICE-PDF01-*.md`.

## Cum funcționează

**Fără timer de sondare.** Un hub unic de evenimente; capcana și vizualizatorul se abonează cât lucrează. Termenele rămase
(`PdfV2Deadlines`):

| Termen | Durată | De ce nu are eveniment |
|---|---|---|
| `close-quiet` | 300 / 600 ms | «nu mai vine nicio întrebare de închidere» nu poate fi anunțat |
| `close-max` | 15 s | plasa pentru `close-quiet` |
| `first-init-fallback` | 5 s (pauză cât e meniu / dialog deschis) | `AVWebViewWindow` care nu mai vine |

Rescanarea (un `EnumWindows`) rulează doar la pornire / reluare și la așteptările de închidere. Deciziile citesc starea REALĂ
(`IsWindow`, `IsWindowVisible`, layout), nu colecția construită din evenimente (ele pot întârzia sau lipsi).

**Mod citire (Ctrl+H)** — o singură tastă pe ciclu (Ctrl+H e comutator), trimisă când pagina e vizibilă și nimic nu o înghite:
- primul document al unui proces Adobe nou așteaptă ultimul eveniment al inițializării (`AVWebViewWindow`), plasă de 5 s;
- un meniu (`#32768`) sau dialog (`#32770`) al procesului încărcării, afișat după tastă, o înghite: se retrimite când nu mai
  e niciunul și modul citire e tot oprit (max. 3 retrimiteri);
- `READ MODE LOST` (documentele semnate readuc panourile) → o retrimitere;
- size nudge când fereastra Adobe din control vine goală (0×0).

**Capcana de dialoguri**
- *Save As*: se acționează la `SHOW`, dialogul e mutat în afara ecranului, numele e scris și citit înapoi, se apasă Salvare;
  gata la `DESTROY`. Un Save As apăsat care nu se mai închide se anulează (IDCANCEL) când operatorul cere altceva
  (`CancelPendingSave`) sau când capcana se oprește. Confirmarea de suprascriere: «Yes». Întrebarea «save changes?» la
  închiderea / înlocuirea documentului: «No».
- *Alerte de script*: se închid DOAR cele din lista din Setări (`AppSettings.AdobeTrappedAlerts`; din 10.12 conține și cele
  două texte ale notei CAB F1135: «nu trebuie sa fie deschise mai multe pdf-uri» și «Not supported in this Acrobat
  configuration»). Celelalte rămân pe ecran. Consola de script se ascunde doar dacă s-a deschis singură.
- *Cum se apasă OK*: `WM_COMMAND` cu id-ul implicit al dialogului (`DM_GETDEFID`), apoi activare + `BM_CLICK`, apoi tasta
  Enter. Măsurat: butonul OK al alertei are id de control 0, deci doar Enter o închide. Niciodată `WM_CLOSE` (ascunde fereastra,
  bucla ei modală rămâne vie și PDF-ul stă blocat).
- *Jurnal*: fiecare mesaj apăsat de capcană scrie o linie `PRESSED kind=… button=… file=… window=… text=… how=…` în `pdfv2.log`
  și «PDFV2 trap pressed: …» în `adobe_preview.log`; fără mesaj pe ecran.

**Închidere / înlocuire fără blocaj.** `ShowDocumentAsync` și `ClearAsync` (una odată, `SemaphoreSlim`) AȘTEAPTĂ un task, interfața
rămâne liberă: o salvare în curs (`WaitIdleAsync`, fără termen) și întrebarea de închidere (`WaitClosedAsync`). `Clear()` sincron
rămâne doar pentru `Dispose`.

**Blocarea intrării după salvare** (`PdfV2SaveLock`, `LockAfterSave`, implicit fals în PDFV2; valoarea se hotărăște la
înlocuire): se blochează la «Save As preluat / salvat», se deblochează la închiderea documentului sau salvarea anulată.

## Încercat și NU merge (nu se mai încearcă)

- **Ctrl+S / Ctrl+Shift+S trimise de K-BOT în ActiveX**: scoase complet (utilizatorii salvează ei).
- **Mutarea Save As în afara ecranului la `CREATE`**: Adobe îl repoziționează singur între CREATE și SHOW și parcarea îi
  dereglează poziția. Capcana acționează la SHOW (clipitul rămâne ~0,1 s).
- **Alerta F1135 «nu trebuie sa fie deschise mai multe pdf-uri»** (apare la documentele CAB care nu sunt primele din procesul
  Adobe): nu dispare prin înlocuire pe loc, control nou, pauză de 6 s între controale sau `WM_CLOSE` pe markerul documentelor
  vechi (apare chiar și cu 0 documente vechi deschise). Se închide automat prin lista din Setări.
- **Apăsarea alertei prin `WM_COMMAND` cu id-ul butonului, `BM_CLICK` sau `WM_CLOSE`**: nu închid / ascund fără a debloca.

## Neverificat

- Un Save As blocat de-adevăratelea (`CancelPendingSave`) și răspunsul sincron la întrebarea de închidere n-au fost provocate.
- Valorile 300 / 600 ms ale liniștii de închidere nu sunt măsurate; se reglează după jurnal (`trap.close-wait.*`).
- O fereastră blocată care nu mai emite evenimente nu e reapăsată.

## Cum se citește jurnalul

`pdfv2.log` (butonul «Deschide pdfv2.log» din banc; «Golește jurnalul» îl golește). Scorecard: `trap.unannounced` = dialoguri găsite
de rescanare fără eveniment (cursele au `trap.late-event-after-rescan`); `evt.recv.*` / `evt.skip.*` = ce primește hubul;
`deadline.armed/fired/cancelled.<nume>`; `trap.script.*`, `trap.saveas.*`, `trap.pressed.*`, `viewer.*`.
