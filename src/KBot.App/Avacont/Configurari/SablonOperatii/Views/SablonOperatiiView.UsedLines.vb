Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Domain
Imports KBot.Theming

' Slice AV04-01: a line that has operations stays in its template. It can be changed (its accounts too; the operations keep their own debit and credit),
' it cannot be deleted. The server and the foreign key refuse it as well; here the operator is told before anything leaves the memory.
Partial Class SablonOperatiiView

    ' True = the line has operations and the operator was told it cannot be deleted.
    Private Function RefuseUsedLine(k_line As SablonLinieInfo) As Boolean
        If Not k_line.HasOperations Then Return False
        TellRefusal($"Operația «{CaptionOf(_current)}», rândul {TextOfLine(k_line)}: are operații înregistrate și nu se poate șterge. " &
                    "Conturile lui se pot modifica.")
        Return True
    End Function

    ' True = one line of the operation has operations, so the operation stays; the operator was told.
    Private Function RefuseUsedTemplate(k_template As SablonOperatieInfo) As Boolean
        If Not k_template.Linii.Any(Function(k_l) k_l.HasOperations) Then Return False
        TellRefusal($"Operația «{CaptionOf(k_template)}» are operații înregistrate și nu se poate șterge.")
        Return True
    End Function

    ' Checked before saving: a row without both accounts is not sent, which for a line with operations would mean deleting it. False = such a row exists;
    ' the operator was told and nothing was dropped.
    Private Function UsedLinesComplete(k_templates As IEnumerable(Of SablonOperatieInfo)) As Boolean
        For Each k_template As SablonOperatieInfo In k_templates
            Dim k_line As SablonLinieInfo = k_template.Linii.FirstOrDefault(Function(k_l) k_l.HasOperations AndAlso IsIncompleteLine(k_l))
            If k_line Is Nothing Then Continue For
            TellRefusal($"Operația «{CaptionOf(k_template)}», rândul {TextOfLine(k_line)}: are operații înregistrate, deci rămâne în operație. " &
                        "Completați contul debitor și contul creditor.")
            Return False
        Next
        Return True
    End Function

    ' A line as the operator reads it: its form or its classification, then the two accounts.
    Private Function TextOfLine(k_line As SablonLinieInfo) As String
        Dim k_parts As New List(Of String)()
        If Not String.IsNullOrEmpty(k_line.Forma) Then k_parts.Add($"forma {k_line.Forma}")
        Dim k_clsf As String = ClsfText(k_line.IdClsf)
        If Not IsTypeM() AndAlso k_clsf.Length > 0 Then k_parts.Add($"clasificația {k_clsf}")
        k_parts.Add($"debit {TextOfAccount(k_line.ContDebit, k_line.AnaliticDebit)}")
        k_parts.Add($"credit {TextOfAccount(k_line.ContCredit, k_line.AnaliticCredit)}")
        Return "(" & String.Join(", ", k_parts) & ")"
    End Function

    Private Shared Function TextOfAccount(k_account As Integer, k_analytic As String) As String
        If k_account <= 0 Then Return "necompletat"
        Return k_account.ToString(CultureInfo.InvariantCulture) & If(String.IsNullOrEmpty(k_analytic), String.Empty, "." & k_analytic)
    End Function

    Private Sub TellRefusal(k_message As String)
        SetStatus(k_message)
        KBotMessage.Show(Me, k_message, "Șabloane de operații", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
