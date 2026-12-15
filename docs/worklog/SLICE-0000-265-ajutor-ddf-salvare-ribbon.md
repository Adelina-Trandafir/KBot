# SLICE-0000-265 - help for 0051-05

## What changed and why
The DDF editor lost its footer buttons; «Salvează» is in the right end of the ribbon.
- `contabil/ddf/editor.md` (capture `ddf-editor` marked to be redone), `contabil/ribbon.md`.
- `tours/tur-ddf-editor.md`: the two button steps are one, on the ribbon.
- `tutorials/revizie-din-rezervare.md`, last step: points at `ribbon.ddf_salveaza`. No guard can be put on a ribbon
  button, so the press now runs the save (which still asks before writing); before, the first press was swallowed.

## Left unverified
Tour and tutorial not run on screen. The capture has to be taken again.
