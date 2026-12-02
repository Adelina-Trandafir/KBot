# SLICE-VC26-02 — Selecția din Catalog rapoarte VERCON actualizează editorul

02.12.2026. Continuă [VC26-01](SLICE-VC26-01-catalog-rapoarte-vercon.md).

Panoul din dreapta se actualiza la încărcarea catalogului. Pentru clicurile următoare, catalogul asculta `SelectedNodesChanged`, pe care arborele nu îl emite la clic în modul de selecție simplă.

Catalogul folosește `NodeMouseUp` pentru selecția cu mouse-ul și `ClickOnKeyNavigation` pentru a trece prin același flux la navigarea cu tastatura. Înainte de afișarea altui nod, se aplică validarea existentă a editărilor din panou. Dacă validarea eșuează, selecția revine pe nodul editat.

Fișierele ferestrei sunt `KBotAdmin/Views/VerconSfpView.vb` și `KBotAdmin/Views/VerconSfpView.Designer.vb`. Compilarea, testele și proba pe ecran sunt neefectuate.
