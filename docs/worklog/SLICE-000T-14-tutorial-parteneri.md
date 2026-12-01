# SLICE-000T-14 — Tutorialul «Parteneri» refacut pentru ribbon si fereastra popup (28.11.2026)

## Ce s-a schimbat si de ce
`tutorials/parteneri.md` pornea din butonul MENIU si cerea `btnAdauga`, `btnSalveaza`, `chkFaraActivitate`, care nu mai exista; dupa
[0093-06](SLICE-0093-06-parteneri-fereastra-popup.md) fereastra e popup.

- Tutorialul porneste din `AvacontMain`: fila «Configurari», butonul «Parteneri», apoi pasii din fereastra; «Adaugare» si «Salvare» arata
  butoanele din ribbon (numai chenarul).
- Pasi noi: meniul capului listei, soldurile initiale. Codurile de angajament: tasta Insert (ce face codul), nu «+».
- Ultimul pas nu mai apasa «Salvare» cu paza (`guard`), fiindca butonul din ribbon nu o poate avea: e un pas de citit, cu «Gata».
- `AvacontMain.HandleModalRibbonClick` ridica semnalul `ribbon:<cheie>` si pentru butoanele unei ferestre modale (inainte nu ajungea la tutorial).
- `ParteneriForm` e gazda de tutorial (`ParteneriForm.Tutorial.vb`, cu intrarea lui in `.vbproj`).

## Fisiere
`HelpContent/tutorials/parteneri.md`, `HelpContent/README.md`, `AvacontMain.Modal.vb`, `AvacontMain.Tutorial.vb`,
`ParteneriForm.Tutorial.vb` (nou), `KBot.App.vbproj`.

## Teste / verificare
Compilare KBot.App intr-un dosar de iesire separat (K-BOT pornit din Visual Studio tinea fisierele): 0 erori, 0 avertismente afisate.
`Check-Help.ps1`: 399 erori in tot ajutorul (403 inainte; cele 4 ale tutorialului au disparut), niciuna despre `tutorials\parteneri.md`;
avertismentul despre `ParteneriForm` a disparut. Fara rulare.

## Neverificat / amanat
- Tutorialul nu a fost parcurs pe ecran: locul chenarului si al balonului peste fereastra popup, trecerea intre fereastra si ribbon.
- Ajutorul scris (`parteneri.md`) si turul `tur-parteneri` spun inca «+» pentru randul nou de cod de angajament / sold; codul foloseste Insert,
  respectiv randul gol. Neschimbate (in afara acestei felii).
