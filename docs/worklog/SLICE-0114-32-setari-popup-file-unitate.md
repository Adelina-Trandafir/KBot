# SLICE-0114-32 - Setari: fereastra popup, file in pagini, Unitate refacuta, Access scos (05.12.2026)

Slice choice (operator, 05.12.2026): `0114-mm`, the first free number = 0114-32 (0114-31 was the last one taken).

## What changed and why
Operator request, six items on the settings window («Setari»):

1. **Popup window.** `SetariForm` was a page of the work area; it is now a `KBotModalForm` (like «Operatii contabile»): ClientSize / MinimumSize 1900 x 1000 (the size of `OperatiiSabloaneForm`), opened by the new `KbotForm.DeschideSetari(pageKey)` through `ShowModalAsync`. Registered in the macheta registry as «modal, not in the history» (`Nothing, False`). While it is open the right end of the ribbon works («Inchide» closes it, as its X does). `SetariForm.ShowFor` is gone; `ShowPage(key)` before the window is shown stores the page it opens on. The help capture (`NavigateForCapture`, `setari:<page>`) opens it with `BeginInvoke` (a modal window would hold the method until it closes).
2. **Unitate** (`SetariUnitateView`, rewritten):
   - a horizontal nav list with two tabs: «Date unitate» and «Semnare DDF» (the page `SetariSemnareDdfView`, embedded);
   - on «Date unitate» the splitter is horizontal: the data of the unit on top, the accounts grid **under** it;
   - «Preia de la ANAF» and «Salveaza» are buttons of the ribbon's right group (new `ISetariRibbon`; the window `SetariForm` implements `IViewRibbon` and hands it over to the page on screen). Two buttons added in `AvacontMain.Designer.vb` (`setari_unitate_anaf`, `setari_unitate_salveaza`) and their keys in `ViewGroupKeys`. «Salveaza» writes what is dirty (data, accounts, or both), data first; dimmed while nothing is dirty or something is on its way;
   - `DateUnitateForm` / `ConturiForm` (embedded only; the invoices window still opens them as dialogs, unchanged): bottom bands hidden; new `Friend` members `IsDirty`, `IsWorking`, `StateChanged`, `SaveAsync`, `TakeFromAnafAsync`. `ConturiForm` embedded: no «Cont nou», no «Salveaza», the delete column hidden, a «+» in the grid footer (`FooterRightIcon`, the pattern of `JurnaleForm`), an existing account cannot be emptied (CellValidating refuses), Esc twice removes a new row.
3. **FOREXE** (`SetariForexeView`): horizontal nav list with five tabs: Starea (state + remembered certificate), Browser («Browserul» options + the page «Pagina FOREXE», `SetariPaginaView`, under them, only with the advanced options), Internet («Viteza internetului...»), Avansat («Proba si reincarcare» with its header text and hint + «Istoric (avansat)»), Foldere. Each tab has its own panel in the designer; the old single scrolling `tlyBody` is gone.
4. **Access**: `SetariAccessView` (+ Designer) deleted, its nav item, key and the `AccessFeature` visibility rule removed from `SetariForm`.
5. **Finantare.Org**: fifth tab of the horizontal nav list of «Aplicatie», after «AVACONT» (`SetariFinantareView`, built at the first click on the tab).
6. **Autentificare**: second tab of «Informatii» (`SetariInfoView` got a nav list, the old body moved into `pnlInfo`; `SetariAutentificareView` embedded).

The left list of the window is now: Informatii, Aplicatie, Unitate, FOREXE, Descarcari multiple (when the server allows it), Extrase, Tema, Cai fisiere. `AdvancedPageKeys` lost `pagina`.

New helper `SetariChild.Embed` (puts a page inside another, themes it, relays its status line and busy flag) and `ISetariRibbon`.

## Assumptions to confirm
- «adaugam si pagina de Semnare DDF» was read as: «Semnare DDF» becomes a second tab of «Unitate» (and leaves the left list). The tab bar of «Unitate» has «Date unitate» and «Semnare DDF».
- «Foldere» (FOREXE tab) is the «Foldere» group that was already on the FOREXE page, not the page «Cai fisiere».
- «Pagina FOREXE» inside «Browser» shows only with the advanced options (it was an advanced page before).
- Height of the window: 1000 (as «Operatii contabile»); you named the width only. `FitModal` cuts it down on a small screen.
- «Salveaza» of «Unitate» is one button for both the data and the accounts.
- The old left-list pages `autentificare`, `pagina`, `semnareddf`, `finantare` no longer exist as `setari:<page>` targets: help `goto:` / `open:` were moved to the page that now holds them (`info`, `forexe`, `unitate`).

## Files touched
`src/KBot.App/Setari/SetariForm.vb` + `.Designer.vb`, `SetariChild.vb` (new), `ISetariRibbon.vb` (new), `Views/SetariInfoView.vb` + `.Designer.vb`, `SetariAplicatieView.vb` + `.Designer.vb`, `SetariUnitateView.vb` + `.Designer.vb`, `SetariForexeView.vb` + `.Designer.vb`, `SetariAccessView.vb` + `.Designer.vb` (deleted); `src/KBot.App/EFactura/Forms/DateUnitateForm.vb`, `ConturiForm.vb`; `src/KBot.App/Avacont/AvacontMain.vb` + `.Designer.vb`; `src/KBot.App/KBotForm/KbotForm.Chrome.vb`, `Documents/KbotForm.Machete.vb`, `Help/KbotForm.HelpCapture.vb`.
Help (tag `0114-32`): `contabil/setari.md`, `contabil/autentificare.md`, `contabil/ddf/semnare.md`, `contabil/ddf/trimitere.md`, `contabil/fereastra.md`, `contabil/forexe/{browser,conectare,descarcare}.md`, `contabil/efactura/{conturi,index}.md`, `avansat/{pagina,index}.md`, `tours/tur-setari.md`, `tours/tur-avansat.md`, `README.md` (goto list).

## Test results
`dotnet build src/KBot.App/KBot.App.vbproj` (output to a scratch folder): 0 warnings, 0 errors. `Check-Help.ps1 -Coverage`: still the 399 old errors (unknown old slice numbers) and the old coverage gaps; nothing new about the files above. No tests written or run (operator rule).

## Unverified / deferred
- **Nothing was seen on screen.** The popup (size, centring, ribbon right end), the five tabs of FOREXE, the tab bars of Informatii / Aplicatie / Unitate, the splitter proportions of «Date unitate» (date on top 360, accounts under it, minimum 300 / 140), the «+» of the accounts grid, the ribbon buttons appearing and dimming, DPI and theme.
- The embedded pages were not run: `SetariPaginaView` under the browser options (its grid gets whatever height is left; with a short window it may be tight), `SetariFinantareView` and `SetariSemnareDdfView` inside a tab.
- The text of `lblFoldereHint` in the FOREXE tab «Foldere» («Caile se schimba din pagina «Aplicatie», sectiunea «Foldere»») is old and probably stale (the folders are on «Cai fisiere»); not changed.
- Help: no `0000-NN` row recorded (the number is the operator's). Captures to redo (their `redo:` is set to 05.12.2026 18:00): `setari`, `setari-autentificare`, `avansat-pagina`, `conturi-unitate`, `date-unitate`. The tour `tur-setari` / `tur-avansat` steps for the moved pages were pointed at the tab bars (`SetariInfoView.navPagini`, `SetariForexeView.navPagini`) and not run.
- Not committed (operator rule: no git writes).
