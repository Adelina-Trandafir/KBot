# SLICE-0131-03 - tipul angajamentului: client

## Ce s-a schimbat si de ce
Antetul editorului DDF are lista «Tip» (lângă «Obiectul documentului»): «Furnizor» + tipurile de pe server. Este activă și la
o revizie nouă cu antetul blocat, pentru că tipul este al angajamentului. Fereastra de informații interne arată «Tip angajament»
în loc de «Salarii». În program nu exista o bifă «Salarii» pe ecran; a fost scos doar câmpul transportat.

## Fisiere
- Domain: `TipAngajament.vb` (nou), `DdfDraft.vb`, `DdfSending.vb`, `DdfInfo.vb`, `AngajamentTreeInfo.vb`
- Api: `IDdfTipApi.vb`, `ApiClient.TipAngajament.vb` (noi), `ApiClient.vb`, `DdfEditContract.vb`, `UpsertAngajamenteRequest.vb`
- App: `DDF_EDIT/DdfEditForm(.Designer).vb`, `DDF_EDIT/DdfEditReauth.vb`, `KBotForm/Documents/KbotForm.Ddf.vb`,
  `KBotForm/Views/InternalInfoForm.vb`

## Teste
`dotnet build src/KBot.App` 0 erori, 0 avertismente. Neprobat, nevăzut pe ecran. `FileVersion` neridicat.

## Rămas
Tipul se poate schimba numai prin salvarea unei revizii din editorul DDF (o revizie deja trimisă nu se mai salvează).
Ce face fiecare tip (recepții, ordonanțări, OP-uri) nu este făcut.
