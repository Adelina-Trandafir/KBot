# SLICE-BRS0-08 - KBotAdmin: a reminder in August to look for the school calendar

Committed 18.12.2026 (`1e8e26629`, «from Codex's uncommitted work», together with BRS0-07). **This worklog was written afterwards (19.12.2026)** from that commit; no
other record of the slice was found. Reason: the vacations of the school year (needed by the scholarship statement, BRS0-02..07) are typed in once a year, when the
new school calendar is published.

## What changed and why

- `KBotAdmin/MainForm.vb`: `RemindSchoolCalendar`, called first in `OnShown`. In **August** only, once per calendar day, it shows
  «Este momentul să căutați calendarul pentru anul școlar <an>–<an+1>.» (title «Calendar școlar», `KBotMessage.Show`, information icon), then stores today's date and saves the
  settings. In any other month, or if it was already shown today, it returns at once. A failure is logged (`GlobalErrorLog`) and swallowed (UI boundary).
- `KBotAdmin/Core/AdminSettings.vb`: new setting `p_LastSchoolCalendarReminder As Date?` (the local date the reminder was last shown), kept with the other admin settings.

## Files touched

`KBotAdmin/MainForm.vb`, `KBotAdmin/Core/AdminSettings.vb`.

## Not verified

- Never seen on screen (it only fires in August; today is December). Nothing tests the August branch.
- No help text: KBotAdmin is an operator tool, outside the in-app help.
