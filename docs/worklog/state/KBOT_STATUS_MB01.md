# KBOT STATUS - MB01 (KBOT Mobil)

The web application for phones in `PYTHON/KbotMobil`. Plans:
[MB01-01](../../PLANS/SLICE-MB01-01-documente-de-semnat-mobil.md),
[MB01-10](../../PLANS/SLICE-MB01-10-lista-documentelor-semnabile.md).
This file starts with MB01-11; the earlier sub-slices are not recorded here.

| Slice | What | Status |
| --- | --- | --- |
| MB01-11 | Notification activation never leaves the page disabled: waiting text, time limits on the phone steps ([worklog](../SLICE-MB01-11-activare-notificari-fara-blocaj.md)) | Closed 08.12.2026 |
| MB01-12 | «Trimite datele telefonului», read in KBotAdmin; activation goes on when the permission request is silent ([worklog](../SLICE-MB01-12-raport-telefon-si-activare-fara-raspuns.md)) | Closed 08.12.2026 |
| MB01-13 | Samsung Internet shows only why Chrome is needed and the button to it ([worklog](../SLICE-MB01-13-samsung-internet-spre-chrome.md)) | Closed 08.12.2026 |
| MB01-14 | CAB correction notes in the list and notifications: Director until S1, Contabil from S1 to S2 ([worklog](../SLICE-MB01-14-note-cab-in-lista-si-notificari.md)) | Closed 08.12.2026 |
| MB01-15 | The card: type, unit only with several units, commitment name and code, document date, author role and e-mail ([worklog](../SLICE-MB01-15-cardul-documentului.md)) | Closed 08.12.2026 |
| MB01-16 | Ordonantari for the director, after signatures 1, 2 and 3 ([worklog](../SLICE-MB01-16-ordonantarile-la-director.md)) | Coded 08.12.2026, waits for the operator's test |

## Traps

- The app installed from **Samsung Internet** (seen: version 31, Android 17) gets no answer to the
  notification permission request, even with notifications allowed in the Android settings.
  Installed from Chrome on the same phone it works.
- The user may be wrong about which browser installed the app. Ask for the phone report: its
  `user_agent` tells.
