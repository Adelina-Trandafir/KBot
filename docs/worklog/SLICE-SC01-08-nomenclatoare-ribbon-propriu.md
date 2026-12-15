# SLICE-SC01-08 — Transport cadre: fereastra «Nomenclatoare» cu ribbon propriu

## Ce s-a schimbat și de ce
Cererea operatorului, 11.12.2026: când se deschide fereastra de nomenclatoare, ea are propriul ribbon în dreapta, cu «Descarcă nomenclatoare» și «Ieșire».
- `NavetaNomenclatoareForm` implementează `IViewRibbon` (grup «Nomenclatoare», un buton: `naveta_nomenclatoare_descarca`).
- Se deschide prin `AvacontMain.ShowModalAsync` (nu `ShowDialog` simplu), deci capătul din dreapta al ribbon-ului o urmează, ca la celelalte ferestre modale. «Ieșire» este butonul «Închide» existent al oricărei ferestre modale.
- Butonul e făcut în designerul lui `AvacontMain`, ca celelalte din grup.

## Fișiere
- `src/KBot.App/Avacont/IntroducereDate/TransportCadre/Views/NavetaNomenclatoareForm.vb`
- `src/KBot.App/Avacont/IntroducereDate/TransportCadre/NavetaCadreForm.Ribbon.vb`
- `src/KBot.App/Avacont/AvacontMain.vb`, `AvacontMain.Designer.vb`
- ajutor: [0000-255](SLICE-0000-255-ajutor-nomenclatoare-ribbon-propriu.md)

## Teste
`KBot.App` compilat într-un dosar temporar: 0 erori, 0 avertismente. Aplicația nu a fost pornită.

## Neverificat / amânat
- «Descarcă nomenclatoare» a rămas estompat în SC01-08, fiindcă descărcarea nu exista în cod; este legată în [SC01-09](SLICE-SC01-09-descarcare-nomenclatoare.md).
- Aspectul și comportamentul (ribbon-ul care urmează fereastra, revenirea la «Transport cadre» la închidere): neprobat.
