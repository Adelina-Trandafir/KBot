# SLICE-0093-06 — «Parteneri» ca fereastra popup, cu butoanele in ribbon (28.11.2026)

## Ce s-a schimbat si de ce
Cererea operatorului: «Parteneri» nu mai e pagina a ferestrei principale, ci fereastra modala (`KBotModalForm`), cam de marimea ferestrei
«Operatii contabile», cu butoanele pastrate in ribbon.

- `ParteneriForm` mosteneste `KBotModalForm`; 1900 x 1000 / minim 1650 x 960 px la 144 dpi (ca `OperatiiSabloaneForm`), `Padding 3`, centrata.
- `DeschidePartenerii` o deschide cu `ShowModalAsync`; tipul de macheta ramane inregistrat, dar nu mai intra in istoric.
- `AvacontMain`: grupul formularului («Preia date din Access», sincronizarea ANAF) apare cat fereastra e cea de deasupra, iar clicurile lui sunt
  trimise din `HandleModalRibbonClick`; `AnafModeChanged` se asculta in `BeginModal` / `EndModal`. Au disparut ramurile de pagina ale ferestrei.
- Turul ghidat / capturile: `menu:parteneri` deschide fereastra amanat (`BeginInvoke`), altfel navigarea ar ramane blocata pana la inchidere.

## Fisiere
`ParteneriForm.Designer.vb`, `ParteneriForm.vb`, `KbotForm.Nomenclatoare.vb`, `KbotForm.Machete.vb`, `KbotForm.HelpCapture.vb`,
`AvacontMain.vb`, `AvacontMain.Modal.vb` (fisier din felia 0113-02, inca neinregistrat in Git).

## Teste / verificare
`dotnet build src\KBot.App\KBot.App.vbproj -c Debug`: 0 erori; cele 24 de avertismente afisate sunt reincercari de copiere (fisiere tinute de
K-BOT pornit din Visual Studio). Fara teste si fara rulare.

## Neverificat / amanat
- Nimic vazut pe ecran: marimea, butoanele din ribbon, schimbul celor doua butoane ANAF, intrebarea de salvare la «Inchide».
- Turul «Parteneri» peste fereastra modala (balonul si chenarul) si captura de ajutor cu unealta de capturi (fereastra modala poate bloca unealta).
