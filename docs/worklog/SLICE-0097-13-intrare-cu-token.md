# SLICE-0097-13 - intrarea in K-BOT cu tokenul ANAF

Cererea operatorului, 01.12.2026. Planul: `docs/PLANS/PLAN_LOGIN_TOKEN.md`. Slice-ul: «ultimul care a lucrat sau a creat
partea de login»; ales 0097 (0097-04/05 sunt ultimele lucrari despre login; TRAY-02 a atins doar 3 randuri din fereastra
pentru tray), sub-slice-ul 13 = urmatorul liber.

## Ce s-a schimbat si de ce

- **Intrare cu token:** buton «Intră cu token» sub «Continuă». Selectorul de certificat (cel de la FOREXE), PIN-ul cerut
  de programul tokenului, unitatea, «Autentificare». Fara utilizator si parola.
- **Token pastrat activ:** dupa o intrare reusita certificatul devine cel memorat (FOREXE «Conectare» il foloseste), iar
  reautentificarea tacuta a sesiunii expirate se face cu el (`SessionCredentials.RememberCertificate`).
- **Inrolare per utilizator:** Setari > Autentificare > «Tokenul meu»: parola + cod pe e-mail, apoi starea, «Înrolează
  tokenul», «Dezactivează».
- **Refolosire:** tabela `Utilizatori_Certificate`, hostul `cert.k-bot.ro` si rutele portalului (0110-03/04). Pe server
  e o singura ruta noua, `POST /api/portal/certificat/kbot`; cautarea certificatului inrolat a fost scoasa din
  `certificat_login` in `_enrolled_user`, folosita de ambele (comportamentul portalului neschimbat).
- Ruta noua raspunde doar pe hostul de certificat si refuza conturile cu parola initiala.
- Tray-ul pastreaza intrarea cu parola (nu primeste serviciul de token, deci nu are butonul).
- `CertificateSelectionForm` are optiunea sa nu memoreze alegerea; certificatul se memoreaza abia dupa o intrare reusita.
- `KbotForm` primeste serviciul de token ca parametru optional (testele existente il construiesc fara el).

## Selectorul de certificate nu mai deschide ferestre Windows (01.12.2026)

La proba operatorului, selectorul deschidea cheia fiecarui certificat din Windows; la `AVATAR SOFT SRL` a aparut o
fereastra Windows, anulata, iar anularea a ajuns in jurnalul de erori (`certificate_filter.log` si `harness_errors.log`,
11:38:02-05). Acum `SilentKeyProbe` incearca intai deschiderea fara interfata (`CryptAcquireCertificatePrivateKey` cu
`CRYPT_ACQUIRE_SILENT_FLAG`); cheia care nu se deschide asa e respinsa cu motivul in `certificate_filter.log`, fara
rand in jurnalul de erori. Se aplica selectorului comun (FOREXE, «Intră cu token», «Înrolează tokenul»). Neschimbat:
lista de certificate de la E-Factura (`CertificateFinder`), care deschide cheile ca inainte.

## Incidentul anteturilor de certificat (gasit la 01.12.2026, inchis pe server)

Hosturile fara certificat (`k-bot.ro`, `kbot.avatarsoft.ro`, portul 5008) trimiteau mai departe anteturile `X-SSL-*`
ale clientului (pasul manual din 0110-04, nefacut). Operatorul a inclus in cele trei site-uri nginx
`snippets/kbot-fara-certificat.conf` (`location ^~ /api/portal/certificat/` cu anteturile golite); proba cu certificat
inventat e refuzata pe toate. Blocul exista numai pe server, nu in repo.

## Fisiere atinse

- Server: `PYTHON/routes/portal/certificat.py`.
- `src/KBot.Domain/Auth/CertificateAuthModels.vb` (nou).
- `src/KBot.Api/{ICertificateAuthApi,CertificateAuthApi}.vb` (noi), `ApiOptions.vb`.
- `src/KBot.Common/SessionCredentials.vb`.
- `src/KBot.Forexe/Helpers/CertificateSelectionForm.vb`, `Services/CertificateService.vb`,
  `Services/SilentKeyProbe.vb` (nou).
- `src/KBot.App/Auth/LoginForm{,.Designer}.vb`, `Auth/LoginForm.Token.vb` (nou).
- `src/KBot.App/Setari/SetariForm.vb`, `Setari/Views/SetariAutentificareView{,.Designer}.vb`,
  `SetariAutentificareView.Token.vb` (nou).
- `src/KBot.App/{Program.vb,KBotForm/KbotForm.vb,KBot.App.vbproj}`.
- Ajutor: `HelpContent/contabil/{autentificare,setari}.md`, `help-version.txt` (etichete `0097-13, 0000-200`, [worklog](SLICE-0000-200-ajutor-intrare-cu-token.md)). Capturile
  `conectare-fereastra` si `setari-autentificare` marcate `redo`.
- `docs/PLANS/PLAN_LOGIN_TOKEN.md` (nou).

## Rezultate

- `dotnet build KBot.sln`: 0 avertismente, 0 erori.
- `certificat.py`: analiza sintactica trecuta.

## Neverificat / amanat

- Eu nu am rulat si nu am vazut nimic pe ecran; fara teste. Operatorul a deschis selectorul (11:38); intrarea si
  inrolarea cu tokenul nu sunt confirmate.
- Verificarea tacuta nu e probata cu niciun token: un token al carui driver cere interfata chiar si numai pentru
  deschiderea cheii ar disparea din lista (se vede in `certificate_filter.log`).
- Neprobat: daca PIN-ul e cerut o data sau de doua ori (alegerea unitatii si intrarea refolosesc aceeasi conexiune);
  reautentificarea tacuta cu tokenul.
- **Server nepublicat:** `certificat.py` il pune operatorul de mana, cu repornirea serviciului. Fara DDL, fara nginx.
- Protectia anteturilor sta numai in nginx: verificarea de host din cod nu ajunge singura (portul 5008 accepta orice
  nume de host). Blocul in repo si o a doua verificare in cod nu sunt facute.
- Autoritati: doar cele din `calificate.pem`; probat real doar certSIGN (prin portal).
- FileVersion neridicat (se ridica la publicare).
