# K-BOT - STATUS, slice ME13 (eliminarea legaturii cu Access din K-BOT)

## Registry rows

| Slice | What | Status | Worklog |
|---|---|---|---|
| ME13-01 | 15.12.2026: clientul K-BOT fara nicio legatura cu Access (butoanele «Trimite in / Preia din Access», puntea `AccessBridge`, setarea caii Access, proiectul `KBot.Access`, DTO-urile si intrebarea «ce fel de client e» la actualizari) | `dotnet build KBot.sln` 0/0, nerulat, nevazut | [SLICE-ME13-01](../SLICE-ME13-01-eliminare-access-din-client.md) |
| ME13-02 | 15.12.2026: un singur pachet (scripturile de publicare / trimitere, `KBot.iss`, KBotAdmin Scripturi) si serverul (`update.py` ignora `?access=`, `access.py` raspuns fix, `routes/migrare` si `primite_access*` scoase din program) | Build 0/0, scripturi parsate, `py_compile` curat; nerulat, server nepublicat | [SLICE-ME13-02](../SLICE-ME13-02-build-unic-si-server.md) |
| ME13-03 | 15.12.2026: schimbarea parolei nu mai e oglindita pe serverul vechi (Access): fara `legacy_updated` in client, fara blocul legacy din `auth.py` | Build 0/0, `py_compile` curat; nerulat, server nepublicat | [SLICE-ME13-03](../SLICE-ME13-03-parola-fara-serverul-vechi.md) |

## Open threads

- De publicat pe server `update.py`, `access.py`, `main.py`, `efactura/__init__.py`, `auth/auth.py`, `utils/database.py` (de mana, de operator); primul push nou scrie `latest.json` plat.
- De hotarat: rutele VBA `require_access_sync`, randul `Setari.Access`.
- Ajutorul: numarul `0000-NN` pentru schimbarea din `clasificatii.md` (acum doar `ME13-01`).
- De sters `routes/access.py` cand nu mai sunt clienti mai vechi decat ME13-02.
