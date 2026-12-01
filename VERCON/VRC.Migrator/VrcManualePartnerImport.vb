Imports System.Data.OleDb
Imports System.Globalization
Imports KBot.Migrator
Imports MySqlConnector

Friend Module VrcManualePartnerImport
    Friend Function IsSource(p_source As VrcPlanSource) As Boolean
        Return VrcManualeSource.IsMarked(p_source.Profile.Config)
    End Function

    Friend Function TargetProblems(p_connection As MySqlConnection, p_schema As TargetSchema,
                                   Optional p_tx As MySqlTransaction = Nothing) As List(Of String)
        Dim problems As New List(Of String)()
        For Each name In {"IdUnitate", "CodPartener", "DenumirePartener", "CodFiscal", "Adresa", "Tip", "Ascuns", "Provenienta"}
            If p_schema.Column("Parteneri", name) Is Nothing Then
                problems.Add($"Pentru importul editurilor lipsește Parteneri.{name}.")
            End If
        Next
        Using command As New MySqlCommand("SELECT ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Parteneri'",
                                          p_connection, p_tx)
            If Not String.Equals(Convert.ToString(command.ExecuteScalar(), CultureInfo.InvariantCulture), "InnoDB", StringComparison.OrdinalIgnoreCase) Then
                problems.Add("Importul editurilor în aceeași tranzacție cere tabela Parteneri în InnoDB.")
            End If
        End Using
        Return problems
    End Function

    Friend Function Prepare(p_connection As MySqlConnection, p_tx As MySqlTransaction, p_plan As VrcPlan,
                            Optional p_openSources As IReadOnlyDictionary(Of String, OleDbConnection) = Nothing) As List(Of VrcNewPartner)
        Dim result As New Dictionary(Of String, VrcNewPartner)(StringComparer.Ordinal)
        Dim sources = p_plan.Sources.Where(AddressOf IsSource).OrderBy(Function(p_source) p_source.Year).ToList()
        If sources.Count = 0 Then Return New List(Of VrcNewPartner)()
        Dim units = VrcPartnerStore.ReadSectorSources(p_connection, p_tx)
        For Each source In sources
            If source.GestiuneType <> "MATERIALE" Then
                Throw New InvalidOperationException($"Alegeți tipul MATERIALE pentru fișierul Manuale «{source.Profile.FileName}».")
            End If
            Dim publishers As List(Of VrcNewPartner)
            If p_openSources Is Nothing Then
                Dim provider As String = Nothing
                Using access = VrcAccess.OpenReadOnly(source.Source.Path, provider)
                    publishers = ReadPublishers(access, source.Profile.FileName)
                End Using
            Else
                publishers = ReadPublishers(p_openSources(source.Source.Path), source.Profile.FileName)
            End If
            If publishers.Count = 0 Then Continue For
            Dim sector = ResolveSector(p_connection, p_tx, source, units)
            For Each publisher In publishers
                Dim known As VrcNewPartner = Nothing
                If Not result.TryGetValue(publisher.TaxCode, known) Then
                    known = publisher
                    result.Add(publisher.TaxCode, publisher)
                End If
                If Not known.SectorSources.Contains(sector, StringComparer.OrdinalIgnoreCase) Then known.SectorSources.Add(sector)
            Next
        Next
        Return result.Values.OrderBy(Function(p_item) p_item.Name, StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)).ToList()
    End Function

    Private Function ReadPublishers(p_access As OleDbConnection, p_label As String) As List(Of VrcNewPartner)
        Dim result As New List(Of VrcNewPartner)()
        Using command As New OleDbCommand("SELECT Denumire, CF FROM Furnizori", p_access)
            Using reader = command.ExecuteReader()
                While reader.Read()
                    Dim name = If(reader.IsDBNull(0), String.Empty, reader.GetString(0)).Trim()
                    Dim code = If(reader.IsDBNull(1), String.Empty, reader.GetString(1))
                    If name.Length = 0 OrElse name.Length > 255 OrElse Not VrcManualeSource.IsPublisherCode(code) Then
                        Throw New InvalidOperationException($"Nomenclatorul Furnizori din «{p_label}» conține o editură fără denumire sau cod intern valid. Refaceți conversia cu VRC.Manuale.")
                    End If
                    result.Add(New VrcNewPartner With {.Name = name, .TaxCode = code})
                End While
            End Using
        End Using
        Return result
    End Function

    Private Function ResolveSector(p_connection As MySqlConnection, p_tx As MySqlTransaction, p_source As VrcPlanSource,
                                   p_units As List(Of VrcSectorSource)) As String
        Dim hint = VrcManualeSource.SectorHint(p_source.Profile.Config)
        If hint.Length > 0 Then
            Dim chosen = p_units.Find(Function(p_unit) String.Equals(p_unit.SS, hint, StringComparison.OrdinalIgnoreCase))
            If chosen Is Nothing Then Throw New InvalidOperationException($"Sursa-sector «{hint}» pentru Manuale lipsește din Unitati în baza de destinație.")
            Return chosen.SS
        End If
        If p_units.Count = 1 Then Return p_units(0).SS
        If p_units.Count = 0 Then Throw New InvalidOperationException("Baza de destinație trebuie să aibă cel puțin o unitate pentru înregistrarea editurilor.")

        Dim names As New List(Of String)()
        Using command As New MySqlCommand("SELECT DISTINCT SursaSector FROM Unitati WHERE TRIM(Detalii)=@n", p_connection, p_tx)
            command.Parameters.AddWithValue("@n", p_source.SubunitName.Trim())
            Using reader = command.ExecuteReader()
                While reader.Read()
                    names.Add(reader.GetString(0))
                End While
            End Using
        End Using
        If names.Count = 1 Then Return names(0)
        Throw New InvalidOperationException($"Alegeți sursa-sector pentru editurile subunității «{p_source.SubunitName}». " &
                                            $"Rulați VRC.Manuale cu --ss urmat de codul ales ({String.Join(", ", p_units.Select(Function(p_unit) p_unit.SS))}).")
    End Function
End Module
