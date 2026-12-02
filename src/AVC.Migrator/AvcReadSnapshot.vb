Imports System.IO
Imports System.IO.Compression
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Text.Json.Serialization.Metadata
Imports KBot.Common

''' <summary>SLICE-ME08-03: the source state from «Citește unitățile bifate», without a server session or verification.</summary>
Friend NotInheritable Class AvcReadSnapshot
    Public Const Extension As String = "avccitire"
    Private Const FormatVersion As String = "AVC.Migrator/Citire/2"
    Private Const ManifestEntry As String = "citire.json"
    Private Const RowsEntry As String = "randuri.bin"
    Private Const VersionEntry As String = "format"

    Private ReadOnly _readTables As List(Of AvcReadTable)
    Private ReadOnly _estimates As Dictionary(Of String, Integer)
    Private ReadOnly _receivedFile As String

    Public Sub New(p_context As AvcContext, p_steps As List(Of AvcStep), p_findings As List(Of Finding), p_readAt As DateTime,
                   p_registryPath As String)
        Context = p_context
        Steps = p_steps
        Findings = p_findings
        ReadAt = p_readAt
        RegistryPath = p_registryPath
        _receivedFile = p_context.EfReceivedFile
        _estimates = p_steps.ToDictionary(Function(p_step) p_step.Key, Function(p_step) p_step.RowsToWrite)
        _readTables = p_context.ReadLog.Tables.Select(AddressOf CopyTable).ToList()
    End Sub

    Public ReadOnly Property Context As AvcContext
    Public ReadOnly Property Steps As List(Of AvcStep)
    Public ReadOnly Property Findings As List(Of Finding)
    Public ReadOnly Property ReadAt As DateTime
    Public ReadOnly Property RegistryPath As String

    Private Shared Function CopyTable(p_original As AvcReadTable) As AvcReadTable
        If p_original.Complete Then Return p_original
        Dim table As New AvcReadTable(p_original.Table, p_original.AllColumns) With {.Complete = p_original.Complete}
        table.Rows.AddRange(p_original.Rows)
        table.Steps.AddRange(p_original.Steps)
        Return table
    End Function

    Public Sub Save(p_path As String, p_units As List(Of CaiUnit),
                    p_parents As Dictionary(Of Integer, Integer), p_drafts As List(Of AvcSubunit))
        Dim parents As New Dictionary(Of Integer, Integer)()
        For Each unit In p_units
            Dim parent As Integer
            If p_parents.TryGetValue(unit.IdUnitate, parent) Then parents.Add(unit.IdUnitate, parent)
        Next
        Dim saved As New Manifest With {
            .Year = Context.Year, .ReadAt = ReadAt, .Dc = Context.Dc, .RegistryPath = RegistryPath, .EfReceivedFile = _receivedFile,
            .SourceCui = Context.SourceCui, .SourceCuiProblem = Context.SourceCuiProblem,
            .Units = p_units.Select(Function(p_unit) New SavedUnit(p_unit)).ToList(),
            .SelectedUnits = Context.Units.Select(Function(p_unit) p_unit.IdUnitate).ToList(),
            .Parents = parents, .Drafts = p_drafts, .HasUsedPartners = Context.Used IsNot Nothing,
            .HasAccessPartners = Context.ReadAccessPartners IsNot Nothing
        }
        Dim rows As New AvcReadSnapshotRows()
        Dim options = SerializerOptions(rows)
        For Each table In _readTables
            saved.Tables.Add(New SavedTable With {
                .TableId = rows.TableId(table.Table), .AllColumns = table.AllColumns,
                .Complete = table.Complete, .Rows = table.Rows, .Steps = table.Steps
            })
        Next
        For Each finding In Findings
            saved.Findings.Add(New SavedFinding With {
                .Kind = finding.Kind, .Severity = finding.Severity, .Table = finding.Table, .Column = finding.Column,
                .Message = finding.Message, .Detail = finding.Detail, .RowCount = finding.RowCount,
                .StepTitle = Context.FindingRows.StepOf(finding), .Rows = Context.FindingRows.RowsOf(finding).ToList()
            })
        Next
        For Each stepItem In Steps
            saved.Steps.Add(New SavedStep With {
                .Key = stepItem.Key, .Selected = stepItem.Selected, .AccessRows = stepItem.AccessRows,
                .Estimate = _estimates(stepItem.Key)
            })
        Next

        ' Finish the archive next to the destination before replacing an older reading.
        Dim temporary = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(p_path)), Guid.NewGuid().ToString("N") & ".tmp")
        Try
            Using fileStream As New FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                Using archive As New ZipArchive(fileStream, ZipArchiveMode.Create)
                    Using stream = archive.CreateEntry(VersionEntry).Open()
                        Dim version = Encoding.ASCII.GetBytes(FormatVersion)
                        stream.Write(version, 0, version.Length)
                    End Using
                    Using stream = archive.CreateEntry(ManifestEntry, CompressionLevel.Fastest).Open()
                        JsonSerializer.Serialize(stream, saved, options)
                    End Using
                    For Each stepItem In Steps
                        If stepItem.AccessRows >= 0 Then
                            stepItem.VisitReadState(New AvcReadState(archive, "pasi/" & stepItem.Key, options, False), Context)
                        End If
                    Next
                    Dim partnersState As New AvcReadState(archive, "parteneri", options, False)
                    If saved.HasUsedPartners Then Context.Used.VisitReadState(partnersState)
                    If saved.HasAccessPartners Then
                        Dim partners = Context.ReadAccessPartners
                        partnersState.PartnerRows("randuri", partners)
                    End If
                    rows.Save(archive.CreateEntry(RowsEntry, CompressionLevel.Fastest).Open())
                End Using
            End Using
            File.Move(temporary, p_path, True)
        Finally
            Try
                File.Delete(temporary)
            Catch ex As IOException
                GlobalErrorLog.Write("AvcReadSnapshot.Cleanup", ex)
            Catch ex As UnauthorizedAccessException
                GlobalErrorLog.Write("AvcReadSnapshot.Cleanup", ex)
            End Try
        End Try
    End Sub

    Public Shared Function Load(p_path As String) As LoadedReading
        Using archive = ZipFile.OpenRead(p_path)
            Using stream = AvcReadState.OpenEntry(archive, VersionEntry)
                Dim expected = Encoding.ASCII.GetBytes(FormatVersion)
                Dim actual(expected.Length - 1) As Byte
                stream.ReadExactly(actual, 0, actual.Length)
                If Not actual.SequenceEqual(expected) OrElse stream.ReadByte() <> -1 Then
                    Throw New InvalidDataException("Versiunea fișierului de citire este incompatibilă.")
                End If
            End Using
            Dim rows As New AvcReadSnapshotRows()
            rows.Load(AvcReadState.OpenEntry(archive, RowsEntry))
            Dim options = SerializerOptions(rows)
            Dim saved As Manifest
            Using stream = AvcReadState.OpenEntry(archive, ManifestEntry)
                saved = JsonSerializer.Deserialize(Of Manifest)(stream, options)
            End Using
            If saved Is Nothing OrElse Not saved.IsValid() Then Throw New InvalidDataException("Fișierul nu conține o citire AVC completă.")

            Dim units = saved.Units.ToDictionary(Function(p_unit) p_unit.IdUnitate, Function(p_unit) p_unit.ToUnit())
            Dim context As New AvcContext(saved.Dc, saved.SelectedUnits.Select(Function(p_id) units(p_id))) With {
                .DcUnits = units.Values.ToList(), .SourceCui = saved.SourceCui, .SourceCuiProblem = saved.SourceCuiProblem,
                .EfReceivedFile = saved.EfReceivedFile, .IsRestoredRead = True
            }
            For Each item In saved.Tables
                Dim table As New AvcReadTable(rows.TableAt(item.TableId), item.AllColumns) With {.Complete = item.Complete}
                table.Rows.AddRange(item.Rows.Select(Function(p_row) p_row.Original))
                table.Steps.AddRange(item.Steps)
                context.ReadLog.RestoreTable(table)
            Next

            Dim partnersState As New AvcReadState(archive, "parteneri", options, True)
            If saved.HasUsedPartners Then context.Used = AvcUsedPartners.LoadReadState(partnersState)
            If saved.HasAccessPartners Then
                Dim partners As Dictionary(Of String, AvcPartnerRow) = Nothing
                partnersState.PartnerRows("randuri", partners)
                context.ReadAccessPartners = partners
            End If

            Dim steps = RestoreSteps(archive, options, saved.Steps, context)
            Dim findings As New List(Of Finding)()
            For Each item In saved.Findings
                Dim finding As New Finding(item.Kind, item.Severity, item.Table, item.Column, item.Message, item.RowCount) With {.Detail = item.Detail}
                If item.StepTitle.Length > 0 Then context.FindingRows.SetStep(finding, item.StepTitle)
                If item.Rows.Count > 0 Then context.FindingRows.Link(finding, item.Rows)
                findings.Add(finding)
            Next

            Return New LoadedReading With {
                .Result = New AvcReadSnapshot(context, steps, findings, saved.ReadAt, saved.RegistryPath),
                .Parents = saved.Parents, .Drafts = saved.Drafts
            }
        End Using
    End Function

    Private Shared Function RestoreSteps(p_archive As ZipArchive, p_options As JsonSerializerOptions,
                                         p_saved As List(Of SavedStep), p_context As AvcContext) As List(Of AvcStep)
        Dim catalog = AvcCatalog.Create()
        Dim byKey = p_saved.ToDictionary(Function(p_item) p_item.Key, StringComparer.Ordinal)
        If byKey.Count <> catalog.Count OrElse Not catalog.All(Function(p_step) byKey.ContainsKey(p_step.Key)) Then
            Throw New InvalidDataException("Pașii din fișierul de citire nu corespund acestei versiuni a aplicației.")
        End If

        For Each stepItem In catalog
            Dim item = byKey(stepItem.Key)
            stepItem.Selected = item.Selected
            stepItem.AccessRows = item.AccessRows
            stepItem.RowsToWrite = item.Estimate
            If item.AccessRows >= 0 Then
                stepItem.VisitReadState(New AvcReadState(p_archive, "pasi/" & item.Key, p_options, True), p_context)
            End If
        Next
        Return catalog
    End Function

    Private Shared Function SerializerOptions(p_rows As AvcReadSnapshotRows) As JsonSerializerOptions
        Dim resolver As New DefaultJsonTypeInfoResolver()
        resolver.Modifiers.Add(
            Sub(p_info)
                If p_info.Type Is GetType(AvcSourceRow) Then
                    p_rows.ConfigureRowContract(p_info)
                ElseIf p_info.Type Is GetType(AvcPlanContRow) Then
                    Dim skipped = p_info.Properties.Single(Function(p_property) p_property.Name = NameOf(AvcPlanContRow.Skipped))
                    p_info.Properties.Remove(skipped)
                End If
            End Sub)
        Return New JsonSerializerOptions With {
            .TypeInfoResolver = resolver, .PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
            .IgnoreReadOnlyProperties = True, .IncludeFields = True, .UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }
    End Function

    Friend NotInheritable Class LoadedReading
        Public Property Result As AvcReadSnapshot
        Public Property Parents As Dictionary(Of Integer, Integer)
        Public Property Drafts As List(Of AvcSubunit)
    End Class

    Private NotInheritable Class Manifest
        Public Property Year As Integer
        Public Property ReadAt As DateTime
        Public Property Dc As String
        Public Property RegistryPath As String
        Public Property EfReceivedFile As String
        Public Property SourceCui As String
        Public Property SourceCuiProblem As String
        Public Property Units As List(Of SavedUnit)
        Public Property SelectedUnits As List(Of Integer)
        Public Property Parents As Dictionary(Of Integer, Integer)
        Public Property Drafts As List(Of AvcSubunit)
        Public Property HasUsedPartners As Boolean
        Public Property HasAccessPartners As Boolean
        Public Property Tables As New List(Of SavedTable)()
        Public Property Steps As New List(Of SavedStep)()
        Public Property Findings As New List(Of SavedFinding)()

        Public Function IsValid() As Boolean
            If Year <> AvcContext.TransferYear OrElse ReadAt = DateTime.MinValue OrElse String.IsNullOrWhiteSpace(Dc) OrElse
                RegistryPath Is Nothing OrElse EfReceivedFile Is Nothing OrElse SourceCui Is Nothing OrElse SourceCuiProblem Is Nothing OrElse
                Units Is Nothing OrElse SelectedUnits Is Nothing OrElse SelectedUnits.Count = 0 OrElse
                Parents Is Nothing OrElse Drafts Is Nothing OrElse Tables Is Nothing OrElse
                Steps Is Nothing OrElse Steps.Count = 0 OrElse Findings Is Nothing Then Return False
            If Units.Any(Function(p_unit) p_unit Is Nothing OrElse Not String.Equals(p_unit.Dc, Dc, StringComparison.OrdinalIgnoreCase)) Then Return False
            Dim ids As New HashSet(Of Integer)(Units.Select(Function(p_unit) p_unit.IdUnitate))
            Dim selected As New HashSet(Of Integer)(SelectedUnits)
            Return ids.Count = Units.Count AndAlso selected.Count = SelectedUnits.Count AndAlso selected.IsSubsetOf(ids) AndAlso
                Drafts.All(Function(p_draft) p_draft IsNot Nothing) AndAlso
                Drafts.Count = selected.Count AndAlso selected.SetEquals(Drafts.Select(Function(p_draft) p_draft.IdUnitateAccess))
        End Function
    End Class

    Private NotInheritable Class SavedUnit
        Public Sub New()
        End Sub

        Public Sub New(p_unit As CaiUnit)
            IdUnitate = p_unit.IdUnitate
            Dc = p_unit.Dc
            NumeUnitate = p_unit.NumeUnitate
            Sursa = p_unit.Sursa
            UnitFilePath = p_unit.UnitFilePath
            ForexeFilePath = p_unit.ForexeFilePath
            AnDate = p_unit.AnDate
            AlteDetalii = p_unit.AlteDetalii
        End Sub

        Public Property IdUnitate As Integer
        Public Property Dc As String
        Public Property NumeUnitate As String
        Public Property Sursa As String
        Public Property UnitFilePath As String
        Public Property ForexeFilePath As String
        Public Property AnDate As String
        Public Property AlteDetalii As String

        Public Function ToUnit() As CaiUnit
            Return New CaiUnit(IdUnitate, Dc, If(NumeUnitate, String.Empty), If(Sursa, String.Empty),
                               If(UnitFilePath, String.Empty), If(ForexeFilePath, String.Empty),
                               If(AnDate, String.Empty), If(AlteDetalii, String.Empty))
        End Function
    End Class

    Private NotInheritable Class SavedTable
        Public Property TableId As Integer
        Public Property AllColumns As Boolean
        Public Property Complete As Boolean
        Public Property Rows As List(Of AvcSourceRow)
        Public Property Steps As List(Of String)
    End Class

    Private NotInheritable Class SavedStep
        Public Property Key As String
        Public Property Selected As Boolean
        Public Property AccessRows As Integer
        Public Property Estimate As Integer
    End Class

    Private NotInheritable Class SavedFinding
        Public Property Kind As String
        Public Property Severity As FindingClass
        Public Property Table As String
        Public Property Column As String
        Public Property Message As String
        Public Property Detail As String
        Public Property RowCount As Integer
        Public Property StepTitle As String
        Public Property Rows As List(Of AvcSourceRow)
    End Class
End Class
