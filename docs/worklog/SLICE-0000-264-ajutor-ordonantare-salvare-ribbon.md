# SLICE-0000-264 - help for ORD0-02

## What changed and why
The ordonantare editor lost its footer buttons; «Salvează» is in the right end of the ribbon.
- `contabil/vederi/ord-editor.md` (section «Salvarea»; capture `ord-editor` marked to be redone), `ord-generare.md`,
  `contabil/ribbon.md`.
- `tutorials/ordonantare-din-plata.md`, last step: it now points at the ribbon button (`ribbon.ord_salveaza`). A guard
  cannot be put on a ribbon button, so the press now runs the save (which still asks «Salvez datele?»), as the
  «parteneri» tutorial does; before, the first press was swallowed.

## Test results
`Check-Help.ps1`: the checker learned the ORD family (tools/HelpCheck/Check-Help.ps1); what is left on these files is only the old «no slice under it»
lines of the tutorial (blank line between heading and tag, as before).

## Left unverified
The tutorial step was not run on screen. The capture `ord-editor` has to be taken again.
