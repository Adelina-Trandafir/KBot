Option Strict On
Imports System.Collections.Generic
Imports KBot.Common
Imports KBot.Domain

Namespace KBot.Forexe

    ' Construiește JobRequest-uri din SessionContext (înlocuiește clsJobTask/AddVariable
    ' din VBA — în arhitectura nouă "task"-ul este JobRequest, iar variabilele merg în
    ' JobRequest.Parameters). Atributul receive="true" al workflow-ului trăiește în .wfl,
    ' nu în JobRequest (parsat ca Workflow.Receive).
    Public NotInheritable Class JobBuilder

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Job ListaAngajamente cu cele 4 variabile verificate
        ''' (FX_ListaAngajamente_Descarcare / mdl_FX_Tasks_Send):
        ''' DATA_INCEPUT/DATA_SFARSIT (dd.MM.yyyy, no locale conversion), SURSA from SessionContext.
        ''' Slice 0113-08 (operator, 07.12.2026): COD_PROGRAM is ALWAYS sent empty, so FOREXE lists the angajamente
        ''' of every program. It must be sent, not left out: an unset variable stays in the XML as the literal
        ''' <c>{{COD_PROGRAM}}</c>, which <c>IfVar</c> would take for a value.
        ''' </summary>
        ''' <param name="toateSursele">
        ''' True = fără filtru după sursă (operator, 02.10.2026): cât arborele e sortat după dată,
        ''' selectorul de sursă e ascuns, iar lista aduce TOATE angajamentele unității curente.
        ''' SURSA se trimite atunci explicit goală: o variabilă nedată lasă în XML textul literal
        ''' <c>{{SURSA}}</c>, iar <c>IfVar</c> l-ar lua drept valoare și ar încerca să selecteze o
        ''' sursă cu acest nume.
        ''' </param>
        ''' <param name="codIesire">
        ''' Slice 0097-10: regular expression for the «Cod» column where the read stops (the newest angajament K-BOT
        ''' already has; FOREXE lists the newest first, so it is the first known one met from page 1). Nothing / empty =
        ''' <see cref="WorkflowCatalog.DataIesireNiciuna"/>: the whole list is read.
        ''' </param>
        Public Shared Function BuildListaAngajamente(session As SessionContext,
                                                     Optional toateSursele As Boolean = False,
                                                     Optional codIesire As String = Nothing) As JobRequest
            If session Is Nothing Then Throw New ArgumentNullException(NameOf(session))

            Dim an As String = session.An.ToString(Globalization.CultureInfo.InvariantCulture)

            Dim job As New JobRequest With {
                .WorkflowName = "ListaAngajamente",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ListaAngajamenteFile)
            }
            job.Parameters("DATA_INCEPUT") = "01.01." & an
            job.Parameters("DATA_SFARSIT") = "31.12." & an
            job.Parameters("COD_PROGRAM") = String.Empty
            job.Parameters("SURSA") = If(toateSursele, String.Empty, session.SectorSursa)
            job.Parameters(WorkflowCatalog.VarCodIesire) =
                If(String.IsNullOrWhiteSpace(codIesire), WorkflowCatalog.DataIesireNiciuna, codIesire)
            Return job
        End Function

        ''' <summary>
        ''' Prelucrarea COMPLETĂ a unui angajament (fără istoric local): antetul din .well,
        ''' indicatorii cu bugetul fiecăruia, recepțiile cu detaliul fiecăreia și istoricul.
        ''' Fișierul consumă o singură variabilă — {{COD_ANGAJAMENT}} — și scrie CINCI tabele,
        ''' nu unul (vezi WorkflowCatalog.PrelucrareCompletaTables).
        ''' </summary>
        Public Shared Function BuildPrelucrareCompleta(
                cod As String,
                Optional receptiiSarite As IEnumerable(Of Date) = Nothing,
                Optional citesteCreditInitial As Boolean = False) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "PrelucrareCompleta",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.PrelucrareCompletaFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            PuneReceptiileSarite(job, receptiiSarite)
            PuneCreditInitial(job, citesteCreditInitial)
            Return job
        End Function

        ''' <summary>
        ''' Varianta REVERSE, pentru un angajament care ARE deja istoric local: identică în
        ''' secțiunile 0–2, dar citește istoricul de la ULTIMA pagină înapoi și se oprește
        ''' când coloana «Timp» ajunge la <paramref name="ultimaData"/>. Oglindește exact
        ''' Access FX_Angajament_InfoComplete (DMax("DataFX", "FX_Istoric", ...)).
        ''' </summary>
        Public Shared Function BuildPrelucrareCompletaReverse(
                cod As String, ultimaData As Date,
                Optional receptiiSarite As IEnumerable(Of Date) = Nothing,
                Optional citesteCreditInitial As Boolean = False) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "PrelucrareCompletaReverse",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.PrelucrareCompletaReverseFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            ' Invariant, nu locale: valoarea ajunge într-o expresie regulată comparată cu
            ' textul din pagină, deci un separator schimbat de Windows ar rupe oprirea.
            job.Parameters(WorkflowCatalog.VarDataIesire) =
                ultimaData.ToString(WorkflowCatalog.DataIesireFormat,
                                    Globalization.CultureInfo.InvariantCulture)
            PuneReceptiileSarite(job, receptiiSarite)
            PuneCreditInitial(job, citesteCreditInitial)
            Return job
        End Function

        ''' <summary>
        ''' Reimprospatarea PARTIALA a receptiilor unui angajament (felia 0060) —
        ''' «adlop - Receptii Angajament.wfl», iconita din dreapta subsolului arborelui de
        ''' receptii. Acelasi drum prin site ca sectiunea 2 a prelucrarii complete, fara
        ''' indicatori si fara istoric.
        ''' </summary>
        ''' <param name="receptiiSarite">
        ''' Datele receptiilor pe care operatorul NU le-a bifat. Nothing sau lista goala = se
        ''' descarca toate.
        ''' </param>
        Public Shared Function BuildReceptiiAngajament(
                cod As String,
                Optional receptiiSarite As IEnumerable(Of Date) = Nothing) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "ReceptiiAngajament",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ReceptiiAngajamentFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            PuneReceptiileSarite(job, receptiiSarite)
            Return job
        End Function

        ''' <summary>
        ''' Reimprospatarea PARTIALA a rezervarilor (felia 0060) —
        ''' «adlop - Rezervari Angajament.wfl», iconita din dreapta subsolului arborelui de
        ''' rezervari. Antet + indicatori + istoric: FX_Rezervari se scrie pe server DIN
        ''' FX_Istoric (pasii 3c/3d), deci istoricul E sursa rezervarilor.
        ''' </summary>
        ''' <remarks>
        ''' Nu ia <c>DATA_IESIRE</c>: fluxul citeste istoricul INAINTE, nu in REVERSE. Motivul
        ''' e scris in .wfl — o data lipsa ar face oprirea sa se potriveasca cu primul rand.
        ''' </remarks>
        Public Shared Function BuildRezervariAngajament(cod As String) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "RezervariAngajament",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.RezervariAngajamentFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            Return job
        End Function

        ''' <summary>
        ''' «adlop - Sumar Angajamente.wfl» (slice 0097-14): the Excel of the active angajamente, downloaded into
        ''' <paramref name="folder"/> as <see cref="WorkflowCatalog.SumarAngajamenteFisier"/>. Nothing comes back in the
        ''' result; the caller reads the file.
        ''' </summary>
        Public Shared Function BuildSumarAngajamente(folder As String) As JobRequest
            If String.IsNullOrWhiteSpace(folder) Then
                Throw New ArgumentException("Folderul de descărcare este obligatoriu.", NameOf(folder))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "SumarAngajamente",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.SumarAngajamenteFile)
            }
            job.Parameters(WorkflowCatalog.VarCaleDescarcare) = folder
            job.Parameters(WorkflowCatalog.VarNumeFisier) = WorkflowCatalog.SumarAngajamenteFisier
            Return job
        End Function

        ''' <summary>
        ''' «adlop - Deschide Angajament.wfl» (slice 0074): search the angajament and open it in
        ''' «Modificare», then stop. No tables come back; the run either lands on the page or
        ''' fails (an &lt;Exit&gt; when the code is not in the FOREXE list).
        ''' </summary>
        Public Shared Function BuildDeschideAngajament(cod As String) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "DeschideAngajament",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.DeschideAngajamentFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            Return job
        End Function

        ''' <summary>
        ''' «adlop - Angajament Nou.wfl» (slice 0097-02): open the empty «Angajament nou» form, then
        ''' stop. No parameters and no tables; the run either lands on the form or fails.
        ''' </summary>
        Public Shared Function BuildAngajamentNou() As JobRequest
            Return New JobRequest With {
                .WorkflowName = "AngajamentNou",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.AngajamentNouFile)
            }
        End Function

        ''' <summary>
        ''' «adlop - Prelucrare Angajament Nou.wfl» (slice 0097-07): the angajament the operator just
        ''' SAVED as new in the «Browser FOREXE» view. Starts on the page the operator is on.
        ''' </summary>
        Public Shared Function BuildPrelucrareAngajamentNou(k_cod As String) As JobRequest
            If String.IsNullOrWhiteSpace(k_cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(k_cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "PrelucrareAngajamentNou",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.PrelucrareAngajamentNouFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = k_cod
            Return job
        End Function

        ''' <summary>
        ''' «adlop - Receptie Editata.wfl» (slice 0076): the reception the operator just saved
        ''' in the «Browser FOREXE» view, and the history from its end back to
        ''' <paramref name="ultimaData"/>. Starts on the page the operator is on.
        ''' </summary>
        ''' <param name="dataReceptie">
        ''' The date of the EDITED reception (from its form, or from the row whose eye was
        ''' pressed). Nothing = a NEW reception: the flow reads the last row of the list.
        ''' </param>
        ''' <param name="ultimaData">
        ''' The newest DataFX K-BOT already has for the angajament; Nothing = no local history,
        ''' read it all.
        ''' </param>
        Public Shared Function BuildReceptieEditata(cod As String, dataReceptie As Date?,
                                                    ultimaData As Date?) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "ReceptieEditata",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ReceptieEditataFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            ' Invariant: compared as text with the «Data» cell exactly as the site writes it.
            job.Parameters(WorkflowCatalog.VarReceptieTinta) =
                If(dataReceptie.HasValue,
                   dataReceptie.Value.ToString(WorkflowCatalog.DataReceptieFormat,
                                               Globalization.CultureInfo.InvariantCulture),
                   WorkflowCatalog.ReceptieTintaUltima)
            PuneDataIesire(job, ultimaData)
            Return job
        End Function

        ''' <summary>
        ''' «adlop - Rezervari Editate.wfl» (slice 0076): the header and the history from its
        ''' end back to <paramref name="ultimaData"/>, once the operator said they are done
        ''' editing the reservations. The indicators are NOT in it - the page kept them.
        ''' </summary>
        Public Shared Function BuildRezervariEditate(cod As String, ultimaData As Date?) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cod))
            End If

            Dim job As New JobRequest With {
                .WorkflowName = "RezervariEditate",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.RezervariEditateFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            PuneDataIesire(job, ultimaData)
            Return job
        End Function

        ''' <summary>
        ''' <c>DATA_IESIRE</c>, always: the newest known DataFX in the exact format of the
        ''' «Timp» column, or <see cref="WorkflowCatalog.DataIesireNiciuna"/> when there is no
        ''' local history (never empty - see there why).
        ''' </summary>
        Private Shared Sub PuneDataIesire(job As JobRequest, ultimaData As Date?)
            job.Parameters(WorkflowCatalog.VarDataIesire) =
                If(ultimaData.HasValue,
                   ultimaData.Value.ToString(WorkflowCatalog.DataIesireFormat,
                                             Globalization.CultureInfo.InvariantCulture),
                   WorkflowCatalog.DataIesireNiciuna)
        End Sub

        ''' <summary>
        ''' Pune <c>RECEPTII_SARITE</c> pe lucrare — INTOTDEAUNA, chiar si goala.
        ''' </summary>
        ''' <remarks>
        ''' Un parametru nedat lasa in XML chiar textul <c>{{RECEPTII_SARITE}}</c>, fiindca
        ''' substitutia se face prin <c>WorkflowParser.ApplyVariables</c> peste continutul
        ''' fisierului. <c>IfVar</c> l-ar citi atunci ca valoare literala si nu s-ar potrivi cu
        ''' nicio data, deci s-ar descarca tot — corect, dar din intamplare. Aici se trimite
        ''' explicit sirul gol, ca «nu sari peste niciuna» sa fie o valoare, nu un accident.
        ''' </remarks>
        Private Shared Sub PuneReceptiileSarite(job As JobRequest,
                                                receptiiSarite As IEnumerable(Of Date))
            job.Parameters(WorkflowCatalog.VarReceptiiSarite) =
                WorkflowCatalog.ListaDatelorSarite(receptiiSarite)
        End Sub

        ''' <summary>
        ''' Slice 0108: <c>CITESTE_CREDIT_INITIAL</c>, ALWAYS ("true" / "false"): an unsent parameter
        ''' would reach the workflow's IfVar as the literal placeholder text. "true" = open «Informații
        ''' complete contract» once, for an angajament whose initial credit was never read.
        ''' </summary>
        Private Shared Sub PuneCreditInitial(job As JobRequest, citeste As Boolean)
            job.Parameters(WorkflowCatalog.VarCitesteCreditInitial) = If(citeste, "true", "false")
        End Sub

        ' ── Slice 0081: the sending workflows ──────────────────────────────────────────

        ''' <summary>
        ''' «Creare Angajament»: a new angajament in forexecab from a K-BOT revision 0.
        ''' <paramref name="dateReceptieJson"/> = the rows (<c>KBot.Domain.DdfSendInputs.CreareRows</c>).
        ''' Must never run twice for one revision: the caller checks the stored code first.
        ''' </summary>
        Public Shared Function BuildCreareAngajament(descriere As String, dateReceptieJson As String) As JobRequest
            If String.IsNullOrWhiteSpace(dateReceptieJson) Then
                Throw New ArgumentException("The rows of the new angajament are missing.", NameOf(dateReceptieJson))
            End If
            Dim job As New JobRequest With {
                .WorkflowName = "CreareAngajament",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.CreareAngajamentFile)
            }
            job.Parameters(WorkflowCatalog.VarDescriereAngajament) = If(descriere, String.Empty)
            job.Parameters(WorkflowCatalog.VarDateReceptie) = dateReceptieJson
            Return job
        End Function

        ''' <summary>
        ''' «Incarca Rezervare»: set or add rows on an existing angajament. The «Informatii complete»
        ''' flag is ALWAYS passed: an unpassed variable reaches the page as literal text.
        ''' </summary>
        Public Shared Function BuildIncarcaRezervare(cod As String, dateModificareJson As String,
                                                     capturaInfoComplete As Boolean) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("The angajament code is required.", NameOf(cod))
            End If
            If String.IsNullOrWhiteSpace(dateModificareJson) Then
                Throw New ArgumentException("The rows to send are missing.", NameOf(dateModificareJson))
            End If
            Dim job As New JobRequest With {
                .WorkflowName = "IncarcaRezervare",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.IncarcaRezervareFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            job.Parameters(WorkflowCatalog.VarDateModificare) = dateModificareJson
            job.Parameters(WorkflowCatalog.VarCapturaInfoComplete) = If(capturaInfoComplete, "true", "false")
            Return job
        End Function

        ''' <summary>«Definitivare Angajament»: «Initial» -&gt; «In definitivare».</summary>
        Public Shared Function BuildDefinitivare(cod As String, motiv As String) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("The angajament code is required.", NameOf(cod))
            End If
            Dim job As New JobRequest With {
                .WorkflowName = "DefinitivareAngajament",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.DefinitivareAngajamentFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            job.Parameters(WorkflowCatalog.VarMotivDefinitivare) = If(motiv, String.Empty)
            Return job
        End Function

        ' ── Slices KE05 / KE07: the reception workflows ──────────────────────────────────

        ''' <summary>The indicator rows the reception workflows fill: «ClsfSal», «Clsf», «CodIndicator» and the value in the site's spelling.</summary>
        Private Shared Function RandurileReceptiei(cerere As KeReceptieDeSalvat) As String
            Dim randuri As New List(Of Dictionary(Of String, String))()
            For Each r As KeReceptieRand In cerere.Randuri
                randuri.Add(New Dictionary(Of String, String)(StringComparer.Ordinal) From {
                    {"ClsfSal", r.ClsfSal},
                    {"Clsf", r.Clsf},
                    {"CodIndicator", r.CodIndicator},
                    {"Valoare", DdfSendInputs.FormatSuma(CDbl(r.Valoare))}})
            Next
            Return DdfSendInputs.ToJson(randuri)
        End Function

        ''' <summary>
        ''' «Receptie Noua»: ADDS one reception to an angajament (type, date, description with the K-BOT marker, the value of each indicator).
        ''' Every variable is always sent: an unsent one would reach the page as literal placeholder text.
        ''' </summary>
        Public Shared Function BuildReceptieNoua(cerere As KeReceptieDeSalvat) As JobRequest
            ArgumentNullException.ThrowIfNull(cerere)
            If String.IsNullOrWhiteSpace(cerere.CodAngajament) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cerere))
            End If
            If cerere.Randuri.Count = 0 Then
                Throw New ArgumentException("The reception has no row to write.", NameOf(cerere))
            End If
            Dim job As New JobRequest With {
                .WorkflowName = "ReceptieNoua",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ReceptieNouaFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cerere.CodAngajament
            job.Parameters(WorkflowCatalog.VarTipReceptie) = cerere.TipReceptie
            job.Parameters(WorkflowCatalog.VarDataReceptie) =
                cerere.Data.ToString(WorkflowCatalog.DataReceptieFormularFormat, Globalization.CultureInfo.InvariantCulture)
            job.Parameters(WorkflowCatalog.VarDescriereReceptie) = If(cerere.Descriere, String.Empty)
            job.Parameters(WorkflowCatalog.VarDateReceptie) = RandurileReceptiei(cerere)
            Return job
        End Function

        ''' <summary>
        ''' «Receptie Modificata»: finds ONE reception of an angajament by its date and total (and the marker K-BOT wrote, when it knows one),
        ''' raises the value of the indicator rows and saves. All variables are always sent (the pattern may be empty: it then matches anything).
        ''' </summary>
        Public Shared Function BuildReceptieModificata(cerere As KeReceptieDeSalvat) As JobRequest
            ArgumentNullException.ThrowIfNull(cerere)
            If String.IsNullOrWhiteSpace(cerere.CodAngajament) Then
                Throw New ArgumentException("Codul angajamentului este obligatoriu.", NameOf(cerere))
            End If
            If Not cerere.DataTinta.HasValue OrElse Not cerere.SumaTinta.HasValue Then
                Throw New ArgumentException("The reception to change has no date or total.", NameOf(cerere))
            End If
            If cerere.Randuri.Count = 0 Then
                Throw New ArgumentException("The reception has no row to write.", NameOf(cerere))
            End If
            Dim job As New JobRequest With {
                .WorkflowName = "ReceptieModificata",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.ReceptieModificataFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cerere.CodAngajament
            job.Parameters(WorkflowCatalog.VarDataTinta) =
                cerere.DataTinta.Value.ToString(WorkflowCatalog.DataReceptieFormat, Globalization.CultureInfo.InvariantCulture)
            job.Parameters(WorkflowCatalog.VarSumaTinta) = DdfSendInputs.FormatSuma(CDbl(cerere.SumaTinta.Value))
            job.Parameters(WorkflowCatalog.VarMarcajRegex) = If(cerere.MarcajRegex, String.Empty)
            job.Parameters(WorkflowCatalog.VarMarcajNou) = If(cerere.Marcaj, String.Empty)
            job.Parameters(WorkflowCatalog.VarDateReceptie) = RandurileReceptiei(cerere)
            Return job
        End Function

        ''' <summary>«Derulare Angajament»: «In definitivare» -&gt; «In derulare».</summary>
        Public Shared Function BuildDerulare(cod As String, motiv As String) As JobRequest
            If String.IsNullOrWhiteSpace(cod) Then
                Throw New ArgumentException("The angajament code is required.", NameOf(cod))
            End If
            Dim job As New JobRequest With {
                .WorkflowName = "DerulareAngajament",
                .WflPath = WorkflowCatalog.ResolvePath(WorkflowCatalog.DerulareAngajamentFile)
            }
            job.Parameters(WorkflowCatalog.VarCodAngajament) = cod
            job.Parameters(WorkflowCatalog.VarMotivDerulare) = If(motiv, String.Empty)
            Return job
        End Function

    End Class
End Namespace
