# SLICE-AV04-04 - «Sabloane salarii»: legatura retinere - virament in tabele

30.11.2026. Slice dat de operator.

## Ce s-a cerut

1. «Retineri»: coloana inainte de stergere, lista fara tastare, cu operatia de plata asociata, care se poate schimba.
2. «Viramente»: aceeasi coloana, cu retinerea pe care o plateste viramentul.
3. Decizie: o retinere = un virament. Arborele mai ingust si coloanele in procente (si in pagina «Salarii»): aspect, nenotate.

## Ce face acum

- Legatura ramane stocata numai pe virament (`IDLVA`); ambele coloane doar o arata. Nimic schimbat pe server sau in baza.
- «Retineri»: alegerea muta legatura; randul de stare numeste viramentul / retinerea ramase fara.
- «Viramente»: o retinere platita de alt virament e refuzata cu mesaj care il numeste.
- Articolele cu mai multe viramente pe o retinere le arata pe toate; nu se schimba nimic fara alegerea operatorului.
- O retinere noua scoasa cu Esc dezleaga viramentele alese pentru ea si le numeste.
- Grila (`KBot.Controls`): `KBotDataColumn.ComboSelectOnly` - doar din lista, clic oriunde deschide lista.

## Fisiere

- `src/KBot.Controls/DataView/`: `KBotDataColumn.vb`, `KBotDataView.Editing.vb`, `KBotDataView.Input.vb`, `KBotDataView.md`
- `src/KBot.App/Avacont/Configurari/SablonSalarii/Views/`: `SablonSalariiView.Links.vb` (nou), `SablonSalariiView.vb`, `.Designer.vb`; `KBot.App.vbproj`
- Aspect: `SalariiPage.Designer.vb`, `SalariiPage.Operatii.vb`, `SalariiDocumentForm.Designer.vb` (latimi in procente)
- Ajutor: `sabloane.md` (0000-199)

## Rezultate

`dotnet build src/KBot.App/KBot.App.vbproj -c Debug -o <folder temporar>`: 0 avertismente, 0 erori.

## Neverificat / lasat

- Nerulat, nevazut pe ecran.
- Serverul nu verifica regula «un singur virament pe retinere»; o tine fereastra.
- In «Retineri», Esc de doua ori pe rand nu anuleaza un virament deja ales (legatura tine de virament).
