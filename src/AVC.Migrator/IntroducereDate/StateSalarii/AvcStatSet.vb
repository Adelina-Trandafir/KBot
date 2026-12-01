Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Common
Imports KBot.Migrator

' Slice AV03-10: what the Access pay-roll tables hold, read into memory exactly as they are: SalariiH (header), Salarii (ANG), SalariiVA, SalariiPC,
' SalariiPN (the lines) and SalariiED (the payment lines of the Edusal file). An empty cell stays empty (Nothing); nothing is filled in.

''' <summary>One Access <c>SalariiH</c> row: a pay roll.</summary>
Friend NotInheritable Class AvcStatHeaderRow
    Public Property IdUnitate As Integer
    Public Property IdSalarii As Integer
    Public Property LunaAn As String = String.Empty
    Public Property Forma As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property Cap As String = String.Empty
    ''' <summary><c>Zec2</c>: the amounts have two decimals; Nothing = the cell is empty.</summary>
    Public Property Zec2 As Boolean?
    Public Property Dtq As Date?
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One row of <c>Salarii</c> (ANG) or of <c>SalariiVA</c> / <c>SalariiPC</c> / <c>SalariiPN</c>.</summary>
Friend NotInheritable Class AvcStatRow
    Public Property IdUnitate As Integer
    ''' <summary>ANG, VA, PC or PN.</summary>
    Public Property Fel As String = String.Empty
    Public Property IdSalarii As Integer
    ''' <summary>The template article (<c>IDS</c> of an ANG row, <c>IDD</c> of a line).</summary>
    Public Property IdArticol As Long
    ''' <summary>The template row: <c>IDS</c>, <c>IDVA</c>, <c>IDPC</c> or <c>IDPN</c> (what <c>Oper.IDX</c> holds).</summary>
    Public Property Idx As Long
    ''' <summary>PC only: the <c>IDVA</c> of the VA line it pays (<c>IDVAA</c>); 0 = none.</summary>
    Public Property IdVaa As Long
    ''' <summary>ANG, PC and PN: the Access classification (<c>Clsf</c>); VA has none.</summary>
    Public Property IdClsfAccess As Integer
    ''' <summary>ANG only: the month and form repeated on the row (the header's are the ones that count).</summary>
    Public Property LunaAn As String = String.Empty
    Public Property Forma As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property ContD As String = String.Empty
    Public Property PartD As String = String.Empty
    Public Property ContC As String = String.Empty
    Public Property PartC As String = String.Empty
    Public Property Valoare As Decimal?
    ''' <summary>The cell holds something that is not an amount with at most two decimals.</summary>
    Public Property BadValue As Boolean
    Public Property Dtq As Date?
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One Access <c>SalariiED</c> row: a payment line of the Edusal file.</summary>
Friend NotInheritable Class AvcStatEdusalRow
    Public Property IdUnitate As Integer
    Public Property IdEdusal As Long
    Public Property IdSalarii As Integer
    Public Property IdArticol As Long
    Public Property IdVa As Long
    Public Property IdPc As Long
    Public Property IdClsfAccess As Integer
    Public Property NrDoc As String = String.Empty
    Public Property DataOp As Date?
    Public Property ContP As String = String.Empty
    Public Property CuiB As String = String.Empty
    Public Property DenB As String = String.Empty
    Public Property ContB As String = String.Empty
    Public Property Suma As Decimal?
    Public Property BadValue As Boolean
    Public Property Explicatie As String = String.Empty
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>Everything read from the pay-roll tables of the ticked units.</summary>
Friend NotInheritable Class AvcStatSet
    Public ReadOnly Property Headers As New List(Of AvcStatHeaderRow)()
    Public ReadOnly Property Rows As New List(Of AvcStatRow)()
    Public ReadOnly Property Edusal As New List(Of AvcStatEdusalRow)()
    ''' <summary>"unit|table" of every pay-roll table a unit file does not have.</summary>
    Public ReadOnly Property MissingTables As New List(Of (IdUnitate As Integer, Table As String))()
    Public ReadOnly Property MissingColumns As New List(Of String)()

    Public ReadOnly Property IsEmpty As Boolean
        Get
            Return Headers.Count = 0 AndAlso Rows.Count = 0 AndAlso Edusal.Count = 0
        End Get
    End Property
End Class

''' <summary>Reads the six pay-roll tables of every ticked unit's file.</summary>
Friend NotInheritable Class AvcStatReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "SalariiH"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcStatSet
        Try
            Dim k_result As New AvcStatSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    ReadHeaders(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_result)
                    ReadRows(k_context.ReadLog, k_cn, k_unit.IdUnitate, "Salarii", "ANG", "IDS", "IDS", k_result)
                    ReadRows(k_context.ReadLog, k_cn, k_unit.IdUnitate, "SalariiVA", "VA", "IDD", "IDVA", k_result)
                    ReadRows(k_context.ReadLog, k_cn, k_unit.IdUnitate, "SalariiPC", "PC", "IDD", "IDPC", k_result)
                    ReadRows(k_context.ReadLog, k_cn, k_unit.IdUnitate, "SalariiPN", "PN", "IDD", "IDPN", k_result)
                    ReadEdusal(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_result)
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcStatReader.Read", ex)
            Throw
        End Try
    End Function

    ' The table as the file spells it, or Nothing (noted) when the file does not have it.
    Private Shared Function Resolve(k_cn As OleDbConnection, k_unit As Integer, k_name As String, k_result As AvcStatSet) As String
        Dim k_table As String = AccessSchema.ResolveTableName(k_cn, k_name)
        If k_table Is Nothing Then k_result.MissingTables.Add((k_unit, k_name))
        Return k_table
    End Function

    Private Shared Sub ReadHeaders(k_log As AvcReadLog, k_cn As OleDbConnection, k_unit As Integer, k_result As AvcStatSet)
        Dim k_table As String = Resolve(k_cn, k_unit, AccessTable, k_result)
        If k_table Is Nothing Then Return
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, AccessTable, {"IdSalarii", "LunaAn", "Forma", "Explicatie", "Cap", "Zec2", "DTQ"}, k_result)
            While k_reader.Read()
                Dim k_zec As Object = k_reader.ValueOrMissing("Zec2")
                k_result.Headers.Add(New AvcStatHeaderRow() With {
                    .IdUnitate = k_unit, .IdSalarii = Number(k_reader.ValueOrMissing("IdSalarii")),
                    .LunaAn = AvcSql.AsText(k_reader.ValueOrMissing("LunaAn")), .Forma = AvcSql.AsText(k_reader.ValueOrMissing("Forma")),
                    .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")), .Cap = AvcSql.AsText(k_reader.ValueOrMissing("Cap")),
                    .Zec2 = If(k_zec Is Nothing OrElse k_zec Is DBNull.Value, CType(Nothing, Boolean?), AvcSalReader.AsFlag(k_zec)),
                    .Dtq = Moment(k_reader.ValueOrMissing("DTQ")), .SourceRow = k_reader.Row()})
            End While
        End Using
    End Sub

    Private Shared Sub ReadRows(k_log As AvcReadLog, k_cn As OleDbConnection, k_unit As Integer, k_name As String, k_fel As String,
                                k_articleColumn As String, k_idColumn As String, k_result As AvcStatSet)
        Dim k_table As String = Resolve(k_cn, k_unit, k_name, k_result)
        If k_table Is Nothing Then Return
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            Dim k_columns As New List(Of String) From {"IdSalarii", k_articleColumn, "Explicatie", "ContD", "PartD", "ContC", "PartC", "Valoare", "DTQ"}
            If k_idColumn <> k_articleColumn Then k_columns.Add(k_idColumn)
            If k_fel <> "VA" Then k_columns.Add("Clsf")
            If k_fel = "PC" Then k_columns.Add("IDVAA")
            If k_fel = "ANG" Then k_columns.AddRange({"LunaAn", "Forma"})
            CheckMissing(k_reader, k_name, k_columns, k_result)
            While k_reader.Read()
                Dim k_row As New AvcStatRow() With {
                    .IdUnitate = k_unit, .Fel = k_fel, .IdSalarii = Number(k_reader.ValueOrMissing("IdSalarii")),
                    .IdArticol = AvcSalReader.AsLong(k_reader.ValueOrMissing(k_articleColumn)),
                    .Idx = AvcSalReader.AsLong(k_reader.ValueOrMissing(k_idColumn)),
                    .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")),
                    .ContD = AvcSql.AsText(k_reader.ValueOrMissing("ContD")), .PartD = AvcSql.AsText(k_reader.ValueOrMissing("PartD")),
                    .ContC = AvcSql.AsText(k_reader.ValueOrMissing("ContC")), .PartC = AvcSql.AsText(k_reader.ValueOrMissing("PartC")),
                    .Dtq = Moment(k_reader.ValueOrMissing("DTQ")), .SourceRow = k_reader.Row()}
                If k_fel <> "VA" Then k_row.IdClsfAccess = Number(k_reader.ValueOrMissing("Clsf"))
                If k_fel = "PC" Then k_row.IdVaa = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDVAA"))
                If k_fel = "ANG" Then
                    k_row.LunaAn = AvcSql.AsText(k_reader.ValueOrMissing("LunaAn"))
                    k_row.Forma = AvcSql.AsText(k_reader.ValueOrMissing("Forma"))
                End If
                Dim k_bad As Boolean = False
                k_row.Valoare = Amount(k_reader.ValueOrMissing("Valoare"), k_bad)
                k_row.BadValue = k_bad
                k_result.Rows.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadEdusal(k_log As AvcReadLog, k_cn As OleDbConnection, k_unit As Integer, k_result As AvcStatSet)
        Dim k_table As String = Resolve(k_cn, k_unit, "SalariiED", k_result)
        If k_table Is Nothing Then Return
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "SalariiED", {"IDSALEDU", "IdSalarii", "IDD", "IDVA", "IDPC", "IdClsf", "NrDoc", "Data", "ContP", "CUIB", "DenB",
                                                 "ContB", "Suma", "Explicatie"}, k_result)
            While k_reader.Read()
                Dim k_row As New AvcStatEdusalRow() With {
                    .IdUnitate = k_unit, .IdEdusal = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDSALEDU")),
                    .IdSalarii = Number(k_reader.ValueOrMissing("IdSalarii")), .IdArticol = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDD")),
                    .IdVa = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDVA")), .IdPc = AvcSalReader.AsLong(k_reader.ValueOrMissing("IDPC")),
                    .IdClsfAccess = Number(k_reader.ValueOrMissing("IdClsf")),
                    .NrDoc = AvcSql.AsText(k_reader.ValueOrMissing("NrDoc")), .DataOp = Moment(k_reader.ValueOrMissing("Data")),
                    .ContP = AvcSql.AsText(k_reader.ValueOrMissing("ContP")), .CuiB = AvcSql.AsText(k_reader.ValueOrMissing("CUIB")),
                    .DenB = AvcSql.AsText(k_reader.ValueOrMissing("DenB")), .ContB = AvcSql.AsText(k_reader.ValueOrMissing("ContB")),
                    .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")), .SourceRow = k_reader.Row()}
                Dim k_bad As Boolean = False
                k_row.Suma = Amount(k_reader.ValueOrMissing("Suma"), k_bad)
                k_row.BadValue = k_bad
                k_result.Edusal.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub CheckMissing(k_reader As AvcAccessReader, k_table As String, k_columns As IEnumerable(Of String), k_result As AvcStatSet)
        For Each k_column In k_columns
            If Not k_reader.HasColumn(k_column) Then
                Dim k_label As String = k_table & "." & k_column
                If Not k_result.MissingColumns.Contains(k_label) Then k_result.MissingColumns.Add(k_label)
            End If
        Next
    End Sub

    ' ── cell values ─────────────────────────────────────────────────────────────

    ' A whole number; 0 when the cell is empty or does not hold one (the checks then refuse the row).
    Private Shared Function Number(k_value As Object) As Integer
        Dim k_long As Long = AvcSalReader.AsLong(k_value)
        Return If(k_long < Integer.MinValue OrElse k_long > Integer.MaxValue, 0, CInt(k_long))
    End Function

    ' The amount as it is, never rounded; Nothing when the cell is empty. k_bad: not a number, or more than two decimals.
    Private Shared Function Amount(k_value As Object, ByRef k_bad As Boolean) As Decimal?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        Dim k_text As String = AvcSql.AsText(k_value)
        If k_text.Length = 0 Then Return Nothing
        Dim k_number As Decimal
        If Not Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_number) Then
            k_bad = True
            Return Nothing
        End If
        ' A Double carries noise far below a thousandth of a ban; only a real third decimal is refused.
        If Math.Abs(k_number - Math.Round(k_number, 2, MidpointRounding.AwayFromZero)) > 0.000001D Then k_bad = True
        Return Math.Round(k_number, 2, MidpointRounding.AwayFromZero)
    End Function

    Private Shared Function Moment(k_value As Object) As Date?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Date Then Return DirectCast(k_value, Date)
        Dim k_date As Date
        If Date.TryParse(AvcSql.AsText(k_value), CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then Return k_date
        Return Nothing
    End Function

End Class
