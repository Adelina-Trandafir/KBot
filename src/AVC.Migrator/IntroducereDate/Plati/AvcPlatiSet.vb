Imports System.Data.OleDb
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports KBot.Common

' Slice AV02-02 (migration): what the Access tables PlatiFacturi, OPuri and OPME of the ticked units hold, read into memory, plus the two flags that make the setting
' PlajaComunaOPuri (the row _OP9 of Scheme, column C6, and LEGUNIT.OP). The history is moved AS IT IS. Slice ME01-44: no amount or number is
' filled in or rounded; a row that cannot be taken as it is is noted in BadRows and stops the migration.

''' <summary>One allocation of a payment on an invoice (Access PlatiFacturi).</summary>
Friend NotInheritable Class AvcAlocareRow
    Public Property IdUnitate As Integer
    Public Property Id As Integer
    Public Property IdPlata As Integer?
    Public Property IdFactura As Integer?
    Public Property IdFacturaAA As Integer?
    ''' <summary>Slice ME01-44: Access <c>IDOP</c> as it is (not the order of the allocation).</summary>
    Public Property IdOp As Integer?
    ''' <summary>Slice ME01-44: Access <c>OP</c>, the number of the order as saved with the allocation.</summary>
    Public Property NrOp As Integer?
    ''' <summary>Slice ME01-44: Access <c>ValoareOP</c>; Nothing = empty cell.</summary>
    Public Property ValoareOp As Decimal?
    ''' <summary>Slice ME01-44: Access <c>CodP</c>, the partner code.</summary>
    Public Property CodPartener As String = String.Empty
    Public Property ValoarePlata As Decimal
    Public Property ValoareFactura As Decimal
    Public Property Platit As Decimal
    Public Property Diferenta As Decimal
    Public Property DataPlata As Date?
    Public Property DtDoc As Date?
    Public Property NrDoc As String = String.Empty
    Public Property NrAl As Integer?
    Public Property Numerar As Boolean
    Public Property AlteDetalii As String = String.Empty
    Public Property Dtq As Date?
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One order of payment (Access OPuri).</summary>
Friend NotInheritable Class AvcOpRow
    Public Property IdUnitate As Integer
    Public Property IdOp As Integer
    Public Property IdOpme As Integer?
    Public Property Oper As Integer?
    Public Property NrOp As Integer?
    ''' <summary>Slice ME01-46: True when <see cref="NrOp"/> was empty in Access and the special rule gave it (see <c>AvcPlatiReader.FillNumbersFromRange</c>).</summary>
    Public Property NrOpFromRange As Boolean
    Public Property Data As Date?
    Public Property Valoare As Decimal
    Public Property Documente As String = String.Empty
    Public Property CodPartener As String = String.Empty
    Public Property CfPartener As String = String.Empty
    Public Property DenPartener As String = String.Empty
    Public Property ContBeneficiar As String = String.Empty
    Public Property BBic As String = String.Empty
    Public Property CfUnitate As String = String.Empty
    Public Property DenUnitate As String = String.Empty
    Public Property ContUnitate As String = String.Empty
    Public Property PBic As String = String.Empty
    Public Property Explicatie As String = String.Empty
    Public Property CodAngajament As String = String.Empty
    Public Property CodIndicator As String = String.Empty
    Public Property CodProgram As String = String.Empty
    Public Property Auto As Boolean
    Public Property DataIn As Date?
    Public Property Dtq As Date?
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>One header of a multiple order of payment (Access OPME).</summary>
Friend NotInheritable Class AvcOpmeRow
    Public Property IdUnitate As Integer
    Public Property IdOpme As Integer
    Public Property NrOpme As Integer
    Public Property DataDoc As Date?
    Public Property NrRec As Integer
    Public Property Total As Decimal
    Public Property Platitor As String = String.Empty
    Public Property Cif As String = String.Empty
    Public Property Adresa As String = String.Empty
    Public Property Dtq As Date?
    ''' <summary>Slice ME01-40: the Access row this came from.</summary>
    Public Property SourceRow As AvcSourceRow
End Class

''' <summary>The flags of one unit that make the setting PlajaComunaOPuri.</summary>
Friend NotInheritable Class AvcPlajaRow
    Public Property IdUnitate As Integer
    ''' <summary><c>Scheme</c> row <c>_OP9</c>, column <c>C6</c>: the OP numbers are common with other units.</summary>
    Public Property Comuna As Boolean
    ''' <summary>The units whose <c>LEGUNIT.OP</c> is true in this unit's file (they share the range).</summary>
    Public ReadOnly Property Legate As New List(Of Integer)()
    ''' <summary>Slice ME01-40: the <c>Scheme</c> row and every <c>LEGUNIT</c> row of the unit.</summary>
    Public ReadOnly Property Sources As New List(Of AvcSourceRow)()
End Class

Friend NotInheritable Class AvcPlatiSet
    Public ReadOnly Property Alocari As New List(Of AvcAlocareRow)()
    Public ReadOnly Property Opuri As New List(Of AvcOpRow)()
    Public ReadOnly Property Opme As New List(Of AvcOpmeRow)()
    Public ReadOnly Property Plaje As New List(Of AvcPlajaRow)()
    ''' <summary>The ticked units whose file lacks a table the step needs (each also has its entry in <see cref="BadRows"/>).</summary>
    Public ReadOnly Property UnitsWithoutTable As New List(Of Integer)()
    ''' <summary>Slice ME01-44: what cannot be taken from Access as it is. Anything here stops the migration.</summary>
    Public ReadOnly Property BadRows As New List(Of AvcBadRow)()
    Public ReadOnly Property MissingColumns As New List(Of String)()
    ''' <summary>Slice ME01-46: the orders without a number that got one from the range of their document, one text per operation, with the Access rows behind it.</summary>
    Public ReadOnly Property NumberedFromRange As New List(Of (Text As String, Sources As List(Of AvcSourceRow)))()
