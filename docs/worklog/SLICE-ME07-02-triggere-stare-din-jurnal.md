SLICE-ME07-02 - pagina «Triggere»: starea din jurnal, citirea reala separat

## De ce

Deschiderea paginii «Triggere» (KBotAdmin) dura enorm. `triggers-state` comparase, pentru FIECARE baza (unitati + AVACONT_COMUN),
triggerele generate cu cele instalate: 3 interogari pe `information_schema` (COLUMNS, KEY_COLUMN_USAGE, KEY_COLUMN_USAGE x
REFERENTIAL_CONSTRAINTS), citirea corpului fiecarui trigger din `information_schema.TRIGGERS` (lent) si generarea in Python a
textului tuturor triggerelor (inclusiv parcurgerea grafului de chei straine), toate in serie. Cauza vine din citirea codului; nu s-a masurat.

Decizia Adelinei: triggerele nu se ating de mana, doar prin aplicatie, deci jurnalul (`JRN_TriggerDbs`, `JRN_Triggers`) e de incredere.
Citirea triggerelor reale se face doar separat, sau cand o aplicare a dat erori.

## Ce s-a schimbat

- `triggers-state` (server): pe fiecare baza citeste doar `JRN_TriggerDbs` (revizia adusa) si `COUNT(*)` din `JRN_Triggers`;
  "la zi" = revizia bazei >= ultima revizie si exista triggere inregistrate. Nu mai citeste `information_schema` pe baze. Ramane
  o singura generare, pe AVACONT_SURSA, pentru a vedea daca schema de referinta s-a schimbat (notarea reviziilor).
- `triggers-check --db D|ALL` (verb nou, server): comparatia reala (generate vs instalate), cu progres `LINE`; ce facea inainte starea.
- Dtos: `TriggerDbState.UpToDate` vine de la server (nu mai e calculat), `Checked` nou; `TriggersCheckResult` nou.
- Pagina: buton nou «Verifica» (baza aleasa sau toate); coloanele lipsa/in urma/in plus/excluse se completeaza numai dupa verificare;
  starea spune «la zi (dupa jurnal)» sau «la zi (verificat)»; dupa un «Aplica» cu erori, pagina verifica singura bazele cu erori.

## Fisiere

`PYTHON/routes/admin_cli/journal_page.py`, `KBotAdmin/Server/Dtos.vb`, `KBotAdmin/Views/TriggersView.vb`,
`KBotAdmin/Views/TriggersView.Designer.vb`.

## Teste

KBotAdmin: build 0 avertismente, 0 erori. Python: `py_compile` curat. Nicio rulare, nicio proba pe server.

## Nevalidat / amanat

- Pagina nevazuta; serverul nepublicat (publica operatorul, de mana). Timpul real al noii deschideri nemasurat.
- Starea din jurnal nu vede un trigger sters sau schimbat in afara aplicatiei (acceptat de operator); «Verifica» il vede.
- KBotAdmin nu are ajutor integrat (ajutorul din `HelpContent/` este al K-BOT); nu s-a atins.
