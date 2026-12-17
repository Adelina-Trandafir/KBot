# SLICE-0027-05 — arbore: nodul găsit își arată și frunzele care nu se potrivesc

Cererea operatorului, 16.12.2026: opțiune în `AdvancedTreeControl` ca, la căutare, un nod găsit să-și afișeze frunzele chiar dacă ele nu respectă criteriul. Doar frunzele.

## Ce s-a schimbat și de ce

- Proprietate nouă `SearchShowAllLeaves` (categoria «K-BOT: Search», implicit `False`).
- Pornită: copiii **direcți** fără copii ai unui nod găsit trec de filtrul de căutare. Ramurile de sub nodul găsit rămân ascunse dacă nu au ele o potrivire; un nod «lazy» încă neîncărcat și rândul de încărcare nu se adaugă.
- Se aplică și la reconstruirea filtrului după ce se schimbă rândurile sub o căutare activă, și imediat la schimbarea proprietății.
- Filtrele de coloană se aplică în continuare și acestor frunze. `SearchFinished` primește, ca înainte, doar potrivirile; `IsShownBySearch` este `True` și pentru frunzele adăugate.
- Niciun arbore din aplicație nu pornește opțiunea, deci pe ecran nu se schimbă nimic: fără ajutor.
- `KBot.Controls` FileVersion 1.86.22.0.

## Fișiere atinse

- `src/KBot.Controls/Tree/AdvancedTreeControl.Properties.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.Search.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.vb`
- `src/KBot.Controls/Tree/AdvancedTreeControl.md`
- `src/KBot.Controls/KBot.Controls.vbproj`

## Rezultatele probelor

Doar compilare (fără teste, după regula operatorului): `KBot.Controls` — 0 erori, 0 avertismente.

## Rămase neverificate

- Nimic rulat și nimic văzut pe ecran.
