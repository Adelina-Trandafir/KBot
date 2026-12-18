# SLICE-ME23-19 - Arborele SQL: optiune «doar interogarile blocate»

18.12.2026. Cerere: in arborele paginii «SQL aplicatii» sa se poata vedea doar interogarile cu lacat, ca sa fie usor de gasit printre cele 4000+.

## Ce s-a facut

- Antetul arborelui are butonul «Optiuni de afisare» (aceeasi iconita ca la pagina VERCON SFP). Deschide un popup cu doua optiuni:
  «Arata doar interogarile blocate» si «Arata toate interogarile»; la inceput este aleasa a doua.
- Cu prima optiune arborele se reconstruieste numai cu interogarile blocate (ME23-18), cu aplicatiile, fisierele si functiile lor; interogarea aleasa
  ramane aleasa daca se vede si dupa schimbare, altfel editorul se goleste.
- Antetul arborelui nu era afisat deloc (`HeaderVisible` e implicit fals si pagina nu il pornea): acum `p_tree.HeaderVisible = True`, deci se vede si butonul.
- FileVersion KBotAdmin 1.2.0.37. Build 0 erori; nevazut pe ecran, neprobat de operator. Programul KBOTADMIN nu se publica.
