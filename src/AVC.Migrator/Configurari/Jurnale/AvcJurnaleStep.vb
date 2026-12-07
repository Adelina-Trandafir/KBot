Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Stage 1, step «Jurnale» (slices AV04-01, ME01-43): the Access <c>Jurnale</c> becomes <c>TZ_Jurnale</c>, keyed by the code ALONE (operator): no unit, no year,
''' no sector+source. The same code in several files is one journal; its name does not matter (the first one is kept). A code the target
''' holds is left as it is.
''' </summary>
Friend NotInheritable Class AvcJurnaleStep
    Inherits AvcStep

    Private Const Table As String = "TZ_Jurnale"
    ' Slice ME10-01: a space is part of a code, which is brought exactly as Access holds it (the reader trims the ends).
    Private Shared ReadOnly CodRegex As New Regex("^[A-Z0-9_ ]{1,10}$", RegexOptions.CultureInvariant)

    Private _set As AvcJurnaleSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "Jurnale"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Jurnale"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcJurnaleReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {Table}
        End Get
    End Property

    Public Overrides Sub Reset()
        MyBase.Reset()
        _set = Nothing
    End Sub

    Friend Overrides Sub VisitReadState(p_state As AvcReadState, p_context As AvcContext)
        p_state.Value(NameOf(_set), _set)
    End Sub

    Public Overrides Sub ReadAccess(k_context As AvcContext)
        _set = AvcJurnaleReader.Read(k_context)
        AccessRows = _set.Rows.Count
        RowsToWrite = _set.Rows.Select(Function(k_r) k_r.CodTinta).Distinct(StringComparer.Ordinal).Count()
    End Sub

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«Jurnale» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au tabelul «Jurnale»."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count > 0 Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Informativ, AccessTable, String.Empty,
                                           "Fișierul Access nu are tabelul «Jurnale» la unitățile: " & String.Join(", ", _set.UnitsWithoutTable.Select(Function(k_uid) k_context.UnitLabel(k_uid))) & "."))
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.JURNAL_INVALID, FindingClass.Blocant, Table, String.Empty,
                                           "«Jurnale» din Access nu are coloanele: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If

            Dim k_db = k_context.TargetDatabase
            If Not AvcSql.HasUniqueIndex(k_cn, k_db, Table, "Cod") OrElse Not SursaSectorOptional(k_cn, k_db) Then
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, Table, "Cod",
                                           AvcSchemaKeys.ScriptNeeded($"«{Table}» din «{k_db}» nu are codul drept cheie sau cere încă sectorul și sursa.")))
                Return k_findings
            End If

            ' Slice ME10-01: a bad code stops the migration with ITS finding only. The check goes on, so that the later steps still see every code
            ' of Access and do not report the journals of all the operations as missing.
            Dim k_badRows = _set.Rows.Where(Function(k_r) Not CodRegex.IsMatch(k_r.CodTinta)).ToList()
            If k_badRows.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.JURNAL_INVALID, FindingClass.Blocant, Table, "Cod",
                                           "coduri de jurnal pe care fereastra nu le-ar primi (de la 1 la 10 caractere: litere, cifre, _ și spațiu)", k_badRows.Count).
                    WithDetail(String.Join(vbLf, k_badRows.Select(Function(k_r) $"unitatea {k_context.UnitLabel(k_r.IdUnitate)}: «{k_r.Cod}»"))),
                    k_badRows.Select(Function(k_r) k_r.SourceRow)))
            End If

            Dim k_existing As HashSet(Of String) = ExistingCodes(k_cn, Nothing)
            Dim k_codes = _set.Rows.Select(Function(k_r) k_r.CodTinta).Distinct(StringComparer.Ordinal).ToList()
            Dim k_new As Integer = k_codes.Where(Function(k_c) Not k_existing.Contains(k_c)).Count()
            RowsToWrite = k_new
            If k_codes.Count > k_new Then
                k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, Table, "Cod",
                                           "coduri de jurnal care există deja; rămân neschimbate", k_codes.Count - k_new))
            End If
            k_context.PlannedJournals.UnionWith(k_codes)
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty,
                                       $"{k_new} jurnale noi ▸ «{Table}» (din {_set.Rows.Count} rânduri Access, {k_codes.Count} coduri).", k_new))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcJurnaleStep.Verify", ex)
            Throw
        End Try
    End Function

    Private Shared Function SursaSectorOptional(k_cn As MySqlConnection, k_db As String) As Boolean
        Using k_cmd As New MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'TZ_Jurnale' " &
                                        "AND COLUMN_NAME = 'SursaSector' AND IS_NULLABLE = 'NO'", k_cn)
            k_cmd.Parameters.AddWithValue("@db", k_db)
            Return Convert.ToInt64(k_cmd.ExecuteScalar(), CultureInfo.InvariantCulture) = 0
        End Using
    End Function

    Private Shared Function ExistingCodes(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As HashSet(Of String)
        Dim k_result As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Using k_cmd As New MySqlCommand("SELECT `Cod` FROM `TZ_Jurnale`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result.Add(k_reader.GetString(0))
                End While
            End Using
        End Using
        Return k_result
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«Jurnale» nu a fost citit din Access.")
            Dim k_known As HashSet(Of String) = ExistingCodes(k_cn, k_transaction)
            k_dump.WriteComment(Table, "Un jurnal pe cod (litere mari), fără sector și sursă; la același cod se păstrează prima denumire.")
            Dim k_new As New List(Of AvcBulkRow)()
            For Each k_row In _set.Rows
                If Not k_known.Add(k_row.CodTinta) Then Continue For
                k_new.Add(New AvcBulkRow($"unitatea {k_context.UnitLabel(k_row.IdUnitate)}, jurnalul «{k_row.CodTinta}» {k_row.Denumire}",
                    New Dictionary(Of String, Object)(StringComparer.Ordinal) From {{"Cod", k_row.CodTinta}, {"Denumire", k_row.Denumire}}))
            Next
            Dim k_written As Integer = AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, Table, {"Cod", "Denumire"}, k_new, "«TZ_Jurnale»: jurnale", k_cancel)
            k_dump.FlushAll()
            k_progress.Report($"«{Table}»: {k_written} jurnale (confirmate la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten(Table, k_written)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcJurnaleStep.Write", ex)
            Throw
        End Try
    End Function

End Class
