# K-BOT pe serverul local (proba fara server real)

O copie a K-BOT care vorbeste numai cu un server pornit pe acest calculator (WSL), pe baza locala `000_DEMO`. Programul si serverul
adevarate nu sunt atinse.

```powershell
.\make.ps1    # construieste copia (din nou dupa fiecare schimbare in program)
.\start.ps1   # porneste serverul local si copia; afiseaza utilizatorul si parola de proba
```

- Serverul foloseste fisierele din `PYTHON/` asa cum sunt acum pe disc (se reiau la fiecare `start.ps1`), `https://127.0.0.1:5443`,
  configuratia locala din `/root/kbot/PYTHON/config.py`. Orice iesire catre alta adresa e refuzata. Jurnal: `/root/kbot/web/server.log`.
- Contul `proba@kbot.local` exista numai in baza locala (rol Contabil pe `000_DEMO`).
- Copia are titlul «K-BOT - PROBA LOCALA», exe `KBotLocal.exe`, setari, foldere si sesiune proprii.
- Oprite in copie: robotul FOREXE, testul de viteza, autorizarea ANAF, programul din zona de ceas, actualizarea.
- Nu se pot proba: FOREXE, ANAF / e-Factura, semnarea si intrarea cu certificat, e-mailul.

Oprirea serverului: `wsl -d Ubuntu-24.04 -u root -- bash <calea>/wsl.sh stop`.
