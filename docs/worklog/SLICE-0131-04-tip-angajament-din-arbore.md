# SLICE-0131-04 - tipul angajamentului din arbore

## Ce s-a schimbat si de ce
Tipul se putea schimba numai prin salvarea unei revizii DDF. Acum: clic dreapta pe un angajament din arborele principal
(selectează, ca înainte) deschide lista tipurilor cu cel curent bifat; alegerea se salvează pe loc, fără mesaj la succes.
Directorul nu are meniul; rolurile restrânse citesc lista, dar serverul le refuză scrierea.

## Fisiere
- `PYTHON/routes/forexe/tipuri_angajament.py` (POST /api/forexe/ddf/tipuri-angajament)
- `src/KBot.Api/IDdfTipApi.vb`, `ApiClient.TipAngajament.vb`
- `src/KBot.App/KBotForm/Navigation/KbotForm.TipAngajament.vb` (nou), `KbotForm.Tree.vb`, `KBot.App.vbproj`

## Teste
`py_compile` curat, `dotnet build src/KBot.App` 0 erori / 0 avertismente. Neprobat, nevăzut pe ecran.
