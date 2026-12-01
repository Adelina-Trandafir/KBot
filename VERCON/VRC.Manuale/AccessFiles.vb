Imports System.Data.OleDb
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Text.Json
Imports Row = VRC.Manuale.ManualeRow

Friend Module AccessFiles
    Private Const DaoAccessFormat As Integer = 128
    Private Const DaoGeneralCollation As String = ";LANGID=0x0409;CP=1252;COUNTRY=0"

    Private ReadOnly SourceColumns As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"Masini", "IdMasina Masina TIP"},
        {"Clienti", "IDC Denumire"},
        {"ComisieNIR", "IdComisie Receptie1 Receptie2 Receptie3 Receptie4"},
        {"TVA", "IdTVA TVA Explicatie"},
        {"Furnizori", "IDF Denumire"},
        {"NR", "ID ZEC"},
        {"Coduri", "CodProdus"},
        {"NIR", "IdIntrare IDF IDFV NrFact Data Numar Valoare DataFc Storno IdStorno FurnizorV"},
        {"Intrari", "ID IdIntrare IdMasina IDComisie IDTVA CodProdus DenumireProdus UM Cant Pret TVA Valoare PUTVA ValoareCUTVA CPV DataSalvare"},
        {"Iesiri_H", "IdBonConsum IDC NumarBC DataBC ValoareBC IdMasina Expl Retur IdRetur"},
        {"Iesiri", "ID IdBonConsum IdIntrare CodProdus Denumire UM Cant PUTVA ValoareCUTVA DataSalvare"},
        {"IntrariIesiri", "IdIntrare IdMasina IdBonConsum IdRetur IdStorno CodProdus CantIntrare CantIesire"}
    }

    Friend Function ReadSource(p_path As String, ByRef p_provider As String) As Dictionary(Of String, List(Of Row))
        Using connection = VrcAccess.OpenReadOnly(p_path, p_provider)
            Dim local As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using tables = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
                For Each entry As Data.DataRow In tables.Rows
                    Dim table = CStr(entry("TABLE_NAME"))
                    Select Case CStr(entry("TABLE_TYPE"))
                        Case "TABLE"
                            local.Add(table)
                        Case "LINK", "PASS-THROUGH"
                            Throw New InvalidDataException($"Tabelul {table} este legat. Alegeți fișierul tz.accdb care conține datele local.")
                    End Select
                Next
            End Using
            Dim missing = SourceColumns.Keys.Where(Function(p_name) Not local.Contains(p_name)).ToArray()
            If missing.Length > 0 OrElse local.Contains("ProduseP") Then
                Dim reasons As New List(Of String)()
                If missing.Length > 0 Then reasons.Add($"Lipsesc tabelele {String.Join(", ", missing)}.")
                If local.Contains("ProduseP") Then reasons.Add("Sursa conține deja ProduseP.")
                Throw New InvalidDataException("Alegeți baza veche de manuale. " & String.Join(" ", reasons))
            End If

            For Each table In {"Cina", "Dejun", "MicDejun", "FeluriMancare", "LABC", "LegBCLA", "ListaAlimente", "Retetar",
                               "OI_Casare", "OI_Predare", "OI_Produse", "OI_Transfer", "ProdusePrimite", "ProduseM",
                               "IesiriRetur", "IntrariStorno", "ComisieInventar"}
                If Not local.Contains(table) Then Continue For
                Using command = connection.CreateCommand()
                    command.CommandText = $"SELECT COUNT(*) FROM {Quote(table)}"
                    If Convert.ToInt64(command.ExecuteScalar()) > 0 Then
                        Throw New InvalidDataException($"Tabelul {table} conține date în afara conversiei de manuale.")
                    End If
                End Using
            Next

            Dim result As New Dictionary(Of String, List(Of Row))(StringComparer.OrdinalIgnoreCase)
            For Each table In SourceColumns.Keys
                Dim rows As New List(Of Row)()
                Using command = connection.CreateCommand()
                    command.CommandText = $"SELECT * FROM {Quote(table)}"
                    Using reader = command.ExecuteReader()
                        For Each field In SourceColumns(table).Split(" "c)
                            Try
                                reader.GetOrdinal(field)
                            Catch ex As IndexOutOfRangeException
                                Throw New InvalidDataException($"Lipsește coloana {table}.{field} din sursa veche.", ex)
                            End Try
                        Next
                        While reader.Read()
                            Dim line As New Row()
                            For index = 0 To reader.FieldCount - 1
                                line(reader.GetName(index)) = If(reader.IsDBNull(index), Nothing, reader.GetValue(index))
                            Next
                            rows.Add(line)
                        End While
                    End Using
                End Using
                result.Add(table, rows)
            Next
            Return result
        End Using
    End Function

    Friend Sub WriteDatabase(p_path As String, p_provider As String, p_tables As Dictionary(Of String, List(Of Row)))
        CreateEmptyDatabase(p_path)
        Dim builder As New OleDbConnectionStringBuilder With {
            .Provider = p_provider, .DataSource = p_path
        }
        builder("OLE DB Services") = "-4"
        Using schemaStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("VRC.Manuale.expected_schema.json"),
              schema = JsonDocument.Parse(schemaStream),
              connection As New OleDbConnection(builder.ConnectionString)
            connection.Open()
            Dim tables = schema.RootElement.GetProperty("tables").EnumerateObject().ToArray()
            For Each definition In tables
                Dim fields = OutputFields(definition)
                Dim columns = fields.Select(Function(p_field) Quote(p_field.GetProperty("name").GetString()) & " " &
                                            ColumnType(p_field.GetProperty("accessType").GetString()).Ddl)
                ' Source keys are supplied explicitly, including negative legacy receipt keys.
                Using command = connection.CreateCommand()
                    command.CommandText = $"CREATE TABLE {Quote(definition.Name)} ({String.Join(", ", columns)})"
                    command.ExecuteNonQuery()
                End Using
            Next

            Using transaction = connection.BeginTransaction()
                For Each definition In tables
                    Dim rows As List(Of Row) = Nothing
                    If Not p_tables.TryGetValue(definition.Name, rows) OrElse rows.Count = 0 Then Continue For
                    WriteRows(connection, transaction, definition, rows)
                Next
                transaction.Commit()
            End Using
        End Using
    End Sub

    Private Sub WriteRows(p_connection As OleDbConnection, p_transaction As OleDbTransaction,
                          p_definition As JsonProperty, p_rows As List(Of Row))
        Dim fields = OutputFields(p_definition)
        Dim names = fields.Select(Function(p_field) p_field.GetProperty("name").GetString()).ToArray()
        Dim placeholders = String.Join(", ", Enumerable.Repeat("?", names.Length))
        Dim sql = $"INSERT INTO {Quote(p_definition.Name)} ({String.Join(", ", names.Select(AddressOf Quote))}) VALUES ({placeholders})"
        Using command As New OleDbCommand(sql, p_connection, p_transaction)
            For Each field In fields
                Dim kind = ColumnType(field.GetProperty("accessType").GetString()).ParameterType
                Dim parameter = command.Parameters.Add(field.GetProperty("name").GetString(), kind)
                If kind = OleDbType.VarWChar Then parameter.Size = 255
            Next
            For Each line In p_rows
                For index = 0 To names.Length - 1
                    Dim value As Object = Nothing
                    line.TryGetValue(names(index), value)
                    If TypeOf value Is String AndAlso DirectCast(value, String).Length > 255 Then
                        Throw New InvalidDataException($"{p_definition.Name}.{names(index)} depășește 255 de caractere.")
                    End If
                    Dim parameter = command.Parameters(index)
                    If value Is Nothing AndAlso parameter.OleDbType = OleDbType.Boolean Then value = False
                    parameter.Value = If(value, DBNull.Value)
                Next
                command.ExecuteNonQuery()
            Next
        End Using
    End Sub

    Private Function OutputFields(p_definition As JsonProperty) As JsonElement()
        Dim fields = p_definition.Value.GetProperty("fields").EnumerateArray()
        If Not String.Equals(p_definition.Name, "ProduseP", StringComparison.OrdinalIgnoreCase) Then Return fields.ToArray()
        Return fields.Where(Function(p_field) Not String.Equals(p_field.GetProperty("name").GetString(), "COD",
                                                               StringComparison.OrdinalIgnoreCase)).ToArray()
    End Function

    Private Function ColumnType(p_name As String) As (Ddl As String, ParameterType As OleDbType)
        Select Case p_name
            Case "Long", "AutoNumber" : Return ("LONG", OleDbType.Integer)
            Case "Text" : Return ("VARCHAR(255)", OleDbType.VarWChar)
            Case "Double" : Return ("DOUBLE", OleDbType.Double)
            Case "Date/Time" : Return ("DATETIME", OleDbType.Date)
            Case "Yes/No" : Return ("BIT", OleDbType.Boolean)
            Case Else : Throw New InvalidDataException($"Tip necunoscut în schema VERCON: {p_name}.")
        End Select
    End Function

    Private Function Quote(p_name As String) As String
        Return "[" & p_name.Replace("]", "]]") & "]"
    End Function

    Private Sub CreateEmptyDatabase(p_path As String)
        Dim daoType = Type.GetTypeFromProgID("DAO.DBEngine.120")
        If daoType Is Nothing Then Throw New InvalidOperationException("Instalați Microsoft Access sau Access Runtime pe 64 de biți.")
        Dim engine = Activator.CreateInstance(daoType)
        Dim database As Object = Nothing
        Try
            database = CallByName(engine, "CreateDatabase", CallType.Method, p_path, DaoGeneralCollation, DaoAccessFormat)
            CallByName(database, "Close", CallType.Method)
        Finally
            If database IsNot Nothing Then Marshal.FinalReleaseComObject(database)
            Marshal.FinalReleaseComObject(engine)
        End Try
    End Sub
End Module
