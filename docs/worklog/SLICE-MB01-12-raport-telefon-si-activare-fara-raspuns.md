# SLICE-MB01-12 - KBOT Mobil: phone report, and activation when the permission request is silent

## What changed and why

Some phones give no answer to the notification permission request, and nothing could be read from
them.

- A permission already given is not asked again.
- No answer to the permission request: the service worker and the subscription are tried anyway.
  An answered refusal still stops the activation.
- The steps of the last activation are kept on the phone (`localStorage`).
- Button «Trimite datele telefonului»: the phone's readings go to
  `POST /api/kbot-mobil/diagnostic` and into `kbot_mobil_telefon.log`, listed by KBotAdmin's logs
  page. The report holds the account's e-mail and the push service's host, not the full address.

## Files touched

- `PYTHON/KbotMobil/web/push-client.js`
- `PYTHON/KbotMobil/web/diagnostic.js` (new)
- `PYTHON/KbotMobil/web/app.js`
- `PYTHON/KbotMobil/web/index.html`
- `PYTHON/KbotMobil/web/documents.css`
- `PYTHON/KbotMobil/diagnostic.py` (new)
- `PYTHON/KbotMobil/routes.py`
- `PYTHON/routes/admin_cli/admin_logs.py`
- `PYTHON/KbotMobil/README.md`

## Test results

Syntax check (`node --check` for JavaScript, `ast.parse` for Python). Adelina sent reports from two
phones, read them in KBotAdmin and confirmed on 08.12.2026.

## Left unverified or deferred

- Whether the subscription succeeds on a phone whose permission request is silent.
- Help: no in-app help topic covers KBOT Mobil; the only user text is the package README.
