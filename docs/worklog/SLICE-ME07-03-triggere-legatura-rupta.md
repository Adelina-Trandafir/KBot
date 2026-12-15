SLICE-ME07-03 - pagina «Triggere»: legatura rupta nu mai opreste serverul

## Ce s-a schimbat si de ce

Pe 14.12.2026 netul a cazut in timpul lui «Aplica pe toate bazele» (28 de baze). Jurnalul de pe PC s-a oprit la baza 6, serverul
a mers mai departe, iar AVACONT_COMUN a ramas neaplicata (dedus: scriptul s-a oprit la prima linie pe care nu a mai putut-o trimite).

- Server: scrierea pe stdout nu mai poate opri o comanda. La prima scriere esuata, stdout si stderr merg in gol si lucrul continua
  (`write_out`, admin_common.py); o folosesc liniile de progres din «Triggere» si raspunsul final al oricarei comenzi.
  `JRN_Operations.ErrorText` noteaza ca legatura s-a rupt si comanda a rulat pana la capat.
- Server: o singura rulare «Aplica» / «Scoate» odata (`GET_LOCK('kbot_triggers')`); a doua primeste un refuz citibil.
- KBotAdmin: legatura cazuta dupa prima linie de progres da `AdminLinkLostException`; pagina «Triggere» spune ca serverul
  continua si ca se apasa «Reincarca» dupa ce revine netul, fara sa mai incerce singura reincarcarea.

## Fisiere

- `PYTHON/routes/admin_cli/admin_common.py`, `admin_cli.py`, `journal_page.py`
- `KBotAdmin/Server/AdminClient.vb`, `KBotAdmin/Views/TriggersView.vb`, `KBotAdmin/KBotAdmin.vbproj` (FileVersion 1.2.0.33)

## Teste

KBotAdmin: build 0 erori, 0 avertismente. Python: `py_compile` curat. Fara teste rulate.

## Neverificat

- Fisierele de server nu sunt publicate; KBotAdmin nu a fost pornit.
- Caderea netului nu a fost refacuta: nu e dovedit ca serverul nu opreste procesul pe alta cale decat scrierea esuata.
- Daca procesul de pe server e omorat (memorie, semnal) cu legatura buna, KBotAdmin poate spune tot «legatura s-a rupt».
- «Aplicare cont» din «Cereri» (`request-approve`) are aceeasi slabiciune la liniile de progres; nu a fost schimbata.
- Ajutor: nimic de actualizat (KBotAdmin nu apare in ajutorul K-BOT).
