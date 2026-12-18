Imports System.Globalization
Imports KBot.Common
Imports MySqlConnector

' Slice ME01-61: one accounting evidence operation may be linked in Access (EFT_O) to several received e-invoices; K-BOT keeps ONE link per evidence
' operation (the rule «o factură = o evidențiere» stays). The operator chooses, in the window «Legături e-factură», the invoice that stays; every other
' EFT_O row of that operation is recorded in EF_PrimiteOperatiiExcluse and the e-invoice step leaves it out. Access is never changed.
' The invoice number Oper.IDEFT is NOT used (operator, 02.12.2026): the proposal comes from the supplier of the operation (the partner on the credit
' of account 401 of the evidence, else on the debit of 401 of its payment) matched on the tax code, and the operator can always change it.

''' <summary>One received e-invoice named by an evidence operation, as the operator should read it.</summary>
Friend NotInheritable Class AvcEfInvoice

    Public Property IdEft As Integer
    Public Property Numar As String = String.Empty
    Public Property Data As Date?
    Public Property Cui As String = String.Empty
    Public Property Furnizor As String = String.Empty
    Public Property Total As Decimal?
    ''' <summary>The EFT_O rows of this invoice on the operation (normally one).</summary>
    Public ReadOnly Property Links As New List(Of AvcEftLinkRow)()
    ''' <summary>The tax code of this invoice is the tax code of the partner found on the operation.</summary>
    Public Property MatchesPartner As Boolean

    ''' <summary>«factura MC 18555 din 17.11.2026, S.C. MOVILIFT CONSTRUCT S.R.L. (CUI 25297420), 484,00 lei».</summary>
    Public Function Describe() As String
        Dim k_parts As New List(Of String)()
        k_parts.Add("factura " & If(Numar.Length = 0, "(fără număr) IDEFT " & IdEft.ToString(CultureInfo.InvariantCulture), Numar) &
                    If(Data.HasValue, " din " & AvcEfLinkChoices.DateText(Data.Value), String.Empty))
        Dim k_who As String = Furnizor
        If Cui.Length > 0 Then k_who &= If(k_who.Length > 0, " ", String.Empty) & "(CUI " & Cui & ")"
        If k_who.Length > 0 Then k_parts.Add(k_who)
        If Total.HasValue Then k_parts.Add(AvcEfLinkChoices.AmountText(Total.Value) & " lei")
        Return String.Join(", ", k_parts)
    End Function

End Class

