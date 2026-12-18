# SLICE-AD23-06 — Listele se deschid de sus în jos, ca meniul

18.12.2026. Lista combo (ex. taxa zilnică) creștea de la stânga la dreapta, din cauza `transition: all` pe lățime și poziție. Acum tranziția animă doar umbra, iar combo-urile, combo-urile cu arbore și calendarul se deschid ca meniul: caseta crește de la înălțimea 0 (în sus când se deschide deasupra), cu umbra odată cu ea.

Fișiere: `css/menu.css` (animațiile comune), `combobox.css`, `datepicker.css`, `combotree/combotree.css`, `adechit-controls.css`, `js/components/combobox/combobox-ui.js`, `datepicker/datepicker.js`, `combotree/combotree.js`, ajutor, ghid.
Verificat: `node --check`, JSON-ul de ajutor. Nevăzut în browser; nepublicat.
