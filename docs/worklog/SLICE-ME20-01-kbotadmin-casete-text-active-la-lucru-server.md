# SLICE-ME20-01 — KBotAdmin: casetele de text raman active cat lucreaza serverul (02.12.2026)

## Ce s-a schimbat si de ce

ME01-47 dezactiva doua containere (`ribbon`, `tlyMain`) cat lucreaza serverul; un container dezactivat dezactiveaza si
casetele de text din el, deci operatorul nu mai putea selecta/copia textul. Acum `MainForm.ApplyServerWork` parcurge
arborele: un control care contine o caseta de text (la orice adancime) ramane activ si se viziteaza copiii lui; un control
fara nicio caseta inauntru se dezactiveaza intreg. Casete = `TextBoxBase` (TextBox/RichTextBox), `KBotTextBox`,
`KBotTextField`, `KBotRichTextEditor`. Combo-urile raman dezactivate. Se retin doar controalele pe care le-a dezactivat
blocarea; la sfarsit doar ele se reactiveaza (ce dezactivase deja o pagina ramane dezactivat). Focusul, bara de titlu si
bara de stare raman ca in ME01-47.

## Fisiere atinse

`KBotAdmin/MainForm.ServerWork.vb`.

## Verificare

`dotnet build KBotAdmin/KBotAdmin.vbproj`: 0 avertismente, 0 erori. Nerulat, nevazut pe ecran. Fara ajutor (KBotAdmin e privat).

## Ramas

- O pagina creata in timpul lucrului (dupa ce blocarea a parcurs arborele) nu este dezactivata; la ME01-47 era, prin container.
  Paginile se creeaza la navigare, care e blocata cat lucreaza serverul.
