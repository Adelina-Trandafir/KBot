# SLICE-ME23-13 - «Interogari pe baze»: paginile SQL / PYTHON si butoanele in ribbon

16.12.2026.

- Bara orizontala `navQuery` peste pagini: «SQL» (`MultiQueryView`, `sql.png`) si «PYTHON» (`ApplicationSqlView`, `python.png`). Butonul din ribbon
  «Interogari pe baze» revine la pagina folosita ultima oara. Butonul «SQL aplicatii» a fost scos.
- In dreapta ribbonului: «Rulează» (`play.png`) si «Verifică SQL» (`play_check.png`) pe ambele pagini; pe PYTHON si «Deschide JSON…»,
  «Definiție», «Vezi diferența». Butoanele au disparut de pe cele doua forme, ca si randul cu baza tinta (se vede in arborele principal) si, pe PYTHON, randul cu fisierul sursa.
- Paginile spun prin `CommandStateChanged` + `CanRunNow` / `CanOpenCatalog` / `CanShowDefinition` / `CanShowDiff` cand sunt
  active butoanele.
- Arborele paginii PYTHON are `SearchShowAllLeaves`: un rand gasit la cautare isi arata toate frunzele directe.

Fisiere: `KBotAdmin/MainForm.Queries.vb` (nou), `MainForm.vb`, `MainForm.Designer.vb`, `Views/MultiQueryView*.vb`,
`Views/ApplicationSqlView*.vb`, `Images/python.png`, `Images/sql.png`, `Images/play.png`, `Images/play_check.png`, `KBotAdmin.vbproj`. Build KBotAdmin: 0 erori; nerulat, nevazut.
