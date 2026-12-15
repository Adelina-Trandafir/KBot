# SC01 — Burse și transport (transport cadre)

## Registry
| Sub-slice | Ce | Stare |
|---|---|---|
| SC01-01 | Cercetare și propunere ([plan](../../PLANS/SLICE-SC01-01-burse-si-transport-offline.md)) | scris |
| SC01-02 / 03 | Prima versiune «Transport cadre» și instalarea ei ([plan](../../PLANS/SLICE-SC01-02-transport-cadre.md)) | înlocuită de 04-06 |
| [SC01-04](../SLICE-SC01-04-transport-cadre-tabele.md) | Tabele relaționale, `utf8mb3`, legături operații / OP / extrase | scripturi nerulate |
| [SC01-05](../SLICE-SC01-05-transport-cadre-server.md) | Salvare pe loc, regulile, persoană nouă | server nepublicat |
| [SC01-06](../SLICE-SC01-06-transport-cadre-ferestre.md) | Ferestre în Designer, popup cu maximizare, «Persoană nouă» în ribbon | compilat, neprobat |
| [SC01-07](../SLICE-SC01-07-transport-cadre-luni-nomenclatoare.md) | Doar lunile adăugate, «Adaugă lună», «Nomenclatoare», meniul din trei linii al rândului | compilat, neprobat; server nepublicat |
| [SC01-08](../SLICE-SC01-08-nomenclatoare-ribbon-propriu.md) | Fereastra «Nomenclatoare» cu ribbon propriu: «Descarcă nomenclatoare» + «Închide». Ajutor 0000-255 | compilat, neprobat; «Descarcă» estompat, neconectat |

| [SC01-09](../SLICE-SC01-09-descarcare-nomenclatoare.md) | «Descarcă nomenclatoare»: tarifele CJ Prahova din PDF în `AVACONT_COMUN`, cu blocare, progres și reîncărcarea arborelui. Ajutor 0000-255 | compilat; extractorul verificat pe octombrie + noiembrie (identic cu `date-kbot`); neprobat pe MariaDB/server/aplicație |
| [SC01-10](../SLICE-SC01-10-nomenclatoare-filtre-grupare.md) | «Nomenclatoare», «Rute și tarife»: filtre, coloane de plecare cu grupare strânsă, antet «Lunar» / «Săptămânal». Ajutor 0000-257 | compilat, nerulat |
| [SC01-11](../SLICE-SC01-11-adauga-luna-lista.md) | «Adaugă lună»: fereastră la jumătate de lățime, listă cu lunile decembrie → ianuarie. Ajutor 0000-258 | compilat, nerulat |
| [SC01-12](../SLICE-SC01-12-pontaj-direct-in-tabel-zile-lucratoare.md) | Pontaj scris în tabel (combo nume / CNP, rând de adăugare), maxim de zile lucrătoare cu tooltip, `ZileLibere` în `AVACONT_COMUN`, «Descarcă zile libere», fila «Zile lucrătoare» din «Nomenclatoare», «Persoană nouă» îngustă cu verificare de CNP. Ajutor 0000-259 | compilat, nerulat; SQL nerulat, server nepublicat |

| [SC01-13](../SLICE-SC01-13-transport-cadre-oras-traseu-ribbon.md) | «Traseu» tastat (denumire / număr rută), autoturism pe localități cu traseul cel mai scurt (tariful cel mai mic), oraș din buletin (`Persoane.Oras`), «Document justificativ» din nomenclator, casete fără aer vertical, toate butoanele în ribbon. Ajutor 0000-269 | compilat, nerulat; SQL nerulat, server nepublicat |

## Decizii (operator, 07.12.2026)
- Pe om și lună: un singur abonament lunar sau decont cu autoturismul; abonamentele săptămânale pot fi mai multe.
- Recalculare după pontaj doar fără operații contabile și fără ordin de plată; altfel blocaj cu mesaj.
- Fără bare informative: doar avertismente și erori.
- O lună apare doar după «Adaugă lună»; prima din an o scrie operatorul.
- Rândul are meniul din trei linii («Fișă», «Șterge»), fără coloană «✕».

## Open threads
- SC01-13: de rulat `SC01_13_01_persoane_oras.sql` pe TOATE BAZELE (înainte de server), apoi «Triggere» pentru `Persoane`; publicarea serverului; persoanele vechi n-au oraș (nu există încă modificare de persoană).
- SC01-12: de rulat `SC01_12_01_zile_libere_comun.sql` pe `AVACONT_COMUN`, drept de scriere pe `ZileLibere` pentru contul serviciului, publicarea serverului, apoi «Descarcă zile libere» în aplicație.
- SC01-09: de făcut de operator înainte de probă: `pip install -r requirements-reporting.txt` pe server (PyMuPDF), publicarea serverului, drept de scriere pe `NAVETA_*` pentru contul serviciului. Corectarea unei publicații existente (revizie nouă) nu e făcută.
- Generarea operațiilor contabile, a ordinelor de plată și legarea extraselor (tabelele există).
- Listare (centralizator / stat) și redeschiderea unei luni închise.
- Persoana adăugată din fereastră nu e și partener.
