Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

' Slice AV04-01: the rows and the reader of the salary templates, moved out of AvcSablonSalariiStep.vb (file size).

''' <summary>One line of the Access <c>DefaSalariiVA</c> (retention), <c>DefaSalariiPC</c> (virament) or <c>DefaSalariiPN</c> (cash payment).</summary>
Friend NotInheritable Class AvcSalLinieRow
    ''' <summary>RETINERE, VIRAMENT or NUMERAR.</summary>
    Public Property Tip As String = String.Empty
    ''' <summary>The Access key of the line (IDVA, IDPC, IDPN).</summary>
    Public Property IdAccess As Long
    ''' <summary>For a virament: the Access <c>IDVA</c> of the retention it pays (IDVAA); 0 = none.</summary>
    Public Property IdParinteAccess As Long
    Public Property Explicatie As String = String.Empty
    Public Property ContD As String = String.Empty
    Public Property PartD As String = String.Empty
    Public Property ContC As String = String.Empty
    Public Property PartC As String = String.Empty
    Public Property CM As Boolean
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One article of the Access <c>DefaSalarii</c> with its lines.</summary>
Friend NotInheritable Class AvcSalArticolRow
    Public Property IdUnitate As Integer
    ''' <summary>The Access key of the article (IDS).</summary>
    Public Property Ids As Long
    Public Property Clsf As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property ContD As String = String.Empty
    Public Property PartD As String = String.Empty
    Public Property ContC As String = String.Empty
    Public Property PartC As String = String.Empty
    ''' <summary>The chapter the article was defined for (65.01 ...).</summary>
    Public Property Cap As String = String.Empty
    Public ReadOnly Property Linii As New List(Of AvcSalLinieRow)()
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>Slice ME10-01: the identity of one row of the four template tables, kept for EVERY row (hidden and orphan ones too).</summary>
Friend NotInheritable Class AvcSalCatalogRow
    Public Property IdUnitate As Integer
    ''' <summary>ANG, VA, PC or PN, as the pay rolls name the kinds.</summary>
    Public Property Fel As String = String.Empty
    ''' <summary>IDS, IDVA, IDPC or IDPN.</summary>
    Public Property Id As Long
    ''' <summary>The article: IDS of an article, IDD of a line.</summary>
    Public Property IdArticol As Long
    ''' <summary>Articles only.</summary>
    Public Property Clsf As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property Hidden As Boolean
End Class

''' <summary>Everything read from the Access salary-template tables of the ticked units.</summary>
Friend NotInheritable Class AvcSalSet
    ''' <summary>Slice ME10-01: every template row, to say why one is not brought.</summary>
    Public ReadOnly Property Catalog As New List(Of AvcSalCatalogRow)()
    ''' <summary>Slice ME10-01: True when this reading filled <see cref="Catalog"/>; a saved reading older than the slice leaves it False.</summary>
    Public Property HasCatalog As Boolean
    Public ReadOnly Property Rows As New List(Of AvcSalArticolRow)()
    Public ReadOnly Property UnitsWithoutTable As New List(Of Integer)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
    ''' <summary>Rows marked hidden in Access (the soft delete): not migrated.</summary>
    Public Property HiddenRows As Integer
    ''' <summary>Slice ME01-46: every <c>IDVA</c> the <c>DefaSalariiVA</c> of a unit holds, hidden or under another article too; a virament whose <c>IDVAA</c> is in none of them points at nothing.</summary>
    Public ReadOnly Property AllRetentions As New HashSet(Of (IdUnitate As Integer, IdVa As Long))()
    ''' <summary>Slice ME01-39: the pay-roll rows Access holds on article 10.03.06 (one text per unit and table); any = the migration stops.</summary>
    Public ReadOnly Property SpecialPayroll As New List(Of (IdUnitate As Integer, Text As String, Sources As List(Of AvcSourceRow)))()
End Class

