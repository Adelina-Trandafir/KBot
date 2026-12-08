# SLICE-MB01-13 - KBOT Mobil: send Samsung Internet users to Chrome

## What changed and why

The app installed from Samsung Internet 31 on Android 17 gets no answer to the notification
permission request
([SamsungInternet/support#123](https://github.com/SamsungInternet/support/issues/123)). On the
same phone (SM-S948B), Chrome activates the notifications.

- Samsung Internet, in a tab or installed: only the explanation and the button «Deschide în
  Chrome». No sign-in, list or install. The installed app is also told to be uninstalled.
- The button uses an Android intent address, with Chrome's store page as its fallback.
- The «browser cannot receive notifications» text names only Chrome.

## Files touched

- `PYTHON/KbotMobil/web/app.js`
- `PYTHON/KbotMobil/web/push-client.js`
- `PYTHON/KbotMobil/web/index.html`
- `PYTHON/KbotMobil/web/layout.css`
- `PYTHON/KbotMobil/README.md`

## Test results

Syntax check (`node --check`). Adelina confirmed on 08.12.2026 that installing from Chrome solved
the phone that failed, and that in Samsung Internet the button opens the browser chooser, from which
Chrome opens the page. The Samsung screen with only the message and the button: confirmed with
`/ssh` the same day.

## Left unverified or deferred

- A phone without Chrome: whether the chooser or the store page appears.
- Help: no in-app help topic covers KBOT Mobil; the only user text is the package README.