''' <summary>An evidence operation linked to more than one e-invoice, and what the operator decided about it.</summary>
Friend NotInheritable Class AvcEfSituation

    Public Property IdUnitate As Integer
    Public Property UnitLabel As String = String.Empty
    Public Property IdOperatie As Integer
    Public Property Explicatie As String = String.Empty
    Public Property NumarNC As Integer?
    Public Property NumarDocument As String = String.Empty
    Public Property DataDocument As Date?
    ''' <summary>The partner found on the operation (code of the Access file); empty = none could be found.</summary>
    Public Property PartnerCode As String = String.Empty
    Public Property PartnerName As String = String.Empty
    Public Property PartnerCui As String = String.Empty
    ''' <summary>Where the partner was found: «creditul contului 401 al evidențierii» or «debitul contului 401 al plății 573».</summary>
    Public Property PartnerSource As String = String.Empty
    Public ReadOnly Property Invoices As New List(Of AvcEfInvoice)()
    ''' <summary>The payments (allocations) made on this evidence operation: «plata 573 din 10.11.2026, 700,00 lei».</summary>
    Public ReadOnly Property Payments As New List(Of String)()
    ''' <summary>The invoice that stays linked; Nothing = not chosen yet.</summary>
    Public Property Chosen As AvcEfInvoice
    ''' <summary>The choice is the proposal of the detection, not yet confirmed by the operator.</summary>
    Public Property Proposed As Boolean
    ''' <summary>The choice is already recorded in <c>EF_PrimiteOperatiiExcluse</c>.</summary>
    Public Property IsSaved As Boolean
    ''' <summary>The operator changed the choice since it was loaded or saved.</summary>
    Public Property Changed As Boolean

    ''' <summary>«operația 608 (unitatea LOCAL, nota 21, documentul PH10 - 694 din 17.11.2026)».</summary>
    Public Function OperationText() As String
        Dim k_parts As New List(Of String)()
        If UnitLabel.Length > 0 Then k_parts.Add("unitatea " & UnitLabel)
        If NumarNC.HasValue Then k_parts.Add("nota " & NumarNC.Value.ToString(CultureInfo.InvariantCulture))
        If NumarDocument.Length > 0 Then k_parts.Add("documentul " & NumarDocument & If(DataDocument.HasValue, " din " & AvcEfLinkChoices.DateText(DataDocument.Value), String.Empty))
        Return "operația " & IdOperatie.ToString(CultureInfo.InvariantCulture) & If(k_parts.Count > 0, " (" & String.Join(", ", k_parts) & ")", String.Empty)
    End Function

    ''' <summary>The partner as the operator reads it; empty when none was found.</summary>
    Public Function PartnerText() As String
        If PartnerCode.Length = 0 Then Return String.Empty
        Dim k_text As String = If(PartnerName.Length > 0, PartnerName, "partenerul " & PartnerCode)
        If PartnerCui.Length > 0 Then k_text &= " (CUI " & PartnerCui & ")"
        Return k_text
    End Function

    ''' <summary>The sentence recorded with the decision and shown in the report, for one invoice that was left out.</summary>
    Public Function LeftOutText(k_left As AvcEfInvoice) As String
        If Chosen Is Nothing Then Throw New InvalidOperationException("Nu s-a ales factura care rămâne legată.")
        Dim k_text As String = $"{AvcEfLinkChoices.Capital(k_left.Describe())} nu a fost legată de {OperationText()}. " &
                               $"Operația rămâne legată de {Chosen.Describe()}."
        If Payments.Count > 0 Then k_text &= " Plățile de pe operație rămân pe această factură: " & String.Join("; ", Payments) & "."
        Return k_text
    End Function

End Class

''' <summary>The decisions of the operator: read from, and written to, <c>EF_PrimiteOperatiiExcluse</c> of the target.</summary>
Partial Friend NotInheritable Class AvcEfLinkChoices

    Public Const TableName As String = "EF_PrimiteOperatiiExcluse"

    Private Shared ReadOnly RoCulture As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")

    Private Sub New()
    End Sub

    Friend Shared Function DateText(k_date As Date) As String
        Return k_date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
    End Function

    Friend Shared Function AmountText(k_amount As Decimal) As String
        Return k_amount.ToString("N2", RoCulture)
    End Function

    Friend Shared Function Capital(k_text As String) As String
        If String.IsNullOrEmpty(k_text) Then Return k_text
        Return Char.ToUpper(k_text(0), RoCulture) & k_text.Substring(1)
    End Function

    ''' <summary>False when the script <c>sql/ME01_61_ef_legaturi_excluse.sql</c> was not run on the target yet. Server I/O: logs and rethrows.</summary>
    Public Shared Function TableExists(k_cn As MySqlConnection, Optional k_tx As MySqlTransaction = Nothing) As Boolean
        Try
            Return AvcSql.TableExists(k_cn, k_cn.Database, TableName, k_tx)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.TableExists", ex)
            Throw
        End Try
    End Function

    ''' <summary>The links left out so far: <c>IDEFTO</c> (text) ▸ the sentence recorded with the decision. Empty when the table does not exist. Server I/O: logs and rethrows.</summary>
    Public Shared Function ReadExcluded(k_cn As MySqlConnection, Optional k_tx As MySqlTransaction = Nothing) As Dictionary(Of String, String)
        Try
            Dim k_result As New Dictionary(Of String, String)(StringComparer.Ordinal)
            If Not TableExists(k_cn, k_tx) Then Return k_result
            Using k_cmd As New MySqlCommand("SELECT `IdOperatiePrimita`, `Descriere` FROM `" & TableName & "` ORDER BY `IdOperatiePrimita`", k_cn, k_tx)
                Using k_reader = k_cmd.ExecuteReader()
                    While k_reader.Read()
                        k_result(k_reader.GetInt32(0).ToString(CultureInfo.InvariantCulture)) = k_reader.GetString(1)
                    End While
                End Using
            End Using
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.ReadExcluded", ex)
            Throw
        End Try
    End Function

    ''' <summary>
    ''' Records the choices that changed, in ONE transaction: every EFT_O row of the other invoices of the operation is written (a row already there is updated in place,
    ''' never deleted and written again); the rows of the chosen invoice, and every row of an operation whose choice was taken back, are removed so the link comes back at the next migration.
    ''' Returns (rows written, rows removed). Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Save(k_cn As MySqlConnection, k_situations As IEnumerable(Of AvcEfSituation)) As (Written As Integer, Removed As Integer)
        Try
            If Not TableExists(k_cn) Then
                Throw New InvalidOperationException($"Tabelul «{TableName}» nu există în baza «{k_cn.Database}». Rulați scriptul sql/ME01_61_ef_legaturi_excluse.sql.")
            End If
            Dim k_written As Integer = 0
            Dim k_removed As Integer = 0
            Using k_tx = k_cn.BeginTransaction()
                Try
                    For Each k_situation In k_situations.Where(Function(k_s) k_s.Changed)
                        For Each k_invoice In k_situation.Invoices
                            Dim k_leftOut As Boolean = k_situation.Chosen IsNot Nothing AndAlso Not ReferenceEquals(k_invoice, k_situation.Chosen)
                            For Each k_link In k_invoice.Links
                                If k_leftOut Then
                                    k_written += Upsert(k_cn, k_tx, k_situation, k_invoice, k_link)
                                Else
                                    k_removed += Remove(k_cn, k_tx, k_link)
                                End If
                            Next
                        Next
                    Next
                    k_tx.Commit()
                Catch
                    k_tx.Rollback()
                    Throw
                End Try
            End Using
            Return (k_written, k_removed)
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.Save", ex)
            Throw
        End Try
    End Function

    Private Shared Function Upsert(k_cn As MySqlConnection, k_tx As MySqlTransaction, k_situation As AvcEfSituation, k_invoice As AvcEfInvoice, k_link As AvcEftLinkRow) As Integer
        Dim k_text As String = k_situation.LeftOutText(k_invoice)
        If k_text.Length > 1000 Then k_text = k_text.Substring(0, 997) & "..."
        Const Sql As String =
            "INSERT INTO `EF_PrimiteOperatiiExcluse` (`IdOperatiePrimita`, `IdUnitate`, `IdOperatieAccess`, `IdPrimitaAccess`, `Descriere`, `Operator`) " &
            "VALUES (@id, @unit, @operation, @invoice, @text, @user) " &
            "ON DUPLICATE KEY UPDATE `IdUnitate` = VALUES(`IdUnitate`), `IdOperatieAccess` = VALUES(`IdOperatieAccess`), `IdPrimitaAccess` = VALUES(`IdPrimitaAccess`), " &
            "`Descriere` = VALUES(`Descriere`), `Operator` = VALUES(`Operator`)"
        Using k_cmd As New MySqlCommand(Sql, k_cn, k_tx)
            k_cmd.Parameters.AddWithValue("@id", Integer.Parse(k_link.IdEfto, CultureInfo.InvariantCulture))
            k_cmd.Parameters.AddWithValue("@unit", k_situation.IdUnitate)
            k_cmd.Parameters.AddWithValue("@operation", k_situation.IdOperatie)
            k_cmd.Parameters.AddWithValue("@invoice", k_invoice.IdEft)
            k_cmd.Parameters.AddWithValue("@text", k_text)
            k_cmd.Parameters.AddWithValue("@user", Environment.UserName)
            Return k_cmd.ExecuteNonQuery()
        End Using
    End Function

    Private Shared Function Remove(k_cn As MySqlConnection, k_tx As MySqlTransaction, k_link As AvcEftLinkRow) As Integer
        Using k_cmd As New MySqlCommand("DELETE FROM `EF_PrimiteOperatiiExcluse` WHERE `IdOperatiePrimita` = @id", k_cn, k_tx)
            k_cmd.Parameters.AddWithValue("@id", Integer.Parse(k_link.IdEfto, CultureInfo.InvariantCulture))
            Return k_cmd.ExecuteNonQuery()
        End Using
    End Function

    ''' <summary>
    ''' The decisions as findings of the verification: one informative finding with a sentence for every link left out, so the operator knows exactly which invoice
    ''' did not come and why. Nothing when no choice was made. Server I/O: logs and rethrows.
    ''' </summary>
    Public Shared Function Findings(k_cn As MySqlConnection) As List(Of Finding)
        Try
            Dim k_result As New List(Of Finding)()
            Dim k_excluded = ReadExcluded(k_cn)
            If k_excluded.Count = 0 Then Return k_result
            k_result.Add(New Finding(AvcKinds.EFACTURA, FindingClass.Informativ, "EF_PrimiteOperatii", String.Empty,
                $"{k_excluded.Count} legături factură – operație sunt lăsate deoparte, după alegerea ta din «Legături e-factură». Facturile rămân neprocesate în K-BOT.", k_excluded.Count).
                WithDetail(String.Join(vbLf, k_excluded.Values)))
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("AvcEfLinkChoices.Findings", ex)
            Throw
        End Try
    End Function

End Class
