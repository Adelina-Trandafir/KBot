# Plan - sign in to K-BOT with the ANAF token (SLICE-0097-13)

Operator request, 01.12.2026: at the K-BOT entry, an option to sign in with the ANAF token, kept as the active one
(model: the unit unlock of the ANAF project, `MainWindow.FiscalAccess.vb`); in Settings, an option to enrol the token
per user. Button caption chosen by the operator: «Intră cu token».

## Reused as it is (portal, slices 0110-03 / 0110-04)

| Need | Already there |
|---|---|
| Table of enrolled certificates | `AVACONT_COMUN.Utilizatori_Certificate` |
| TLS host that asks for the certificate | `cert.k-bot.ro`, `location /api/portal/certificat/` (no nginx change) |
| Certificate check + enrolled user | `routes/portal/certificat.py` |
| Units of the user | `/api/portal/certificat/login` then `GET /api/portal/me` |
| Enrol / state / switch off | `/api/portal/login` + `/api/portal/verifica`, then `certificat/inroleaza`, `/stare`, `/dezactiveaza` |

A certificate enrolled in the web portal works in the desktop application, and the other way round.

## New on the server (one route)

`POST /api/portal/certificat/kbot {db_name, machine}` - the certificate of the connection is the proof; the answer has
the shape of `/api/auth/login` plus `UN`. Needed because a portal token is not a K-BOT bearer token, on purpose.
Accepted on the certificate host only (the `X-SSL-*` headers are trusted only there). Refused while the account still
has its initial password. Same unit authorization and session version as the password login.

## Client

- `KBot.Api`: `ICertificateAuthApi` / `CertificateAuthApi`.
- Login window: «Intră cu token» -> certificate picker (the FOREXE one) -> PIN -> unit -> «Autentificare».
- Active token: after a successful sign-in the certificate becomes the remembered one (FOREXE «Conectare» uses it),
  and the silent re-login of an expired session uses it instead of a password.
- Settings -> «Autentificare»: section «Tokenul meu»: password + mailed code, then state, «Înrolează tokenul»,
  «Dezactivează». One active token per user (server rule).
- The tray application keeps the password sign-in (the button is not shown there).

## Limits

Trusted authorities are the ones in `/etc/nginx/ca/calificate.pem` (certSIGN, DigiSign, Trans Sped); only certSIGN was
tried for real. Revocation is `Activ = 0` on the row (no OCSP / CRL), as for the portal.

## Publication (operator, by hand)

Server: `PYTHON/routes/portal/certificat.py`, restart of the service. No DDL. Check that the main host blanks the
`X-SSL-*` headers (0110-04 left it unconfirmed).