End Class

''' <summary>Reads PlatiFacturi, OPuri, OPME and the range flags of every ticked unit's file.</summary>
Friend NotInheritable Class AvcPlatiReader

    Private Sub New()
    End Sub

    Public Const AccessTable As String = "PlatiFacturi"

    ''' <summary>Access I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_context As AvcContext) As AvcPlatiSet
        Try
            Dim k_result As New AvcPlatiSet()
            For Each k_unit In k_context.Units
                If Not k_unit.HasUnitFile Then Continue For
                Using k_cn = AccessProvider.Open(k_unit.UnitFilePath, k_context.AccessPassword)
                    Dim k_plati As String = AccessSchema.ResolveTableName(k_cn, "PlatiFacturi")
                    Dim k_opuri As String = AccessSchema.ResolveTableName(k_cn, "OPuri")
                    If k_plati Is Nothing OrElse k_opuri Is Nothing Then
                        k_result.UnitsWithoutTable.Add(k_unit.IdUnitate)
                        Dim k_missing As String = String.Join(", ", {If(k_plati Is Nothing, "PlatiFacturi", Nothing), If(k_opuri Is Nothing, "OPuri", Nothing)}.
                            Where(Function(k_name) k_name IsNot Nothing))
                        k_result.BadRows.Add(New AvcBadRow() With {
                            .IdUnitate = k_unit.IdUnitate, .Reason = "Fișiere Access fără un tabel obligatoriu al plăților", .What = "lipsesc " & k_missing})
                        Continue For
                    End If
                    ReadAllocations(k_context.ReadLog, k_cn, k_plati, k_unit.IdUnitate, k_result)
                    ReadOrders(k_context.ReadLog, k_cn, k_opuri, k_unit.IdUnitate, k_result)
                    FillNumbersFromRange(k_context, k_cn, k_unit.IdUnitate, k_result)
                    Dim k_opme As String = AccessSchema.ResolveTableName(k_cn, "OPME")
                    If k_opme IsNot Nothing Then ReadOpme(k_context.ReadLog, k_cn, k_opme, k_unit.IdUnitate, k_result)
                    ReadRange(k_context.ReadLog, k_cn, k_unit.IdUnitate, k_result)
                End Using
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlatiReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Sub ReadAllocations(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcPlatiSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "PlatiFacturi", {"ID", "IdPlata", "IdFactura", "IdFacturaAA", "IDOP", "OP", "CodP", "ValoarePlata", "ValoareFactura",
                                                    "ValoareOP", "Platit", "Diferenta", "DataPlata", "DtDoc", "NrDoc", "NrAL", "Numerar", "AlteDetalii", "DTQ"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("ID"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "PlatiFacturi: rând fără ID", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcAlocareRow() With {
                    .IdUnitate = k_unit, .Id = k_id.Value, .IdPlata = Pos(k_reader.ValueOrMissing("IdPlata")), .IdFactura = Pos(k_reader.ValueOrMissing("IdFactura")),
                    .IdFacturaAA = Pos(k_reader.ValueOrMissing("IdFacturaAA")), .IdOp = KeptNumber(k_reader, "IDOP", k_wrong),
                    .NrOp = KeptNumber(k_reader, "OP", k_wrong), .ValoareOp = KeptAmount(k_reader, "ValoareOP", k_wrong),
                    .CodPartener = AvcSql.AsText(k_reader.ValueOrMissing("CodP")),
                    .ValoarePlata = Needed(k_reader, "ValoarePlata", k_wrong), .ValoareFactura = Needed(k_reader, "ValoareFactura", k_wrong),
                    .Platit = Needed(k_reader, "Platit", k_wrong), .Diferenta = Needed(k_reader, "Diferenta", k_wrong),
                    .DataPlata = Dat(k_reader.ValueOrMissing("DataPlata")), .DtDoc = Dat(k_reader.ValueOrMissing("DtDoc")), .NrDoc = AvcSql.AsText(k_reader.ValueOrMissing("NrDoc")),
                    .NrAl = KeptNumber(k_reader, "NrAL", k_wrong), .Numerar = Yes(k_reader.ValueOrMissing("Numerar")),
                    .AlteDetalii = AvcSql.AsText(k_reader.ValueOrMissing("AlteDetalii")), .Dtq = Dat(k_reader.ValueOrMissing("DTQ")), .SourceRow = k_reader.Row()}
                WrongCells(k_result, k_unit, $"alocarea {k_id.Value.ToString(CultureInfo.InvariantCulture)}", k_wrong, k_row.SourceRow)
                k_result.Alocari.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared Sub ReadOrders(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcPlatiSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "OPuri", {"IDOP", "Oper", "NrOP", "Data", "Valoare", "Explicatie"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("IDOP"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "OPuri: rând fără IDOP", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcOpRow() With {
                    .IdUnitate = k_unit, .IdOp = k_id.Value, .IdOpme = Pos(k_reader.ValueOrMissing("IDOPME")), .Oper = Pos(k_reader.ValueOrMissing("Oper")),
                    .NrOp = Pos(k_reader.ValueOrMissing("NrOP")), .Data = Dat(k_reader.ValueOrMissing("Data")), .Valoare = Needed(k_reader, "Valoare", k_wrong),
                    .Documente = AvcSql.AsText(k_reader.ValueOrMissing("DOCUMENTE")), .CodPartener = AvcSql.AsText(k_reader.ValueOrMissing("CodPartener")),
                    .CfPartener = AvcSql.AsText(k_reader.ValueOrMissing("CFPartener")), .DenPartener = AvcSql.AsText(k_reader.ValueOrMissing("DenPartener")),
                    .ContBeneficiar = AvcSql.AsText(k_reader.ValueOrMissing("ContBeneficiar")), .BBic = AvcSql.AsText(k_reader.ValueOrMissing("bBIC")),
                    .CfUnitate = AvcSql.AsText(k_reader.ValueOrMissing("CFUnitate")), .DenUnitate = AvcSql.AsText(k_reader.ValueOrMissing("DenUnitate")),
                    .ContUnitate = AvcSql.AsText(k_reader.ValueOrMissing("ContUnitate")), .PBic = AvcSql.AsText(k_reader.ValueOrMissing("pBIC")),
                    .Explicatie = AvcSql.AsText(k_reader.ValueOrMissing("Explicatie")), .CodAngajament = AvcSql.AsText(k_reader.ValueOrMissing("CodAngajament")),
                    .CodIndicator = AvcSql.AsText(k_reader.ValueOrMissing("CodIndicator")), .CodProgram = AvcSql.AsText(k_reader.ValueOrMissing("CodProgram")),
                    .Auto = Yes(k_reader.ValueOrMissing("Auto")), .DataIn = Dat(k_reader.ValueOrMissing("DataIN")), .Dtq = Dat(k_reader.ValueOrMissing("DTQ")),
                    .SourceRow = k_reader.Row()}
                WrongCells(k_result, k_unit, $"ordinul cu IDOP {k_id.Value.ToString(CultureInfo.InvariantCulture)}", k_wrong, k_row.SourceRow)
                k_result.Opuri.Add(k_row)
            End While
        End Using
    End Sub

    Private Shared ReadOnly NumberRange As New Regex("^\s*([0-9]+)\s*-\s*([0-9]+)\s*$", RegexOptions.CultureInvariant)

    ''' <summary>
    ''' Slice ME01-46, special rule (operator): orders that have NO number but an operation (<c>OPuri.Oper</c> = <c>Oper.IdOperatie</c>) get one when the document of that
    ''' operation (<c>Oper.IdDocument</c> = <c>Documente.IdDocument</c>) has <c>NumarDocument</c> = «first - last» and the range holds exactly as many numbers
    ''' (last - first + 1) as <c>OPuri</c> has rows for that operation. The numbers are given in the order of <c>IDOP</c> ASC. Only when EVERY order of the
    ''' operation has no number; anything else stays as it is (and is refused as before). Access I/O: logs and rethrows.
    ''' </summary>
    Private Shared Sub FillNumbersFromRange(k_context As AvcContext, k_cn As OleDbConnection, k_unit As Integer, k_result As AvcPlatiSet)
        Try
            Dim k_groups = k_result.Opuri.Where(Function(k_o) k_o.IdUnitate = k_unit AndAlso k_o.Oper.HasValue).GroupBy(Function(k_o) k_o.Oper.Value).
                Where(Function(k_g) k_g.All(Function(k_o) Not k_o.NrOp.HasValue)).ToList()
            If k_groups.Count = 0 Then Return
            Dim k_operTable As String = AccessSchema.ResolveTableName(k_cn, "Oper")
            Dim k_docTable As String = AccessSchema.ResolveTableName(k_cn, "Documente")
            If k_operTable Is Nothing OrElse k_docTable Is Nothing Then Return

            Dim k_wanted As New HashSet(Of Integer)(k_groups.Select(Function(k_g) k_g.Key))
            Dim k_documentOf As New Dictionary(Of Integer, Integer)()
            Using k_reader = AvcAccessReader.OpenColumns(k_context.ReadLog, k_cn, k_unit, k_operTable, {"IdOperatie", "IdDocument"})
                While k_reader.Read()
                    Dim k_id = Int(k_reader.ValueOrMissing("IdOperatie"))
                    Dim k_doc = Int(k_reader.ValueOrMissing("IdDocument"))
                    If k_id.HasValue AndAlso k_doc.HasValue AndAlso k_wanted.Contains(k_id.Value) Then k_documentOf(k_id.Value) = k_doc.Value
                End While
            End Using
            Dim k_numberOf As New Dictionary(Of Integer, (Text As String, Source As AvcSourceRow))()
            Dim k_docsWanted As New HashSet(Of Integer)(k_documentOf.Values)
            Using k_reader = AvcAccessReader.OpenColumns(k_context.ReadLog, k_cn, k_unit, k_docTable, {"IdDocument", "NumarDocument"})
                While k_reader.Read()
                    Dim k_id = Int(k_reader.ValueOrMissing("IdDocument"))
                    If k_id.HasValue AndAlso k_docsWanted.Contains(k_id.Value) Then k_numberOf(k_id.Value) = (AvcSql.AsText(k_reader.ValueOrMissing("NumarDocument")), k_reader.Row())
                End While
            End Using

            For Each k_group In k_groups
                Dim k_documentId As Integer
                Dim k_document As (Text As String, Source As AvcSourceRow) = (String.Empty, Nothing)
                If Not k_documentOf.TryGetValue(k_group.Key, k_documentId) OrElse Not k_numberOf.TryGetValue(k_documentId, k_document) Then Continue For
                Dim k_match = NumberRange.Match(k_document.Text)
                If Not k_match.Success Then Continue For
                Dim k_first As Long = Long.Parse(k_match.Groups(1).Value, CultureInfo.InvariantCulture)
                Dim k_last As Long = Long.Parse(k_match.Groups(2).Value, CultureInfo.InvariantCulture)
                Dim k_orders = k_group.OrderBy(Function(k_o) k_o.IdOp).ToList()
                If k_last < k_first OrElse k_last > Integer.MaxValue OrElse k_last - k_first + 1 <> k_orders.Count Then Continue For
                For k_index As Integer = 0 To k_orders.Count - 1
                    k_orders(k_index).NrOp = CInt(k_first) + k_index
                    k_orders(k_index).NrOpFromRange = True
                Next
                Dim k_sources As New List(Of AvcSourceRow) From {k_document.Source}
                k_sources.AddRange(k_orders.Select(Function(k_o) k_o.SourceRow))
                k_result.NumberedFromRange.Add(($"unitatea {k_context.UnitLabel(k_unit)}, operația {k_group.Key.ToString(CultureInfo.InvariantCulture)}, documentul «{k_document.Text.Trim()}»: " &
                                                $"{k_orders.Count.ToString(CultureInfo.InvariantCulture)} ordine (IDOP {k_orders(0).IdOp.ToString(CultureInfo.InvariantCulture)}–{k_orders(k_orders.Count - 1).IdOp.ToString(CultureInfo.InvariantCulture)}) " &
                                                $"primesc numerele {k_first.ToString(CultureInfo.InvariantCulture)}–{k_last.ToString(CultureInfo.InvariantCulture)}", k_sources))
            Next
        Catch ex As Exception
            GlobalErrorLog.Write("AvcPlatiReader.FillNumbersFromRange", ex)
            Throw
        End Try
    End Sub

    Private Shared Sub ReadOpme(k_log As AvcReadLog, k_cn As OleDbConnection, k_table As String, k_unit As Integer, k_result As AvcPlatiSet)
        Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_table)
            CheckMissing(k_reader, "OPME", {"IDOPME", "NrOPME", "NrRec", "TOTAL"}, k_result)
            While k_reader.Read()
                Dim k_id = Int(k_reader.ValueOrMissing("IDOPME"))
                If Not k_id.HasValue Then
                    NoNumber(k_result, k_unit, "OPME: rând fără IDOPME", k_reader.Row())
                    Continue While
                End If
                Dim k_wrong As New List(Of String)()
                Dim k_row As New AvcOpmeRow() With {
                    .IdUnitate = k_unit, .IdOpme = k_id.Value, .NrOpme = NeededNumber(k_reader, "NrOPME", k_wrong), .DataDoc = Dat(k_reader.ValueOrMissing("DataDoc")),
                    .NrRec = NeededNumber(k_reader, "NrRec", k_wrong), .Total = Needed(k_reader, "TOTAL", k_wrong), .Platitor = AvcSql.AsText(k_reader.ValueOrMissing("Platitor")),
                    .Cif = AvcSql.AsText(k_reader.ValueOrMissing("CIF")), .Adresa = AvcSql.AsText(k_reader.ValueOrMissing("Adresa")), .Dtq = Dat(k_reader.ValueOrMissing("DTQ")),
                    .SourceRow = k_reader.Row()}
                WrongCells(k_result, k_unit, $"OPME cu IDOPME {k_id.Value.ToString(CultureInfo.InvariantCulture)}", k_wrong, k_row.SourceRow)
                k_result.Opme.Add(k_row)
            End While
        End Using
    End Sub

    ' ── slice ME01-44: cells that must arrive as they are ───────────────────────

    Private Shared Sub NoNumber(k_result As AvcPlatiSet, k_unit As Integer, k_what As String, k_source As AvcSourceRow)
        k_result.BadRows.Add(New AvcBadRow() With {.IdUnitate = k_unit, .Reason = "Rânduri fără număr de identificare", .What = k_what, .Source = k_source})
    End Sub

    Private Shared Sub WrongCells(k_result As AvcPlatiSet, k_unit As Integer, k_what As String, k_wrong As List(Of String), k_source As AvcSourceRow)
        If k_wrong.Count = 0 Then Return
        k_result.BadRows.Add(New AvcBadRow() With {
            .IdUnitate = k_unit, .Reason = "Sumă sau număr gol ori care nu se poate aduce exact", .What = $"{k_what}: {String.Join(", ", k_wrong)}", .Source = k_source})
    End Sub

    ' An amount that must be there; empty or unreadable is named in k_wrong.
    Private Shared Function Needed(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Decimal
        Dim k_bad As Boolean = False
        Dim k_value As Decimal? = AvcCells.Amount(k_reader.ValueOrMissing(k_column), k_bad)
        If k_bad OrElse Not k_value.HasValue Then k_wrong.Add(k_column)
        Return k_value.GetValueOrDefault()
    End Function

    ' An amount that may be empty (it stays empty); unreadable is named in k_wrong.
    Private Shared Function KeptAmount(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Decimal?
        Dim k_bad As Boolean = False
        Dim k_value As Decimal? = AvcCells.Amount(k_reader.ValueOrMissing(k_column), k_bad)
        If k_bad Then k_wrong.Add(k_column)
        Return k_value
    End Function

    ' A whole number that must be there.
    Private Shared Function NeededNumber(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Integer
        Dim k_value As Integer? = KeptNumber(k_reader, k_column, k_wrong)
        If Not k_value.HasValue AndAlso Not k_wrong.Contains(k_column) Then k_wrong.Add(k_column)
        Return k_value.GetValueOrDefault()
    End Function

    ' A whole number as it is (0 stays 0, empty stays empty); anything else in the cell is named in k_wrong.
    Private Shared Function KeptNumber(k_reader As AvcAccessReader, k_column As String, k_wrong As List(Of String)) As Integer?
        Dim k_text As String = AvcSql.AsText(k_reader.ValueOrMissing(k_column))
        If k_text.Length = 0 Then Return Nothing
        Dim k_number As Decimal
        If Not Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_number) OrElse
           k_number <> Math.Truncate(k_number) OrElse k_number < Integer.MinValue OrElse k_number > Integer.MaxValue Then
            k_wrong.Add(k_column)
            Return Nothing
        End If
        Return CInt(k_number)
    End Function

    ' The range flags: Scheme row _OP9, column C6 (copied by Access into LEGUNIT.OP of every linked unit) and the LEGUNIT rows with OP true. A file without them means OFF.
    Private Shared Sub ReadRange(k_log As AvcReadLog, k_cn As OleDbConnection, k_unit As Integer, k_result As AvcPlatiSet)
        Dim k_row As New AvcPlajaRow() With {.IdUnitate = k_unit}
        Dim k_scheme As String = AccessSchema.ResolveTableName(k_cn, "Scheme")
        If k_scheme IsNot Nothing Then
            Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_scheme)
                While k_reader.Read()
                    If String.Equals(AvcSql.AsText(k_reader.ValueOrMissing("NumeForm")), "_OP9", StringComparison.OrdinalIgnoreCase) Then
                        k_row.Sources.Add(k_reader.Row())
                        Dim k_flag = Int(k_reader.ValueOrMissing("C6"))
                        k_row.Comuna = k_flag.HasValue AndAlso k_flag.Value <> 0
                    End If
                End While
            End Using
        End If
        Dim k_leg As String = AccessSchema.ResolveTableName(k_cn, "LEGUNIT")
        If k_leg IsNot Nothing Then
            Using k_reader = AvcAccessReader.Open(k_log, k_cn, k_unit, k_leg)
                While k_reader.Read()
                    k_row.Sources.Add(k_reader.Row())
                    Dim k_id = Int(k_reader.ValueOrMissing("IdUnitate"))
                    If k_id.HasValue AndAlso Yes(k_reader.ValueOrMissing("OP")) Then k_row.Legate.Add(k_id.Value)
                End While
            End Using
        End If
        k_result.Plaje.Add(k_row)
    End Sub

    Private Shared Sub CheckMissing(k_reader As AvcAccessReader, k_table As String, k_columns As String(), k_result As AvcPlatiSet)
        For Each k_column In k_columns
            If Not k_reader.HasColumn(k_column) Then
                Dim k_label As String = k_table & "." & k_column
                If Not k_result.MissingColumns.Contains(k_label) Then k_result.MissingColumns.Add(k_label)
            End If
        Next
    End Sub

    ' ── cell values ─────────────────────────────────────────────────────────────

    Private Shared Function Int(k_value As Object) As Integer?
        Dim k_parsed As Integer
        If k_value IsNot Nothing AndAlso k_value IsNot DBNull.Value AndAlso
           Integer.TryParse(AvcSql.AsText(k_value), NumberStyles.Integer, CultureInfo.InvariantCulture, k_parsed) Then Return k_parsed
        If k_value IsNot Nothing AndAlso k_value IsNot DBNull.Value Then
            Dim k_double As Double
            If Double.TryParse(AvcSql.AsText(k_value), NumberStyles.Float, CultureInfo.InvariantCulture, k_double) Then Return CInt(Math.Round(k_double))
        End If
        Return Nothing
    End Function

    ' A positive number, or Nothing (Access writes 0 for "none").
    Private Shared Function Pos(k_value As Object) As Integer?
        Dim k_number = Int(k_value)
        Return If(k_number.HasValue AndAlso k_number.Value > 0, k_number, Nothing)
    End Function

    Private Shared Function Dat(k_value As Object) As Date?
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return Nothing
        If TypeOf k_value Is Date Then Return DirectCast(k_value, Date)
        Dim k_date As Date
        If Date.TryParse(AvcSql.AsText(k_value), CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then Return k_date
        Return Nothing
    End Function

    Private Shared Function Yes(k_value As Object) As Boolean
        If k_value Is Nothing OrElse k_value Is DBNull.Value Then Return False
        If TypeOf k_value Is Boolean Then Return DirectCast(k_value, Boolean)
        Dim k_text As String = AvcSql.AsText(k_value)
        Return String.Equals(k_text, "-1", StringComparison.Ordinal) OrElse String.Equals(k_text, "1", StringComparison.Ordinal) OrElse
               String.Equals(k_text, "True", StringComparison.OrdinalIgnoreCase)
    End Function

End Class