''' <summary>Reads <c>DefaSalarii</c> + <c>DefaSalariiVA</c> + <c>DefaSalariiPC</c> + <c>DefaSalariiPN</c> of every ticked unit's file.</summary>
Friend NotInheritable Class AvcSalReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "DefaSalarii"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcSalSet
        Try
            Dim k_result As New AvcSalSet() With {.HasCatalog = True}
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_articles = AccessSchema.ResolveTableName(k_cn, AccessTable)
                    Dim k_va = AccessSchema.ResolveTableName(k_cn, "DefaSalariiVA")
                    Dim k_pc = AccessSchema.ResolveTableName(k_cn, "DefaSalariiPC")
                    Dim k_pn = AccessSchema.ResolveTableName(k_cn, "DefaSalariiPN")
                    If k_articles Is Nothing OrElse k_va Is Nothing OrElse k_pc Is Nothing OrElse k_pn Is Nothing Then
                        k_result.UnitsWithoutTable.Add(k_unit.IdUnitate)
                        Continue For
                    End If
                    Dim k_byIds As New Dictionary(Of Long, AvcSalArticolRow)()
                    Using k_reader = AvcAccessReader.Open(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_articles)
                        CheckColumns(k_reader, {"IDS", "Clsf", "Explicatie", "ContD", "PartD", "ContC", "PartC", "Cap"}, k_result)
                        While k_reader.Read()
                            Dim k_ids As Long = AsLong(k_reader.ValueOrMissing("IDS"))
                            If k_ids = 0 OrElse k_byIds.ContainsKey(k_ids) Then Continue While
                            k_result.Catalog.Add(New AvcSalCatalogRow() With {
                                .IdUnitate = k_unit.IdUnitate, .Fel = "ANG", .Id = k_ids, .IdArticol = k_ids,
                                .Clsf = AvcSql.AsText(k_reader.ValueOrMissing("Clsf")), .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")),
                                .Hidden = AsFlag(k_reader.ValueOrMissing("Ascuns"))})
                            If AsFlag(k_reader.ValueOrMissing("Ascuns")) Then
                                k_result.HiddenRows += 1
                                Continue While
                            End If
                            Dim k_row As New AvcSalArticolRow() With {
                                .IdUnitate = k_unit.IdUnitate, .Ids = k_ids,
                                .Clsf = AvcSql.AsText(k_reader.ValueOrMissing("Clsf")), .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")),
                                .ContD = AvcSql.AsText(k_reader.ValueOrMissing("ContD")), .PartD = AvcSql.AsText(k_reader.ValueOrMissing("PartD")),
                                .ContC = AvcSql.AsText(k_reader.ValueOrMissing("ContC")), .PartC = AvcSql.AsText(k_reader.ValueOrMissing("PartC")),
                                .Cap = AvcSql.AsText(k_reader.ValueOrMissing("Cap")),
                                .SourceRow = k_reader.Row()}
                            k_byIds(k_ids) = k_row
                            k_result.Rows.Add(k_row)
                        End While
                    End Using
                    ReadLines(k_context.ReadLog, k_cn, k_va, "RETINERE", "IDVA", k_unit.IdUnitate, k_byIds, k_result)
                    ReadLines(k_context.ReadLog, k_cn, k_pc, "VIRAMENT", "IDPC", k_unit.IdUnitate, k_byIds, k_result)
                    ReadLines(k_context.ReadLog, k_cn, k_pn, "NUMERAR", "IDPN", k_unit.IdUnitate, k_byIds, k_result)
                    For Each k_payroll In AvcSal100306.ReadPayrollRows(k_context.ReadLog, k_cn, k_unit.IdUnitate)
                        k_result.SpecialPayroll.Add((k_unit.IdUnitate, k_payroll.Text, k_payroll.Sources))
                    Next
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSalReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Sub ReadLines(k_log As AvcReadLog, k_cn As System.Data.OleDb.OleDbConnection, k_table As String, k_tip As String, k_idColumn As String, k_idUnitate As Integer, k_byIds As Dictionary(Of Long, AvcSalArticolRow), k_result As AvcSalSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_idUnitate, k_table)
            Dim k_columns As New List(Of String) From {k_idColumn, "IDD", "Explicatie", "ContD", "PartD", "ContC", "PartC"}
            If k_tip = "VIRAMENT" Then k_columns.Add("IDVAA")
            CheckColumns(k_reader, k_columns, k_result)
            While k_reader.Read()
                If k_tip = "RETINERE" Then k_result.AllRetentions.Add((k_idUnitate, AsLong(k_reader.ValueOrMissing(k_idColumn))))
                k_result.Catalog.Add(New AvcSalCatalogRow() With {
                    .IdUnitate = k_idUnitate, .Fel = If(k_tip = "RETINERE", "VA", If(k_tip = "VIRAMENT", "PC", "PN")),
                    .Id = AsLong(k_reader.ValueOrMissing(k_idColumn)), .IdArticol = AsLong(k_reader.ValueOrMissing("IDD")),
                    .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")), .Hidden = AsFlag(k_reader.ValueOrMissing("Ascuns"))})
                Dim k_article As AvcSalArticolRow = Nothing
                If Not k_byIds.TryGetValue(AsLong(k_reader.ValueOrMissing("IDD")), k_article) Then Continue While
                If AsFlag(k_reader.ValueOrMissing("Ascuns")) Then
                    k_result.HiddenRows += 1
                    Continue While
                End If
                k_article.Linii.Add(New AvcSalLinieRow() With {
                    .Tip = k_tip, .IdAccess = AsLong(k_reader.ValueOrMissing(k_idColumn)),
                    .IdParinteAccess = If(k_tip = "VIRAMENT", AsLong(k_reader.ValueOrMissing("IDVAA")), 0),
                    .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")),
                    .ContD = AvcSql.AsText(k_reader.ValueOrMissing("ContD")), .PartD = AvcSql.AsText(k_reader.ValueOrMissing("PartD")),
                    .ContC = AvcSql.AsText(k_reader.ValueOrMissing("ContC")), .PartC = AvcSql.AsText(k_reader.ValueOrMissing("PartC")),
                    .CM = k_tip <> "NUMERAR" AndAlso AsFlag(k_reader.ValueOrMissing("CM")),
                    .SourceRow = k_reader.Row()})
            End While
        End Using
    End Sub

    Private Shared Sub CheckColumns(k_reader As AvcAccessReader, k_columns As IEnumerable(Of String), k_result As AvcSalSet)
        For Each k_column In k_columns
            If Not k_reader.HasColumn(k_column) AndAlso Not k_result.MissingColumns.Contains(k_column) Then
                k_result.MissingColumns.Add(k_column)
            End If
        Next
    End Sub

    Friend Shared Function AsLong(k_value As Object) As Long
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return 0
        Try
            Return Convert.ToInt64(k_value, CultureInfo.InvariantCulture)
        Catch ex As Exception When TypeOf ex Is FormatException OrElse TypeOf ex Is InvalidCastException OrElse TypeOf ex Is OverflowException
            GlobalErrorLog.Write("AvcSalReader.AsLong", ex)
            Return 0
        End Try
    End Function

    ' Access Yes/No (-1 / 0), a real Boolean, or the words Da / Nu.
    Friend Shared Function AsFlag(k_value As Object) As Boolean
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return False
        If TypeOf k_value Is Boolean Then Return DirectCast(k_value, Boolean)
        Dim k_text As String = AvcSql.AsText(k_value)
        If k_text.Length = 0 Then Return False
        If String.Equals(k_text, "da", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(k_text, "true", StringComparison.OrdinalIgnoreCase) Then Return True
        Dim k_number As Long
        If Long.TryParse(k_text, NumberStyles.Integer, CultureInfo.InvariantCulture, k_number) Then Return k_number <> 0
        Return False
    End Function

End Class
