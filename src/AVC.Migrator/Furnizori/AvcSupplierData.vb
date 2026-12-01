' Slice AV19-03: the data of one run of «Pregatire furnizori» (plan PLAN_FURNIZORI.md §6.1).

''' <summary>One partner row that may name a supplier (<c>Tip</c> 1, not the unit's own code), from the chosen database or from an Access unit file.</summary>
Friend NotInheritable Class AvcSupplierRow
    Public Property FromAccess As Boolean
    Public Property IdUnitate As Integer
    ''' <summary><c>Parteneri.IdPartener</c>; 0 for an Access row.</summary>
    Public Property IdPartener As Long
    Public Property CodPartener As String = String.Empty
    Public Property Name As String = String.Empty
    ''' <summary>The fiscal code as written.</summary>
    Public Property RawCode As String = String.Empty
    ''' <summary>The code as <c>Furnizori</c> keeps it; empty when it does not pass the check.</summary>
    Public Property Code As String = String.Empty
    ''' <summary><c>Parteneri.IdFurnizor</c>; Nothing = no supplier yet.</summary>
    Public Property IdFurnizor As Long?
End Class

''' <summary>The newest ANAF synchronisation of one fiscal code found on the server (<c>Parteneri_Anaf</c>).</summary>
Friend NotInheritable Class AvcSyncedSupplier
    Public Property Code As String = String.Empty
    Public Property Name As String = String.Empty
    Public Property Address As String = String.Empty
    Public Property SyncedAt As DateTime
    ''' <summary>The database the row was taken from.</summary>
    Public Property Database As String = String.Empty
End Class

''' <summary>One row of <c>AVACONT_COMUN.Furnizori</c>.</summary>
Friend NotInheritable Class AvcSupplier
    Public Property IdFurnizor As Long
    Public Property Code As String = String.Empty
    Public Property Name As String = String.Empty
End Class

''' <summary>What a run will do, worked out without writing anything.</summary>
Friend NotInheritable Class AvcSupplierPlan
    ''' <summary>The candidate rows of the chosen database and of the Access files.</summary>
    Public ReadOnly Property Rows As New List(Of AvcSupplierRow)()
    ''' <summary>Rows left out because their <c>Tip</c> is not 1.</summary>
    Public Property OtherTypeRows As Integer
    ''' <summary>Rows left out because they carry the unit's own code.</summary>
    Public Property UnitCodeRows As Integer
    ''' <summary>The distinct codes that pass the check.</summary>
    Public ReadOnly Property Codes As New List(Of String)()
    ''' <summary>How many of them are in <c>Furnizori</c> already (left unchanged).</summary>
    Public Property ExistingCount As Integer
    ''' <summary>Codes taken with the data synchronised on the server.</summary>
    Public ReadOnly Property FromSync As New List(Of AvcSyncedSupplier)()
    ''' <summary>Codes asked at ANAF.</summary>
    Public ReadOnly Property ToAsk As New List(Of String)()
    ''' <summary>The databases whose <c>Parteneri_Anaf</c> was read.</summary>
    Public ReadOnly Property SyncDatabases As New List(Of String)()
    ''' <summary>Ticked units whose Access file gave no partner at all.</summary>
    Public ReadOnly Property UnitsWithoutPartners As New List(Of String)()
End Class

''' <summary>How a run ended. What was committed stays, also when it stopped.</summary>
Friend NotInheritable Class AvcSupplierOutcome
    Public Property InsertedFromSync As Integer
    Public Property InsertedFromAnaf As Integer
    ''' <summary>Rows of <c>Parteneri</c> that received their supplier.</summary>
    Public Property Linked As Integer
    ''' <summary>Slice AV19-04: the accounts that went from a partner row to its supplier, one line each.</summary>
    Public ReadOnly Property AccountsMoved As New List(Of String)()
    Public ReadOnly Property NotFound As New List(Of String)()
    ''' <summary>Known to ANAF, but without a name: not saved.</summary>
    Public ReadOnly Property Incomplete As New List(Of String)()
    ''' <summary>A name or address longer than the column takes: not saved (nothing is cut).</summary>
    Public ReadOnly Property TooLong As New List(Of String)()
    ''' <summary>Requests ANAF answered with HTTP 404 (their codes are in <see cref="NotFound"/>).</summary>
    Public Property NotFoundPages As Integer
    ''' <summary>Why the run stopped before the end; empty when it finished.</summary>
    Public Property StopReason As String = String.Empty
    ''' <summary>The suppliers of the codes of this run, as <c>Furnizori</c> holds them at the end, by code.</summary>
    Public ReadOnly Property Suppliers As New Dictionary(Of String, AvcSupplier)(StringComparer.Ordinal)
    Public Property JournalFolder As String = String.Empty

    Public ReadOnly Property Finished As Boolean
        Get
            Return StopReason.Length = 0
        End Get
    End Property
End Class
