# KBotAdmin pe baza locală

O copie de probă a KBOTADMIN care vorbește **numai** cu Linux-ul local (WSL `Ubuntu-24.04`, baza din `/root/kbot`).
Proiectul real nu se schimbă: sursele se copiază în `run\` (ignorat de git) și se modifică acolo.

## Cum se folosește

Construire (prima dată și după fiecare schimbare în surse):

```powershell
tools\KBotAdminLocal\make.ps1
```

Pornire cu fereastra, apoi «Conectare»:

```powershell
tools\KBotAdminLocal\start.ps1
```

Proba automată (fără nimeni la calculator; fereastra stă în afara ecranului, pozele și jurnalul ajung în `run\probe-out`).
Serverul SSH local trebuie să fie pornit (`start.ps1` îl pornește):

```powershell
tools\KBotAdminLocal\run\KBotAdmin\bin\Debug\net8.0-windows\KBotAdminLocal.exe --probe
```

## De ce nu poate ajunge la serverul real

- Adresa implicită din copie este `127.0.0.1`; SSH și SFTP refuză orice altă adresă; la fel singura legătură HTTP.
- Cheia SSH este făcută numai pentru probă; cheile din `%USERPROFILE%\.ssh` nu sunt folosite.
- Fișierele `.ps1` de publicare nu se copiază, iar `config.py` din proiect nu ajunge în Linux-ul local.
- Are alt nume (`KBotAdminLocal.exe`), titlu «PROBA LOCALA» și nu se amestecă cu KBOTADMIN-ul real.

«Aplică local» scrie în `run\PYTHON` și în catalogul din `run\`, nu în proiect.

Proba automată acoperă pagina «SQL aplicații»: deschiderea catalogului, o rulare cu etichetă, una cu `FOR UPDATE` și
parametri, și «Aplică local». Celelalte pagini se probează cu mâna.
