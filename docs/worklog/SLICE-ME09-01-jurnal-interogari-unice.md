# SLICE-ME09-01 — KBotAdmin: jurnal pe disc pentru «Interogări unice» (01.12.2026)

## Ce s-a schimbat si de ce

Pagina «Interogări unice» arata rezultatul unei rulari doar in panou, iar «Citește din nou» il stergea; registrul de pe server
(`Interogari_Unice`) tine doar rularile reusite. O rulare oprita cu `Duplicate entry '...'` nu lasa nicio urma. Acum tot ce apare
in panou se scrie si in `<AppDir>\Logs\interogari_unice.log` (cu ora): titlul rularii, fiecare linie primita de la server,
starea de la sfarsit; daca rularea se opreste inainte de raspuns, o linie care trimite la `harness_errors.log`.

## Fisiere atinse

`KBotAdmin/Logging/OnceLog.vb` (nou, ca `RunLog`), `KBotAdmin/Views/OnceQueryView.vb` (`Stream`).

## Verificare

`dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 avertismente, 0 erori. Nerulat, nevazut pe ecran. Fara ajutor (KBotAdmin e privat).

## Ramas

Jurnalul creste fara limita (ca `publicare.log`); «Jurnale» nu il goleste inca.
