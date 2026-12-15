# SLICE-ME12-01 - KBotAdmin: avertisment cand expira certificatul pastrat pentru site-ul CJ Prahova

## Ce s-a schimbat si de ce
Cererea operatorului, 11.12.2026: descarcarea tarifelor de transport (SC01-09) foloseste lantul de certificate pastrat in `PYTHON/routes/avacont/introducere_date/transport_cadre/cjph_chain.txt` (site-ul cjph.ro nu trimite certificatul intermediar). Intermediarul Let's Encrypt `YE1` expira la 02.09.2028; KBotAdmin trebuie sa spuna cu cateva zile inainte ca fisierul trebuie schimbat.
- La pornire (dupa citirea serverului), KBotAdmin citeste fisierul din dosarul trimis pe server si ia cea mai apropiata data de sfarsit dintre certificatele din el (data se citeste din certificat, nu e scrisa de mana).
- Cu 30 de zile inainte (`CertificateWatch.WarnDays`) si dupa expirare, la FIECARE pornire apare un mesaj de avertisment: cand expira (sau a expirat) si ce trebuie facut (se inlocuieste fisierul cu certificatul nou al site-ului, apoi se publica pe server). Fisier lipsa sau fara certificate = tot mesaj. Cu mai mult de 30 de zile pana la sfarsit nu apare nimic.
- Fisierul are extensia `.txt` (nu `.pem`): lista de extensii publicate de KBotAdmin nu contine `pem`.

## Fisiere
- `KBotAdmin/Core/CertificateWatch.vb` (nou), `KBotAdmin/MainForm.vb` (`WarnCertificateExpiry` in `OnShown`), `KBotAdmin/KBotAdmin.vbproj` (FileVersion 1.2.0.30)
- legat de [SC01-09](SLICE-SC01-09-descarcare-nomenclatoare.md)

## Teste
`KBotAdmin` compilat intr-un dosar temporar: 0 erori, 0 avertismente.

## Neverificat
Nerulat: nu am pornit KBotAdmin, deci nu am vazut mesajul si nu am rulat citirea datei pe fisierul real (dupa openssl: `YE1` expira la 02.09.2028, `Root YE` in 2045; mesajul ar aparea de la 03.08.2028).
