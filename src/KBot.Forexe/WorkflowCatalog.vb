Option Strict On
Imports System.Collections.Generic
Imports System.IO
Imports KBot.Common   ' KBotPaths — singurul rezolvator de căi (decizia D-O).

Namespace KBot.Forexe

    ' Catalog al workflow-urilor cunoscute + rezolvarea căii lor pe disc.
    ' .wfl-urile sunt copiate lângă executabil în folderul "Workflows" — folder pe care
    ' operatorul îl poate muta din `settings.json` (decizia D-O). Calea se rezolvă
    ' EXCLUSIV prin `ResolvePath`, deci prin `KBotPaths`.
    Public NotInheritable Class WorkflowCatalog

        Private Sub New()
        End Sub

        ' VERIFICAT: fișierul .wfl real din Workflows\ (copiat în output la publish,
        ' vezi publish-debug.ps1 §5). Workflow-ul scrie rezultatul tabelar în variabila
        ' "ListaAngajamente" (ScrapeTable saveTo), paginat cu a[rel='next'].
        Public Const ListaAngajamenteFile As String = "adlop - Lista Angajamente Curente.wfl"

        ' Workflow-ul de conectare. A fost compus de mână în DOUĂ locuri (ForexeController
        ' și ForexeConnectTest) până pe 26.08.2026; acum e o constantă, ca toate celelalte,
        ' iar calea se rezolvă prin `ResolvePath` — deci prin KBotPaths, ca orice altă cale.
        Public Const ConectareFile As String = "adlop - Conectare.wfl"

        ' Slice ORG0-01: logs into finantare.org and downloads the F1103 XML of the last budget version of a sector.
        Public Const FinantareBugetFile As String = "finantare - Buget.wfl"

        ' Slice AV25-01: the same login and table, but downloads the Excel files (whole budget + influences) of every version
        ' not on disk, with the «Motiv» (the document number of a rectification).
        Public Const FinantareBugetExcelFile As String = "finantare - Buget Excel.wfl"

        ' Numele variabilei tabelare produse de .wfl (ScrapeTable saveTo). Cheie în
        ' JobResult.Tables după RunJobAsync.
        Public Const ListaAngajamenteTable As String = "ListaAngajamente"

        ' VERIFICAT pe fișierele reale (felia 0034): fluxul „prelucrare completă" al unui
        ' angajament. Perechea înainte/înapoi din Access FX_Angajament_InfoComplete:
        ' fără istoric local -> varianta completă; cu istoric -> varianta REVERSE, care
        ' merge înapoi prin paginile de istoric și se oprește la {{DATA_IESIRE}}.
        Public Const PrelucrareCompletaFile As String = "adlop - Prelucrare Completa.wfl"
        Public Const PrelucrareCompletaReverseFile As String = "adlop - Prelucrare Completa Reverse.wfl"

        ' VERIFIED against the real files (slice 0060): the two PARTIAL refreshes, each one a
        ' cut of the complete flow rather than a new road through the site.
        '   * Receptii  = section 0 (header) + section 2 (receptions, with their detail).
        '   * Rezervari = section 0 + section 1 (indicators + budget) + section 4 (history),
        '                 because FX_Rezervari is written FROM FX_Istoric (server steps 3c/3d),
        '                 not from a page of its own.
        ' They exist so the footer icon of each view can refresh its own family without paying
        ' for the other sections -- the reception detail alone costs one page load per
        ' reception, and that is where the minutes go.
        Public Const ReceptiiAngajamentFile As String = "adlop - Receptii Angajament.wfl"
        Public Const RezervariAngajamentFile As String = "adlop - Rezervari Angajament.wfl"

        ' Slice 0074: opens ONE angajament in «Modificare» and stops there - the preamble of
        ' the complete flow (reset, search, the row's action menu, «Modificare»), nothing read.
        ' Run by the shell's «Browser FOREXE» view whenever a node is picked in the tree, so
        ' the operator lands on the page they would otherwise have searched for by hand.
        Public Const DeschideAngajamentFile As String = "adlop - Deschide Angajament.wfl"

        ' Slice 0097-02: opens the EMPTY «Angajament nou» form and stops there - sections 1 and 2
        ' of «Creare Angajament» (reset, Home, the link, the wait for the form), nothing filled
        ' in. Run by the shell's «Meniu › Adaugare angajamente › Creeaza angajament in FOREXE»;
        ' the operator fills the form by hand in the «Browser FOREXE» view.
        Public Const AngajamentNouFile As String = "adlop - Angajament Nou.wfl"

        ' Slice 0097-14: «Afisare informatii complete angajamente active» -> «Export XLS»: FOREXE's Excel of every active
        ' angajament, saved on disk (no table, no variable comes back). Run once after each connection; the «Sumar
        ' angajamente» view reads the file. The folder and the file name travel as variables.
        Public Const SumarAngajamenteFile As String = "adlop - Sumar Angajamente.wfl"
        Public Const VarCaleDescarcare As String = "CALE_DESCARCARE"
        Public Const VarNumeFisier As String = "NUME_FISIER"
        ''' <summary>The name the Excel is saved under (the one FOREXE's export carries).</summary>
        Public Const SumarAngajamenteFisier As String = "informatii_complete_angajamente_active.xlsx"

        ' Slice 0097-07: the flow run right after the operator SAVED that new angajament. It starts on
        ' the page the operator is on and reads only what an angajament in the state «Initial»
        ' has: header, indicators with their budget, history. No list download before it, no
        ' search for the receptions tab or the dates a not-yet-running angajament cannot have.
        Public Const PrelucrareAngajamentNouFile As String = "adlop - Prelucrare Angajament Nou.wfl"

        ' Slice 0076: the two flows run after the operator SAVED by hand in the «Browser
        ' FOREXE» view. Both start on the page the operator is on (no reset, no search, no
        ' «Modificare») and both read the history backwards like the REVERSE flow.
        '   * Receptie Editata  = the header + ONE reception (the saved one) + the history.
        '   * Rezervari Editate = the header + the history. The indicator rows come from the
        '                         page itself, kept in memory after each save.
        ' The footer icons keep their own files above: they can be pressed with the browser
        ' anywhere, so those still search and open the angajament.
        Public Const ReceptieEditataFile As String = "adlop - Receptie Editata.wfl"
        Public Const RezervariEditateFile As String = "adlop - Rezervari Editate.wfl"

        ''' <summary>Which reception «Receptie Editata» reads: its date, or <see cref="ReceptieTintaUltima"/>.</summary>
        Public Const VarReceptieTinta As String = "RECEPTIE_TINTA"
        ''' <summary>A NEW reception: the flow reads the last row of the list.</summary>
        Public Const ReceptieTintaUltima As String = "ULTIMA"

        ''' <summary>
        ''' <c>DATA_IESIRE</c> when K-BOT has NO history of the angajament yet: a pattern that
        ''' matches nothing, so the reverse read (<c>exitIfCellEquals="Timp:~:^{{DATA_IESIRE}}"</c>)
        ''' never stops early and the whole history is read. An EMPTY value would do the
        ''' opposite - «^» matches every row, so the read would stop at the first one.
        ''' </summary>
        Public Const DataIesireNiciuna As String = "(?!)"

        ' Variabilele consumate de cele două .wfl (verificate în fișiere).
        Public Const VarCodAngajament As String = "COD_ANGAJAMENT"
        Public Const VarDataIesire As String = "DATA_IESIRE"

        ''' <summary>
        ''' Slice 0097-10: where the reverse read of «Lista Angajamente Curente» stops - a regular expression
        ''' matched against the «Cod» column (<c>exitIfCellEquals="Cod:~:^\s*{{COD_IESIRE}}"</c>). Always sent;
        ''' <see cref="DataIesireNiciuna"/> (matches nothing) when K-BOT knows no angajament yet, never empty
        ''' (an empty value would match the very first row).
        ''' </summary>
        Public Const VarCodIesire As String = "COD_IESIRE"

        ''' <summary>
        ''' Slice 0097-10: variable the executor sets (to «true») next to a table whose read was CUT by FOREXE's error
        ''' page: <c>&lt;saveTo&gt;_INCOMPLET</c>. The rows before the cut are kept; this tells the caller they are
        ''' only the newest part of the list.
        ''' </summary>
        Public Const SufixIncomplet As String = "_INCOMPLET"

        ''' <summary>
        ''' The receptions the operator did NOT tick, as the workflow reads them: their dates,
        ''' comma-separated, in the site's own spelling.
        ''' </summary>
        ''' <remarks>
        ''' <para><b>Why DATES.</b> The whole pipeline already names a reception by its date: the
        ''' server matches a payload row to a stored reception with
        ''' <c>DATE(DataR) = %s AND Sters = 0</c> and takes the first candidate
        ''' (<c>step4b_receptii_prelucrare</c>), and slice 0058 named them to the operator by date
        ''' and value for the same reason. A row index would be a second, weaker identity that only
        ''' holds while the site's ordering does.</para>
        ''' <para><b>Empty means «skip nothing»</b>, and the parameter is ALWAYS sent, even empty: a
        ''' placeholder left unsubstituted would reach <c>IfVar</c> as the literal text
        ''' <c>{{RECEPTII_SARITE}}</c>, which happens to be safe here (it matches no date, so
        ''' everything is downloaded) but only by accident.</para>
        ''' </remarks>
        Public Const VarReceptiiSarite As String = "RECEPTII_SARITE"

        ''' <summary>
        ''' Slice 0108: <c>"true"</c> makes «Prelucrare Completa» (and its REVERSE twin) open the page
        ''' «Informații complete contract» to read the INITIAL credit; ALWAYS sent ("false" otherwise),
        ''' like <see cref="VarReceptiiSarite"/>. It is "true" only for an angajament whose initial
        ''' credit was never read (<c>IstoricInfo.CreditInitialCitit</c> = False): once per angajament.
        ''' The flow also checks that the page shows the state «În derulare».
        ''' </summary>
        Public Const VarCitesteCreditInitial As String = "CITESTE_CREDIT_INITIAL"

        ''' <summary>
        ''' Formatul EXACT al lui DATA_IESIRE, copiat din Access mdl_FX_Tasks_Send:
        ''' <c>Format(lastDate, "DD\/MM\/YYYY HH\:MM\:SS")</c>. Nu e o alegere estetică —
        ''' valoarea intră într-o expresie regulată (<c>exitIfCellEquals="Timp:~:^{{DATA_IESIRE}}"</c>)
        ''' comparată cu coloana «Timp» așa cum o scrie FOREXE. Invariant, nu locale.
        ''' </summary>
        Public Const DataIesireFormat As String = "dd/MM/yyyy HH:mm:ss"

        ' Tabelele (ScrapeTable saveTo) produse de cele două fluxuri de prelucrare completă.
        ' ATENȚIE: NU e un singur tabel, cum era la ListaAngajamente — sunt cinci, plus
        ' scalari citiți cu <Read saveTo>. Vezi WorkflowResultStore, care le salvează pe toate.
        Public Shared ReadOnly PrelucrareCompletaTables As String() = {
            "TabelIndicatori", "BugetIndicator", "ListaReceptii", "Detaliu", "TabelIstoric",
            "InfoCompleteContract"   ' slice 0108: only when CITESTE_CREDIT_INITIAL = true
        }

        ''' <summary>
        ''' Formatul EXACT in care site-ul scrie coloana «Data» din <c>ListaReceptii</c>:
        ''' <c>zz/ll/aaaa</c>. Verificat pe serverul care o citeste --
        ''' <c>fx_receptii_parse_ro_date</c> sparge dupa "/" si cere exact trei bucati.
        ''' Invariant, nu locale: valoarea intra intr-o expresie regulata comparata cu textul
        ''' din pagina, deci un separator schimbat de Windows ar rupe potrivirea.
        ''' </summary>
        Public Const DataReceptieFormat As String = "dd/MM/yyyy"

        ''' <summary>
        ''' The date TYPED into the «Data» field of the reception form: <c>zz.ll.aaaa</c>. The separators are
        ''' quoted literals, so no Windows date setting can change them (the unquoted «/» of
        ''' <see cref="DataReceptieFormat"/> is the culture's date separator). Only for writing into the form;
        ''' matching the list's «Data» cell keeps <see cref="DataReceptieFormat"/>.
        ''' </summary>
        Public Const DataReceptieFormularFormat As String = "dd'.'MM'.'yyyy"

        ''' <summary>
        ''' Datele de sarit, in forma in care le citeste <c>&lt;IfVar&gt;</c> din .wfl: separate
        ''' prin virgula, fara spatii. O lista goala (sau Nothing) da sirul gol, adica «nu sari
        ''' peste niciuna».
        ''' </summary>
        Public Shared Function ListaDatelorSarite(dateSarite As IEnumerable(Of Date)) As String
            If dateSarite Is Nothing Then Return String.Empty
            Dim vazute As New List(Of String)()
            For Each d As Date In dateSarite
                Dim text As String = d.ToString(DataReceptieFormat,
                                                Globalization.CultureInfo.InvariantCulture)
                If Not vazute.Contains(text) Then vazute.Add(text)
            Next
            Return String.Join(",", vazute)
        End Function

        ''' <summary>Tabelele produse de fluxul PARTIAL de receptii.</summary>
        Public Shared ReadOnly ReceptiiAngajamentTables As String() = {
            "ListaReceptii", "Detaliu"
        }

        ''' <summary>Tabelele produse de fluxul PARTIAL de rezervari.</summary>
        Public Shared ReadOnly RezervariAngajamentTables As String() = {
            "TabelIndicatori", "BugetIndicator", "TabelIstoric"
        }

        ' Slice 0081: the SENDING workflows (KBOT -> forexecab). They live in the «Creare» sub-folder
        ' of Workflows (copied there by KBot.Forexe.vbproj), hence the folder in the name.
        Public Const CreareAngajamentFile As String = "Creare\adlop - Creare Angajament.wfl"
        Public Const IncarcaRezervareFile As String = "Creare\adlop - Incarca Rezervare.wfl"
        Public Const DefinitivareAngajamentFile As String = "Creare\adlop - Definitivare Angajament.wfl"
        Public Const DerulareAngajamentFile As String = "Creare\adlop - Derulare Angajament.wfl"

        ' Their variables (checked in the files).
        Public Const VarDescriereAngajament As String = "DESCRIERE_ANGAJAMENT"
        Public Const VarDateReceptie As String = "DATE_RECEPTIE"
        Public Const VarDateModificare As String = "DATE_MODIFICARE"
        Public Const VarCapturaInfoComplete As String = "CAPTURA_INFO_COMPLETE"
        Public Const VarMotivDefinitivare As String = "MOTIV_DEFINITIVARE"
        Public Const VarMotivDerulare As String = "MOTIV_DERULARE"
        ''' <summary>What «Creare Angajament» reads last: the new angajament's code.</summary>
        Public Const VarCodAngajamentFinal As String = "CodAng_Final"
        ''' <summary>Per-row prefix of the angajament header text «Creare Angajament» reads after each save.</summary>
        Public Const VarCodAngajamentRandPrefix As String = "CodAng_"
        ''' <summary>Per-row prefix of the row code «Incarca Rezervare» reads for a NEW row.</summary>
        Public Const VarCodIndicatorRandPrefix As String = "CodIndicator_"
        ''' <summary>The indicator table «Creare Angajament» scrapes at its end.</summary>
        Public Const TabelIndicatori As String = "TabelIndicatori"

        ' Slices KE05 / KE07: the reception workflows (plan docs/KE_PLAN.md), next to the sending ones.
        Public Const ReceptieNouaFile As String = "Creare\adlop - Receptie Noua.wfl"
        Public Const ReceptieModificataFile As String = "Creare\adlop - Receptie Modificata.wfl"

        ' Their variables (checked in the files). DATE_RECEPTIE (VarDateReceptie) holds the indicator rows as a JSON array.
        Public Const VarTipReceptie As String = "TIP_RECEPTIE"
        Public Const VarDataReceptie As String = "DATA_RECEPTIE"
        Public Const VarDescriereReceptie As String = "DESCRIERE_RECEPTIE"
        Public Const VarDataTinta As String = "DATA_TINTA"
        Public Const VarSumaTinta As String = "SUMA_TINTA"
        Public Const VarMarcajRegex As String = "MARCAJ_REGEX"
        Public Const VarMarcajNou As String = "MARCAJ_NOU"

        ''' <summary>What the reception workflows read at their end: the text of the site's success element, empty when it did not show up.</summary>
        Public Const VarMesajSalvare As String = "MesajSalvare"

        ''' <summary>
        ''' What the reception workflows read when the site answers the save with its red error box
        ''' (<c>.alert.alert-error strong</c>, e.g. «CAB-0031 - Datele introduse nu sunt valide»): the reception was NOT saved.
        ''' Empty when the site showed no error.
        ''' </summary>
        Public Const VarMesajEroare As String = "MesajEroare"

        ''' <summary>«1» when «Receptie Modificata» found the row, changed it and clicked save; «0» when no row matched (nothing was saved).</summary>
        Public Const VarGasita As String = "GASITA"

        ''' <summary>Calea absolută a unui .wfl din folderul Workflows de lângă executabil.</summary>
        Public Shared Function ResolvePath(fileName As String) As String
            Return Path.Combine(KBotPaths.FolderWorkflows, fileName)
        End Function

    End Class
End Namespace
