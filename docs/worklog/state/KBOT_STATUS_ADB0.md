# K-BOT — STATUS, familia ADB0 (controlul Adobe)

Everything recorded about each slice. The index in `../KBOT_STATUS.md` says what each slice is.

---

## ADB0 — Controlul Adobe

Operator, 08.12.2026: lucrările la controlul Adobe au familie proprie, `ADBn-nn`.

| Slice | Name | Status | Worklog |
|------:|------|--------|---------|
| ADB0-01 | Adobe blocat de la «Salvare» până răspunde serverul (cel mult 30 s) | probat de operator 08.12.2026: NU s-a blocat | [ADB0-01](../SLICE-ADB0-01-adobe-blocat-la-salvare.md) |
| ADB0-02 | Banc de probă pe ordonanțare + motivul fiecărei deblocări | probat de operator 08.12.2026 (ActiveX): blocarea ține; după deblocare o altă salvare a schimbat fișierul | [ADB0-02](../SLICE-ADB0-02-banc-blocare-adobe.md) |
| ADB0-03 | Fără salvare automată după semnătură; bifa scoasă din Setări (ajutor 0000-224) | GATA pe cod (build 0/0), neprobat de operator | [ADB0-03](../SLICE-ADB0-03-fara-salvare-dupa-semnatura.md) |
| ADB0-04 | După «Salvare», Adobe rămâne blocat până se deschide alt document; fără limita de 30 s (ajutor 0000-225) | GATA pe cod (build 0/0), neprobat | [ADB0-04](../SLICE-ADB0-04-blocat-pana-la-alt-document.md) |
| ADB0-05 | Linia de jurnal explică blocarea; mesaj după semnare «redeschideți din arbore»; nota CAB se redeschide la clic (ajutor 0000-226) | GATA pe cod (build 0/0), neprobat | [ADB0-05](../SLICE-ADB0-05-mesaj-redeschidere-dupa-semnare.md) |
| ADB0-06 | Capcana ferestrelor Adobe doar pe lista de documente (DDF, ORD, nota CAB; `AdobeTrapDocuments`); restul PDF-urilor fără capcană (ajutor 0000-248) | GATA pe cod (build 0/0), neprobat | [ADB0-06](../SLICE-ADB0-06-capcana-doar-pe-lista-de-documente.md) |

Next free: ADB0-07

### Open threads — ADB0

- De probat în ambele moduri de afișare: clic și Ctrl+S ignorate; fereastra de PIN folosibilă (fereastra găzduită și Ctrl+S
  încă neprobate).
- ADB0-03, de probat: semnătura următoare pe documentul redeschis de pe server (DDF: ordonator după B; ORD: a doua semnătură).
