# SLICE-EXT0-01 - PDF-ul original al extrasului: pe server, deschidere si tiparire

Cererea operatorului, 08.12.2026. Slice dat de operator. Familie noua: extrase.

## Ce s-a schimbat si de ce

- **Inainte:** PDF-ul semnat ramanea doar pe calculatorul care l-a descarcat; pe server ajungea numai XML-ul.
- **Acum:** dupa import, PDF-ul fiecarui extras scris atunci urca pe server (`FX_Extrase_PDF`), octet cu octet.
  Extrasele vechi NU urca (decizia operatorului).
- Click dreapta pe un rand (antet sau operatiune), in vederea «Extrase» si in «Extrase de cont»:
  «Deschide extrasul», «Tipărește extrasul». Sursa: copia de pe server (prin cache-ul din folderul de extrase),
  altfel fisierul de pe acest calculator, altfel mesaj.
- Importul curat ramane tacut. O singura atentionare cand PDF-uri nu au ajuns pe server.
- Semnatura nu se poate muta pe un PDF generat de noi: se pastreaza originalul.

## Fisiere atinse

- `sql/EXT0_01_fx_extrase_pdf.sql` (nou).
- `PYTHON/routes/forexe/extrase_pdf.py` (nou), `__init__.py`, `extrase.py` (raspunsul importului: `noi`),
  `extrase_lista.py` (`nume_fisier`, `cale_fisier`, `pdf_sha`), `pdf.py` (familie fara bucati).
- `src/KBot.Domain/{ExtraseInfo,ImportExtraseRezultat}.vb` (FileVersion 1.2.27.0).
- `src/KBot.Api/{IExtrasPdfApi,ApiClient.ExtrasPdf}.vb` (noi), `ApiClient.vb`, `UpsertAngajamenteRequest.vb`
  (FileVersion 1.0.37.0).
- `src/KBot.App/Views/Comune/Extrase/{ExtrasPdfActions,ExtrasePanel.Menu}.vb` (noi), `ExtraseForm.vb`,
  `KBotForm/Views/ExtraseView.vb`, `KBotForm/Operations/KbotForm.Extrase.vb`, `KBot.App.vbproj`.
- Ajutor (0000-228): `contabil/vederi/extrase.md`, `tutorials/fereastra-extrase.md`.
- `tools/HelpCheck/Check-Help.ps1` recunoaste familia EXT0.

## Rezultate

- `dotnet build src/KBot.App`: 0 avertismente, 0 erori. `py_compile` pe fisierele Python atinse: curat.
- Teste: nerulate, necerute.

## Neverificat / amanat

- Confirmat de Adelina dupa proba (08.12.2026) si inregistrat pentru publicare / finalizare din KBOTADMIN.
- Server: `sql/EXT0_01_fx_extrase_pdf.sql` prin «Interogare pe SURSA» + sincronizarea unitatilor;
  `extrase_pdf.py`, `__init__.py`, `extrase.py`, `extrase_lista.py`, `pdf.py` cu repornire.
- `FX_Extrase_PDF` are cheie straina simpla spre `FX_Extrase_F`: stergerea unui extras cere intai stergerea PDF-ului.
- Un PDF care nu urca la import nu mai este reincercat automat (decat daca extrasul se mai descarca o data,
  caz in care importul il sare). El ramane de deschis pe calculatorul care l-a descarcat.
- CAPCANA: `extrase.py` contine si modificarea AV24-01 (`Unitati WHERE Proiect = 0`). Inainte de publicarea lui
  trebuie rulat `sql/AV24_01_unitati_proiect.sql` (SURSA + sincronizare), altfel importul extraselor cade.
- `KBot.App.vbproj`, `KBot.Api.vbproj` si cele doua fisiere de status comune contin si modificari ale altor taskuri.
- Nimic comis.
