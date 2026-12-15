# SLICE-SC01-12 — Transport cadre: pontaj scris în tabel, zile lucrătoare, «Persoană nouă»

Cererea operatorului, 11.12.2026.

## Grila de prezență (`NavetaCadreForm.Prezenta.vb`, nou)
- «Cadru didactic» și «CNP» sunt comboboxuri cu tastare; text în afara listei = persoană nouă → `NavetaPersonForm` completată, apoi rândul ia ce s-a salvat.
- Rândul de adăugare este editabil; zilele pornesc de la 0. Persoana unui rând existent nu se schimbă (rândul se modifică pe loc).
- Zilele se refuză cu mesaj (peste maxim, sumă peste program, rând fără persoană, decont blocat); recalcularea deconturilor rămâne cea din fișă.
- Tooltip tabelar pe «Zile program»: calendaristice, weekend, fiecare sărbătoare, maxim.

## Zile lucrătoare
- Maxim = zile luni–vineri minus sărbătorile care cad în ele (`calendar_work.py`). Fără zilele anului descărcate, «Zile program» este refuzat, pe client și pe server.
- Tabel nou `AVACONT_COMUN.ZileLibere` (`sql/AVACONT/IntroducereDate/TransportCadre/SC01_12_01_zile_libere_comun.sql`).
- Descărcare cu butonul «Descarcă zile libere» din «Nomenclatoare» (același serviciu ca AdeChit).
- Rute noi: `GET /calendar`, `POST /zile-libere/descarca`; `GET /luna` și salvarea întorc și `calendar`. Fișa de pontaj folosește același maxim.

## Fila «Zile lucrătoare» din «Nomenclatoare» (completare, tot 11.12.2026)
- `NavetaZileView`: anul ferestrei grupat pe lună; cifrele lunii pe antetul grupului, câte un rând pe zi liberă (dată, ziua, denumire), totaluri în subsol; reîncărcată după «Descarcă zile libere». (Prima formă, un rând pe lună cu zilele libere ca text, corectată după proba operatorului.)
- Rută nouă `GET /zile-libere`. An nedescărcat: avertisment, sărbătorile și zilele lucrătoare rămân goale.

## «Persoană nouă»
- Casetele pe o singură linie, fără aer vertical (textul nu se vedea); fereastra de la 600 la 300 px.
- CNP existent în unitate: mesaj la a 13-a cifră și la salvare.

## Stare
Build 0/0 (în folder separat, aplicația rula), nerulat. SQL nerulat, server nepublicat. Ajutor: [0000-259](SLICE-0000-259-ajutor-pontaj-in-tabel.md).
