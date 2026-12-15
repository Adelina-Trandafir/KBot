# SLICE-ME13-03 - schimbarea parolei nu mai atinge serverul vechi (Access)

## Ce s-a schimbat si de ce
Cererea operatorului, 15.12.2026, continuare ME13: sincronizarea parolei cu «serverul vechi» este o legatura cu sistemul Access si se scoate.
- Server (`PYTHON/routes/auth/auth.py`): `POST /api/auth/password/change` schimba parola DOAR pe serverul K-BOT; blocul care incerca aceeasi schimbare pe serverul vechi a plecat, odata cu importul `legacy_server_address` si cu functia din `utils/database.py` (nefolosita de nimeni altcineva). Raspunsul pastreaza `"legacy_updated": true`, constant, doar ca sa nu afiseze clientii mai vechi avertismentul «Serverul vechi (Access) NU a putut fi actualizat».
- Client: `PasswordChangeResult.LegacyUpdated`, `ForcedPasswordChangeForm.LegacyUpdated` si cele doua avertismente (`LoginForm` dupa schimbarea obligatorie, `SetariInfoView` dupa schimbarea voluntara) au disparut; ramane doar mesajul de succes.

## Fisiere
`PYTHON/routes/auth/auth.py`, `PYTHON/utils/database.py`, `src/KBot.Domain/Auth/PasswordChangeInfo.vb`, `src/KBot.App/Auth/LoginForm.vb`, `src/KBot.App/Auth/ForcedPasswordChangeForm.vb`, `src/KBot.App/Setari/Views/SetariInfoView.vb`.

## Teste
`dotnet build KBot.sln`: 0 erori, 0 avertismente; `py_compile` curat pe `auth.py` si `database.py`. Teste nerulate.

## Neverificat / lasat
- Nerulat: nu am schimbat o parola nici local, nici pe server; serverul nepublicat.
- Parola unui cont ramas pe serverul vechi nu se mai aliniaza: daca aplicatia Access inca se autentifica acolo, acea parola ramane cea veche.
- Raman nesterse: rutele VBA `require_access_sync` si randul `Setari.Access` (vezi ME13-02).
