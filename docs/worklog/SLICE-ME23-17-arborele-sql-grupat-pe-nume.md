# SLICE-ME23-17 - KBotAdmin: arborele SQL grupat pe numele fisierelor

17.12.2026. Cerere: in arborele paginii cu SQL-ul aplicatiilor, grupare dupa «_» ca la tabele, ramurile cu SQL cu bold, partile de interogare italic
si la urma, arbore cu 25% mai ingust.

## Ce s-a facut

- Sub fiecare aplicatie fisierele sunt grupate pe bucatile din nume (`primite`, `primite_ke`, `primite_ke_propuneri` -> `primite` / `ke` /
  `propuneri`), fara `.py`. Un nivel fara fisier propriu si cu un singur copil se lipeste de el (`facturi_store` ramane un rand).
- Un fisier care are si fisiere sub el: intai subfisierele, apoi functiile lui, apoi functiile care au doar parti de interogare.
- Un clic pe un fisier il deschide (dublu clic il lasa deschis; se inchide din sageata) si pune in editor tot SQL-ul lui, doar de citit (fara
  «Rulează» / «Verifică SQL»): fiecare interogare o data, cu functia si linia, partile de interogare la urma. O interogare se ruleaza din randul ei.
- Bold: fisierele cu cel putin o interogare reala si interogarile SELECT / INSERT / UPDATE / DELETE (si WITH). Italic, la urma: partile de
  interogare (`kind = fragment`). Restul (apeluri fara SQL propriu, tranzactii, SHOW, SET...) scris normal.
- Doua fisiere cu acelasi nume in aceeasi aplicatie raman separate, cu folderul in paranteza (`routes (dispozitii)`).
- Arborele: `SplitterDistance` 300 -> 225.

Cod: `KBotAdmin/Views/ApplicationSqlView.Tree.vb` (nou, `FillTree` mutat aici). KBotAdmin FileVersion 1.2.0.35.

## Verificare

- Build 0 erori.
- Proba pe copia locala (`KBotAdminLocal.exe --probe --tree`): toate cele 3156 de pozitii au un rand; e-Factura > primite > ke > propuneri
  verificat in jurnal si in poza.
- Proba apeleaza codul clicului pe `primite_ke` (editor plin, doar de citit), apoi pe o interogare (editor din nou activ).
- Clicul cu mouse-ul si cautarea in arbore nu au fost incercate de proba.
- **Nepublicat.**
