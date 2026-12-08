# SLICE-CAB0-02 - «Generează XML» pe nota de corectie

## Ce s-a schimbat si de ce

Cererea operatorului (08.12.2026): XML-ul notei, in forma citita de butonul «IMPORT XML» al formularului F1135.
Buton nou pe pagina «Vizualizare» din «Note corecție»; intreaba unde salveaza (`NOTA_CAB_{nr}_{an}.xml`). Activ doar pe o
nota, nu pe o luna. Continutul este acelasi cu `f1135.xml` atasat in PDF-ul notei (`CabCorrectionNoteRules.ExportXml`).

## Schema, dedusa din scriptul formularului (`Surse/NotaCab.xdp`, `csDataTool.executeImport`)

- Extensie `.xml`, UTF-8; radacina `<f1135 `; orice alt nume de eticheta sau atribut este respins (`csValidare.validareXML`).
- La import se citesc din radacina `cif`, `numar_nota`, `data_nota`, `cif_ep`, `denumire_ep`; din `nota_rand` toate atributele.
- Sume cu punct zecimal, fara separator de mii; date `zz.ll.aaaa`; campurile goale lipsesc; entitatile XML nu sunt decodate.

## Fisiere

`KBot.App`: `KBotForm/Views/NoteCabView.vb`, `NoteCab/CabNoteVizualizarePage.vb` + `.Designer.vb`, `NoteCab/CabNoteFiles.vb`.

## Teste

Fara teste. Compilare `KBot.App` (`-t:Compile`, aplicatia era deschisa): fara erori.

## Neverificat

Butonul nevazut pe ecran; importul XML-ului in Adobe neincercat.
