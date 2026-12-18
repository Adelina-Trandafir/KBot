# SLICE-ME01-62 - Publicare: mesajul pentru fisiere neinregistrate complet

18.12.2026. Verificarea catalogului SQL din KBOTADMIN (`ApplicationSqlCatalogPublication.CheckBatch`) oprea publicarea cu
«Amprenta sursei din lot difera de catalogul SQL: <fisier>. Actualizati catalogul si scanati din nou.» - la primul fisier gasit.

- Acum strange toate fisierele a caror amprenta difera de catalog si arata un singur mesaj:
  «Fisierele urmatoare nu sunt inregistrate complet:» + cate o cale pe linie.
- Mesajul «Catalogul SQL are amprente lipsa sau neconcordante pentru <fisier>.» (catalogul insusi gresit) ramane neschimbat.
- Cauza gasita pe loc: `admin_query.py` modificat de ME23-23 dupa ultima scanare a catalogului (`e750b037...` in catalog, `c4cbb82a...` pe disc).
- Build `KBotAdmin.vbproj` 0 erori; nerulat pe ecran.
