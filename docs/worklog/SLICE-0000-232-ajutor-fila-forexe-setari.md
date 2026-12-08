# SLICE 0000-232 - help: the FOREXE tab of Settings > Application (08.12.2026)

Slice 0114-33. `contabil.setari` has a new section for the tab; the places that pointed to «Setari > Aplicatie» for these settings now
name the tab; the step «Consola FOREXE detaliata» of `tur-avansat` rings the tab instead of the combo (hidden while another tab is open).

Also removed the last step («Jurnal») of `tur-setari`: the page left Settings (0113 / 0118) and the step pointed to a nav item that no longer exists.

## Files touched
`HelpContent/contabil/setari.md`, `avansat/jurnale.md`, `contabil/efactura/index.md`, `contabil/forexe/descarcare.md`,
`contabil/forexe/index.md`, `tours/tur-avansat.md`, `tours/tur-forexe.md`, `tours/tur-setari.md`.

## Capturi de refacut
`setari`.

## Test results
`Check-Help.ps1`: see the status row.
