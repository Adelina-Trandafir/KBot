# SLICE-AV02-10 — Machetele OP Cod Bare și OP Multiplu

Cele două view-uri se deschid în aceeași fereastră popup custom. NavList-ul din stânga conține **OP Cod Bare** și **OP Multiplu**. Selectarea unei opțiuni afișează view-ul ales și grupul lui de comenzi în dreapta ribbon-ului ferestrei principale. Comanda **Închide** este comună.

## OP Cod Bare

În stânga view-ului sunt detaliile ordinului selectat, cu datele de emitere, ale plătitorului și ale beneficiarului. În dreapta sunt lista ordinelor salvate și secțiunea de facturi. Ribbon-ul conține **Adaugă OP**, **Modifică OP**, **Salvează OP**, **Renunță** și **Rapoarte**.

![Schiță OP Cod Bare cu NavList în stânga, detaliile ordinului și lista ordinelor salvate](SLICE-AV02-10/op-cod-bare.png)

Formularele Access folosite ca referință sunt [OPuri](../../Surse/RawExport/Forms/OPuri.txt) și [OPuri_sub](../../Surse/RawExport/Forms/OPuri_sub.txt).

## OP Multiplu

View-ul păstrează arborele OPME-urilor salvate în stânga, iar în dreapta afișează antetul documentului și grila OP-urilor incluse. **Adaugă / Elimină OP-uri** este sub grilă, în stânga totalului. **Exportă în XML** este în dreapta antetului documentului. Ribbon-ul conține **Adaugă OPME**, **Modifică**, **Șterge**, **Salvează** și **Renunță**.

![Schiță OP Multiplu cu NavList în stânga, arborele OPME, exportul lângă antet și selecția OP-urilor sub grilă](SLICE-AV02-10/op-multiplu.png)

Schița urmărește formularele Access și comanda de export. [OPME](../../Surse/RawExport/Forms/OPME.txt) · [OPME_S](../../Surse/RawExport/Forms/OPME_S.txt) · [OPME_A](../../Surse/RawExport/Forms/OPME_A.txt) · [Export XML F1129](../../Surse/RawExport/Modules/ExportXML.bas.txt#L80)

Schițele folosesc date fictive.
