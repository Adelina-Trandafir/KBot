
''' <summary>
''' Everything one read, one verification or one run needs. Built by the form, consumed unchanged by <see cref="AvcRunner"/>
''' and by every <see cref="AvcStep"/>.
''' </summary>
''' <remarks>
''' Same model as KBot.Migrator: the registry <c>cale.accdb</c> names the DC (= the MariaDB database) and its units; the operator
''' ticks the units to move; each ticked unit has its own <c>baza&lt;year&gt;.accdb</c> next to the registry. The MariaDB
''' password lives in <see cref="TargetConnection"/> and is never logged or written into a journal.
''' </remarks>
Friend NotInheritable Class AvcContext

    ''' <summary>The only year moved (same decision as KBot.Migrator: the current year, plus opening balances).</summary>
    Public Const TransferYear As Integer = 2026

    Public Sub New(k_dc As String, k_units As IEnumerable(Of CaiUnit))
        If String.IsNullOrWhiteSpace(k_dc) Then Throw New ArgumentException("DC-ul lipsește.", NameOf(k_dc))
        Dc = k_dc.Trim()
        Units = New List(Of CaiUnit)(k_units)
    End Sub

    ''' <summary>The DC, i.e. the unit database name, verbatim from <c>cai.DC</c>. This is where everything is written.</summary>
    Public ReadOnly Property Dc As String

    ''' <summary>The units the operator ticked (never "all of the DC").</summary>
    Public ReadOnly Property Units As List(Of CaiUnit)

    ''' <summary>The target database - the DC.</summary>
    Public ReadOnly Property TargetDatabase As String
        Get
            Return Dc
        End Get
    End Property

    ''' <summary>The MariaDB server; Nothing while only the Access files are being read.</summary>
    Public Property Server As TargetServer

    ''' <summary>Typed on the form when the unit files are protected; empty otherwise. Never persisted.</summary>
    Public Property AccessPassword As String = String.Empty

    ''' <summary>The database with the shared nomenclators (<c>DefaCont</c>, <c>DefaClsfF</c>, ...).</summary>
    Public Property CommonDatabase As String = "AVACONT_COMUN"

    ''' <summary>
    ''' The CodFiscal typed on the form (proposed from the Windows registry): the code of the unit written INTO (slice ME01-45, the target
    ''' code); goes into the journal header. Never persisted.
    ''' </summary>
    Public Property CodFiscal As String = String.Empty

    ''' <summary>Slice ME01-45: <c>UNIT.CUI</c> of the ticked unit files, the code of the unit the data comes from; set at «Citește».</summary>
    Public Property SourceCui As String = String.Empty

    ''' <summary>Slice ME01-45: why the source code is not usable (missing, or different between the ticked units); empty when it is.</summary>
    Public Property SourceCuiProblem As String = String.Empty

    ''' <summary>Slice ME01-45: the source and the target tax code together.</summary>
    Public ReadOnly Property Codes As AvcUnitCodes
        Get
            Return New AvcUnitCodes(SourceCui, CodFiscal)
        End Get
    End Property

    ''' <summary>The received e-invoice store <c>ef_&lt;year&gt;.accdb</c> (step «E-Factura»); set by the form.</summary>
    Public Property EfReceivedFile As String = String.Empty

    ''' <summary>Every unit of the DC (ticked or not): the subunits step looks up the parents of the ticked ones here.</summary>
    Public Property DcUnits As IReadOnlyList(Of CaiUnit) = New List(Of CaiUnit)()

    ''' <summary>
    ''' One draft per ticked unit, with the denomination, chapter and salary decimals as the grid shows them (set by the form before every
    ''' verification and run). The subunits step writes the ones the server does not hold yet.
    ''' </summary>
    Public Property SubunitDrafts As IReadOnlyList(Of AvcSubunit) = New List(Of AvcSubunit)()

    ''' <summary>Set by <see cref="AvcRunner"/> for the step being written: (done, total, what) -> the console. Nothing = nobody is watching.</summary>
    Friend Property OnTick As Action(Of Integer, Integer, String)

    Private ReadOnly _tickClock As Stopwatch = Stopwatch.StartNew()
    Private _lastTickMs As Long = -1000

    ''' <summary>
    ''' A step calls this inside its row loop ("<paramref name="k_done"/> of <paramref name="k_total"/> <paramref name="k_what"/>"). Costs one
    ''' clock read per call and passes on at most five times a second (the last one of a table always), so it does not slow the write.
    ''' </summary>
    Public Sub Tick(k_done As Integer, k_total As Integer, k_what As String)
        Dim k_callback = OnTick
        If k_callback Is Nothing Then Return
        Dim k_now = _tickClock.ElapsedMilliseconds
        If k_done < k_total AndAlso k_now - _lastTickMs < 200 Then Return
        _lastTickMs = k_now
        k_callback(k_done, k_total, k_what)
    End Sub

    ''' <summary>
    ''' How the operator recognises a unit in a message or in the report: the <c>AlteDetalii</c> of <c>cale.accdb</c>, then the registry name,
    ''' then the bare id (an id such as 75 tells the operator nothing). Looks in the ticked units first, then in every unit of the DC.
    ''' </summary>
    Public Function UnitLabel(k_idUnitate As Integer) As String
        Dim k_unit = Units.FirstOrDefault(Function(k_u) k_u.IdUnitate = k_idUnitate)
        If k_unit Is Nothing Then k_unit = DcUnits.FirstOrDefault(Function(k_u) k_u.IdUnitate = k_idUnitate)
        Return LabelOf(k_unit, k_idUnitate)
    End Function

    ''' <summary>The label of <paramref name="k_unit"/>; <paramref name="k_idUnitate"/> stands in when the unit is not known.</summary>
    Public Shared Function LabelOf(k_unit As CaiUnit, k_idUnitate As Integer) As String
        If k_unit Is Nothing Then Return k_idUnitate.ToString(Globalization.CultureInfo.InvariantCulture)
        If Not String.IsNullOrWhiteSpace(k_unit.AlteDetalii) Then Return k_unit.AlteDetalii.Trim()
        If Not String.IsNullOrWhiteSpace(k_unit.NumeUnitate) Then Return k_unit.NumeUnitate.Trim()
        Return k_unit.IdUnitate.ToString(Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>IdUnitate ▸ the subunit the run will CREATE for it; filled by the subunits step's verification so the steps after it know the unit gets one.</summary>
    Public ReadOnly Property PlannedSubunits As New Dictionary(Of Integer, AvcSubunit)()

    ''' <summary>
    ''' Slice ME01-51: IdUnitate -> IdUnitate of the parent, for the subunits that ALREADY exist and the run will give a parent to;
    ''' filled by the subunits step's verification so the steps after it already read the parent's classifications.
    ''' </summary>
    Public ReadOnly Property PlannedParentLinks As New Dictionary(Of Integer, Integer)()

    Friend Property IsRestoredRead As Boolean

    ''' <summary>The full Access partner list seen during the read, available to the steps when a saved reading is restored.</summary>
    Friend Property ReadAccessPartners As Dictionary(Of String, AvcPartnerRow)

    ''' <summary>Slice AV19-04: the partner codes the unit files use, once read (<see cref="AvcUsedPartners.Of"/>).</summary>
    Friend Property Used As AvcUsedPartners

    ''' <summary>The account symbols and journal keys contributed by the verified steps of this run.</summary>
    Public ReadOnly Property PlannedAccounts As New HashSet(Of (IdUnitate As Integer, Simbol As String))()
    Public ReadOnly Property PlannedJournals As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>Slice ME01-41: the operations (Access unit and <c>IdOperatie</c>) the verified step «Operatii» will write, so the payments step does not report them as missing.</summary>
    Public ReadOnly Property PlannedOperations As New HashSet(Of (IdUnitate As Integer, IdOperatie As Integer))()

    ''' <summary>Slice AV20-05: the orders of payment (Access unit and <c>IDOP</c>) the verified step «Plati» will write, so the scholarships step does not report them as missing.</summary>
    Public ReadOnly Property PlannedOrders As New HashSet(Of (IdUnitate As Integer, IdOp As Integer))()


    ''' <summary>Slice ME01-46: the classifications (Access unit and <c>IDClsf</c>) that step will add, with the key (<c>ClsfX</c>) and the subchapter the target will hold for each.</summary>
    Public ReadOnly Property PlannedClassifications As New Dictionary(Of (IdUnitate As Integer, IdClsfAcc As Long), (ClsfX As String, Form As String))()

    ''' <summary>Slice ME01-41: "IdUnitate|CodPartener" of the partners the verified steps of this run will add to <c>Parteneri</c>.</summary>
    Public ReadOnly Property PlannedPartners As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' Slice AV03-10: the rows of the Access salary template this run will bring, by (unit, ANG / VA / PC / PN, Access key). Filled by the
    ''' verification of «Șabloane de salarii» (no target keys yet); its write empties it, the pay-roll step then reads the rows from the target.
    ''' </summary>
    Public ReadOnly Property SalaryTemplate As New Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalTemplateRef)()

    ''' <summary>
    ''' Slice ME10-01: what the verification of «Șabloane de salarii» knows about EVERY Access template row, by (unit, ANG / VA / PC / PN, Access
    ''' key): its article and why it is not brought. Printed by the findings of the pay-roll step.
    ''' </summary>
    Public ReadOnly Property SalaryRowNotes As New Dictionary(Of (IdUnitate As Integer, Fel As String, Id As Long), AvcSalRowNote)()

    ''' <summary>Slice AV03-10: the pay rolls and rows the verified step «State de salarii» will write, for the verification of «Operații».</summary>
    Public ReadOnly Property PlannedPayroll As New AvcPayrollKeys()

    ''' <summary>
    ''' Slice ME01-48: the operation templates (Access unit and <c>IDA</c>) the verified step «Sabloane operatii» will write, each with the Access ids
    ''' (<c>DefaNote.ID</c>) of its lines, so the verification of «Operatii» does not report them as missing from the target. Filled by that step's
    ''' verification only; the write of «Operatii» reads the target and never this set.
    ''' </summary>
    Public ReadOnly Property PlannedTemplates As New Dictionary(Of (IdUnitate As Integer, Ida As Long), HashSet(Of Long))()

    ''' <summary>The year the opening balances and turnovers belong to (the <c>An</c> of the <c>TZ_</c> rows).</summary>
    Public ReadOnly Property Year As Integer
        Get
            Return TransferYear
        End Get
    End Property

    ''' <summary>Where the SQL journal folders are written.</summary>
    Public Property JournalRoot As String = String.Empty

    ''' <summary>Slice ME01-40: for each finding, its step and the Access rows it is about (the window «Randuri cu probleme»).</summary>
    Public ReadOnly Property FindingRows As New AvcFindingRows()

    ''' <summary>Slice ME01-40: every table read from the Access files, as read (the window «Tabele citite»).</summary>
    Public ReadOnly Property ReadLog As New AvcReadLog()

    ''' <summary>Slice ME01-41: the E-Factura tables of the last verification, with every row looked at (the window «Detalii E-Factura»).</summary>
    Public ReadOnly Property EfTables As New List(Of EfTablePlan)()

End Class
