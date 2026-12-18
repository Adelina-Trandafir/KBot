# SLICE-0135-01 -- web tooltip: the ANAF look, 10.5 pt text

## What changed and why

Operator, 18.12.2026: in the web applications (VERCON, ADECHIT, portal, inventory) the tooltip looked out of place and its font was too small.
The KBOT tooltip (`PYTHON/static/js/components/tooltip/`) was an old copy of the ANAF one (`ANAF/UI/components/tooltip`), which has moved on.

- **Look** (`tooltip.css`): the pale-yellow bold-italic card with a 2 px padding is replaced by the ANAF card: normal text, 8 px corners,
  soft shadow, a narrow tinted column with the level icon (info / success / warning / error), level backgrounds for success, warning and error.
  Colours come from the apps' own variables (`--card`, `--ink`, `--line`, `--blue`, `--err-*`); the dark theme has explicit values in the tooltip rule,
  because the apps' dark variables are scoped to `.portal` and the tooltip is mounted on `body`.
- **Font**: default text size 9 pt -> **10.5 pt** (`TOOLTIP_DEFAULTS.fontSizePt`), CSS fallback also 10.5 pt.
- **Accent label**: `blue` was labelled «Galben pal» (it was pale yellow); it is now the application blue, labelled «Albastru aplicație».
- **Script** (`tooltip.js`): ported from ANAF: level icon span (`kbot-tooltip--icon`), `options.renderContent(container)` with cleanup,
  placement to the right/left of a `.kmenu-popup` for anchored tooltips. Not ported: `reportError` / `t()` (ANAF-only modules),
  the ANAF mobile query and `relevant()` changes (KBOT keeps its own).
- Help: «Setări tooltip» (VERCON) and «Indicațiile de lângă controale» (ADECHIT) carry `slice: 0135-01` and mention the icon column and 10.5 pt.

## Files touched

`PYTHON/static/js/components/tooltip/tooltip.js`, `tooltip.css`, `tooltip-config.js`; `PYTHON/static/help/vercon.json`, `adechit.json`.

## Test results

No test code, no test run (operator rule). Looked at in the browser pane with a scratch page (info / success / warning / anchored, light and dark):
text computed at 14 px (= 10.5 pt), icon column and level colours drawn, dark theme readable. No console errors seen.

## Left unverified or deferred

- Not opened inside VERCON / ADECHIT / the portal themselves (they need the server); the 11 callers keep the same `showTooltip` API.
- A browser that already saved tooltip settings (localStorage `kbot-tooltip-settings-v1`) keeps its saved size; «Implicit» in «Setări tooltip» takes 10.5 pt.
- The error-level card was not seen on screen (the scratch page showed only three at once: the component queues the 4th, as before).
- Files are not registered for publication (no server work, per the rules).
