Imports System.Globalization
Imports System.Threading
Imports KBot.Common
Imports MySqlConnector

''' <summary>
''' Slice ME01-43, step «Solduri initiale pe conturi» (the balance part of the former chart step, slice AV01-05): <c>SID</c> / <c>SIC</c> of
''' the Access <c>PlanCont</c> become the rows of <c>TZ_Solduri_Conturi</c> (the year moved). Ticked like the other steps
''' (slice ME01-46). The turnovers are not migrated.
''' </summary>
''' <remarks>
''' <para>
''' The account is found by <c>SimbolCont</c> alone, in the target or among the ones the step «Plan de conturi» of the same run writes. The
''' balance is kept per subunit (the subunit of the unit the Access row comes from): two units on one sector+source (LOCAL and POCU, both 02A)
''' share the account row but each has its own balance on it. A balance that cannot be written (no account, no subunit, two Access rows of
''' ONE unit with amounts on the same symbol) stops the migration.
''' </para>
''' <para>A balance the target already holds (year + subunit + account) is left as it is, and listed when its amounts differ.</para>
''' </remarks>
Friend NotInheritable Class AvcSoldContStep
    Inherits AvcStep

    Private Const Table As String = "TZ_Solduri_Conturi"
    Private Shared ReadOnly SoldColumns As String() = {"An", "IdSubunitate", "IdCont", "SoldDebitor", "SoldCreditor"}

    Private _set As AvcPlanContSet

    Public Overrides ReadOnly Property Key As String
        Get
            Return "SoldCont"
        End Get
    End Property

    Public Overrides ReadOnly Property Stage As String
        Get
            Return "Etapa 1 - Configurare"
        End Get
    End Property

    Public Overrides ReadOnly Property Title As String
        Get
            Return "Solduri inițiale pe conturi"
        End Get
    End Property

    Public Overrides ReadOnly Property AccessTable As String
        Get
            Return AvcPlanContReader.AccessTable
        End Get
    End Property

    Public Overrides ReadOnly Property TargetTables As IReadOnlyList(Of String)
        Get
            Return {Table}
        End Get
    End Property

    Public Overrides ReadOnly Property DependsOn As IReadOnlyList(Of String)
        Get
            Return {"PlanCont", "Subunitati"}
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
        _set = AvcPlanContReader.Read(k_context)
        AccessRows = _set.Rows.Count
        RowsToWrite = WithAmounts().Count
    End Sub

    Private Function WithAmounts() As List(Of AvcPlanContRow)
        Return _set.Rows.Where(Function(k_r) k_r.HasAmounts).ToList()
    End Function

    Public Overrides Function Verify(k_context As AvcContext, k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_findings As New List(Of Finding)()
            If _set Is Nothing Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty, "«PlanCont» nu a fost citit din Access."))
                Return k_findings
            End If
            If _set.UnitsWithoutTable.Count = k_context.Units.Count Then
                k_findings.Add(New Finding(AvcKinds.SURSA_LIPSA, FindingClass.Blocant, AccessTable, String.Empty,
                                           "Fișierele Access ale unităților bifate nu au tabelul «PlanCont»."))
                Return k_findings
            End If
            If _set.MissingColumns.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.PLAN_CONT_INVALID, FindingClass.Blocant, Table, String.Empty,
                                           "«PlanCont» din Access nu are coloanele: " & String.Join(", ", _set.MissingColumns) & "."))
                Return k_findings
            End If
            Dim k_rows = WithAmounts()
            If k_rows.Count = 0 Then
                RowsToWrite = 0
                k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty, "Niciun cont din Access nu are sold inițial; nu se scrie nimic."))
                Return k_findings
            End If

            Dim k_db = k_context.TargetDatabase
            If Not AvcSql.TableExists(k_cn, k_db, "TZ_PlanCont") Then
                k_findings.Add(New Finding(Finding.TABEL_LIPSA, FindingClass.Blocant, "TZ_PlanCont", String.Empty, $"Tabelul «TZ_PlanCont» nu există în «{k_db}»."))
                Return k_findings
            End If
            For Each k_column In AvcSql.MissingColumns(k_cn, k_db, Table, SoldColumns)
                k_findings.Add(New Finding(Finding.COLOANA_OBLIGATORIE, FindingClass.Blocant, Table, k_column,
                                           $"Coloana «{k_column}» nu există în «{Table}» din «{k_db}». Rulați sql/AVACONT/Configurari/PlanCont/ME01_46_solduri_conturi_parteneri.sql " &
                                           "și apoi ME01_46_solduri_conturi_subunitate.sql pe AVACONT_SURSA, apoi «Sincronizare schemă» pe baza unității."))
            Next
            If k_findings.Any(Function(f) f.IsBlocking) Then Return k_findings

            ' The balance goes to the subunit of the unit; the units it comes from must have one (existing, or created by the step «Subunități» of this run).
            Dim k_map = AvcSubunitStore.UnitMap(k_cn, Nothing)
            Dim k_without = k_rows.Select(Function(k_r) k_r.IdUnitate).Distinct().
                Where(Function(k_u) Not k_map.ContainsKey(k_u) AndAlso Not k_context.PlannedSubunits.ContainsKey(k_u)).OrderBy(Function(k_u) k_u).ToList()
            If k_without.Count > 0 Then
                k_findings.Add(New Finding(AvcKinds.SUBUNITATE_LIPSA, FindingClass.Blocant, Table, "IdSubunitate",
                                           $"În «{k_db}» nu sunt încă subunități pentru unitățile: {String.Join(", ", k_without.Select(Function(k_u) k_context.UnitLabel(k_u)))}. " &
                                           "Bifați pasul «Subunități» și verificați din nou."))
                Return k_findings
            End If

            ' One balance per (subunit, account): two rows of the SAME unit on one symbol would become one. Two units on one symbol are two balances.
            AddBad(k_findings, k_context, k_rows.GroupBy(Function(k_r) (k_r.IdUnitate, k_r.ComposedSymbol().ToUpperInvariant())).
                       Where(Function(k_g) k_g.Count() > 1).SelectMany(Function(k_g) k_g).ToList(), "IdCont",
                   "rânduri Access ale aceleiași unități cu sold pe același simbol de cont; ar deveni un singur sold, nu se alege și nu se adună")

            Dim k_accounts = Accounts(k_cn, Nothing)
            Dim k_planned As New HashSet(Of String)(k_context.PlannedAccounts.Select(Function(k_a) k_a.Simbol), StringComparer.OrdinalIgnoreCase)
            AddBad(k_findings, k_context,
                   k_rows.Where(Function(k_r) Not k_accounts.ContainsKey(k_r.ComposedSymbol()) AndAlso Not k_planned.Contains(k_r.ComposedSymbol())).ToList(), "IdCont",
                   "solduri al căror cont nu este în «TZ_PlanCont» și nu îl aduce pasul «Plan de conturi» în această rulare (nebifat, sau contul nu se migrează)")

            Dim k_existing = ExistingBalances(k_context, k_cn, Nothing)
            Dim k_held As New List(Of AvcPlanContRow)()
            Dim k_differ As New List(Of (Row As AvcPlanContRow, Text As String))()
            For Each k_row In k_rows
                Dim k_idCont As Long = 0
                Dim k_sub As AvcSubunitRef = Nothing
                Dim k_amounts As (Debit As Decimal, Credit As Decimal) = Nothing
                ' A subunit planned by this run has no id yet and so no balance yet.
                If Not k_map.TryGetValue(k_row.IdUnitate, k_sub) Then Continue For
                If Not k_accounts.TryGetValue(k_row.ComposedSymbol(), k_idCont) OrElse Not k_existing.TryGetValue((k_sub.IdSubunitate, k_idCont), k_amounts) Then Continue For
                k_held.Add(k_row)
                If k_amounts.Debit <> k_row.SoldDebitor OrElse k_amounts.Credit <> k_row.SoldCreditor Then
                    k_differ.Add((k_row, $"{Label(k_context, k_row)}: în K-BOT debit {Money(k_amounts.Debit)}, credit {Money(k_amounts.Credit)}; " &
                                         $"în Access debit {Money(k_row.SoldDebitor)}, credit {Money(k_row.SoldCreditor)}"))
                End If
            Next
            If k_differ.Count > 0 Then
                k_findings.Add(k_context.FindingRows.Link(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Atentie, Table, "SoldDebitor",
                                           "solduri care există deja cu alte sume; rămân neschimbate", k_differ.Count).
                    WithDetail(String.Join(vbLf, k_differ.Select(Function(k_d) k_d.Text))), k_differ.Select(Function(k_d) k_d.Row.SourceRow)))
            End If
            If k_held.Count > k_differ.Count Then
                k_findings.Add(New Finding(Finding.RANDURI_EXISTENTE, FindingClass.Informativ, Table, "IdCont",
                                           "solduri care există deja cu aceleași sume; nu se scriu", k_held.Count - k_differ.Count))
            End If
            RowsToWrite = k_rows.Count - k_held.Count
            k_findings.Add(New Finding(AvcKinds.REZUMAT, FindingClass.Informativ, Table, String.Empty,
                                       $"{RowsToWrite} solduri pe conturi ▸ «{Table}» (anul {k_context.Year}), din {k_rows.Count} conturi Access cu sold.", RowsToWrite))
            Return k_findings
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSoldContStep.Verify", ex)
            Throw
        End Try
    End Function

    Private Shared Sub AddBad(k_findings As List(Of Finding), k_context As AvcContext, k_rows As List(Of AvcPlanContRow), k_column As String, k_message As String)
        If k_rows.Count = 0 Then Return
        k_findings.Add(k_context.FindingRows.Link(New Finding(AvcKinds.PLAN_CONT_INVALID, FindingClass.Blocant, Table, k_column, k_message, k_rows.Count).
            WithDetail(String.Join(vbLf, k_rows.Select(Function(k_r) Label(k_context, k_r)))), k_rows.Select(Function(k_r) k_r.SourceRow)))
    End Sub

    Private Shared Function Label(k_context As AvcContext, k_row As AvcPlanContRow) As String
        Return $"unitatea {k_context.UnitLabel(k_row.IdUnitate)}, cont «{k_row.ComposedSymbol()}»"
    End Function

    Private Shared Function Money(k_value As Decimal) As String
        Return k_value.ToString("N2", CultureInfo.GetCultureInfo("ro-RO"))
    End Function

    ' The accounts of the target by symbol, the only key of an account (symbols are ASCII, so an ordinal comparison without case is the one the key makes).
    Private Shared Function Accounts(k_cn As MySqlConnection, k_transaction As MySqlTransaction) As Dictionary(Of String, Long)
        Dim k_result As New Dictionary(Of String, Long)(StringComparer.OrdinalIgnoreCase)
        Using k_cmd As New MySqlCommand("SELECT `IdCont`, `SimbolCont` FROM `TZ_PlanCont`", k_cn, k_transaction)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result(k_reader.GetString(1)) = k_reader.GetInt64(0)
                End While
            End Using
        End Using
        Return k_result
    End Function

    ' The account balances the target holds in the year: (IdSubunitate, IdCont) to the two amounts.
    Private Shared Function ExistingBalances(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction) _
        As Dictionary(Of (IdSubunitate As Integer, IdCont As Long), (Debit As Decimal, Credit As Decimal))
        Dim k_result As New Dictionary(Of (IdSubunitate As Integer, IdCont As Long), (Debit As Decimal, Credit As Decimal))()
        Using k_cmd As New MySqlCommand("SELECT `IdSubunitate`, `IdCont`, `SoldDebitor`, `SoldCreditor` FROM `TZ_Solduri_Conturi` WHERE `An` = @an",
                                        k_cn, k_transaction)
            k_cmd.Parameters.AddWithValue("@an", k_context.Year)
            Using k_reader = k_cmd.ExecuteReader()
                While k_reader.Read()
                    k_result((k_reader.GetInt32(0), k_reader.GetInt64(1))) = (k_reader.GetDecimal(2), k_reader.GetDecimal(3))
                End While
            End Using
        End Using
        Return k_result
    End Function

    Public Overrides Function Write(k_context As AvcContext, k_cn As MySqlConnection, k_transaction As MySqlTransaction,
                                    k_dump As SqlDumpWriter, k_progress As IProgress(Of String),
                                    k_cancel As CancellationToken) As List(Of AvcWritten)
        Try
            If _set Is Nothing Then Throw New InvalidOperationException("«PlanCont» nu a fost citit din Access.")
            Dim k_rows = WithAmounts()
            If k_rows.Count = 0 Then
                k_progress.Report($"«{Table}»: niciun cont din Access nu are sold inițial.")
                Return New List(Of AvcWritten) From {New AvcWritten(Table, 0)}
            End If
            ' The chart step wrote its accounts inside this transaction: they are found now.
            Dim k_accounts = Accounts(k_cn, k_transaction)
            Dim k_existing = ExistingBalances(k_context, k_cn, k_transaction)
            ' The step «Subunități» wrote its subunits inside this transaction: they are found now.
            Dim k_map = AvcSubunitStore.UnitMap(k_cn, k_transaction)
            k_dump.WriteComment(Table, "Soldurile inițiale pe conturi din «PlanCont» (SID / SIC), anul mutat, pe subunitatea unității; rulajele nu se aduc. Un sold existent nu se atinge.")
            Dim k_new As New List(Of AvcBulkRow)()
            For Each k_row In k_rows.OrderBy(Function(k_r) k_r.ComposedSymbol(), StringComparer.Ordinal).ThenBy(Function(k_r) k_r.IdUnitate)
                Dim k_idCont As Long = 0
                If Not k_accounts.TryGetValue(k_row.ComposedSymbol(), k_idCont) Then
                    Throw New InvalidOperationException($"{Label(k_context, k_row)}: contul nu este în «TZ_PlanCont»; soldul nu se poate scrie.")
                End If
                Dim k_sub As AvcSubunitRef = Nothing
                If Not k_map.TryGetValue(k_row.IdUnitate, k_sub) Then
                    Throw New InvalidOperationException($"Unitatea {k_context.UnitLabel(k_row.IdUnitate)} nu are subunitate; soldul contului «{k_row.ComposedSymbol()}» nu are unde intra.")
                End If
                If k_existing.ContainsKey((k_sub.IdSubunitate, k_idCont)) Then Continue For
                ' Debit before credit, always.
                k_new.Add(New AvcBulkRow(Label(k_context, k_row), New Dictionary(Of String, Object)(StringComparer.Ordinal) From {
                    {"An", k_context.Year}, {"IdSubunitate", k_sub.IdSubunitate}, {"IdCont", k_idCont},
                    {"SoldDebitor", k_row.SoldDebitor}, {"SoldCreditor", k_row.SoldCreditor}}))
            Next
            ' Two rows of one unit with amounts on one symbol are refused by the unique key of the table (year + subunit + account), by name.
            Dim k_written As Integer = AvcBulk.Insert(k_context, k_cn, k_transaction, k_dump, Table, SoldColumns, k_new, "«TZ_Solduri_Conturi»: solduri pe conturi", k_cancel)
            k_dump.FlushAll()
            k_progress.Report($"«{Table}»: {k_written} solduri pe conturi (confirmate la COMMIT).")
            Return New List(Of AvcWritten) From {New AvcWritten(Table, k_written)}
        Catch ex As OperationCanceledException
            Throw
        Catch ex As Exception
            GlobalErrorLog.Write("AvcSoldContStep.Write", ex)
            Throw
        End Try
    End Function

End Class
