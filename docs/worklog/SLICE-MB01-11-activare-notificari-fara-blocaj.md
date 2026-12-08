# SLICE-MB01-11 - KBOT Mobil: notification activation no longer leaves the page disabled

## What changed and why

The page disables all controls while an action runs, and a phone step that never answered left them
disabled with no explanation.

- While the setting changes, the text under the checkbox is «Se activează notificările…» or
  «Se opresc notificările…».
- Time limits: permission 60 s; service start, subscribe, reading the subscription and
  unsubscribe 20 s each. On expiry the controls come back and the message names the step.
- Phone errors are written under the checkbox. Server errors keep the common handling.
- The «Pe iPhone...» text is shown only on Apple devices.
- The notification state is read even when the document list fails. If the state itself cannot be
  read, the text under the checkbox says so.

## Files touched

- `PYTHON/KbotMobil/web/push-client.js`
- `PYTHON/KbotMobil/web/app.js`
- `PYTHON/KbotMobil/README.md`

## Test results

Syntax check (`node --check`) of the two JavaScript files. Confirmed by Adelina on 08.12.2026.

## Left unverified or deferred

- The server request that saves the subscription has no time limit (not a phone step).
- The passkey and sign-out actions have no waiting text; the passkey step has no time limit.
- An error raised by the browser itself (not a time limit) is shown with the browser's own wording.
- Help: no in-app help topic covers KBOT Mobil; the only user text is the package README.
