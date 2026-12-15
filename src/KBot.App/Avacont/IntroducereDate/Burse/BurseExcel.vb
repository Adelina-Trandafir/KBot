Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Text
Imports KBot.Common
Imports KBot.Domain

''' <summary>A sheet of the scholarship file read for the import: the rows, or what is wrong with its header.</summary>
Public NotInheritable Class BurseExcelFoaie
    Public Property Nume As String = String.Empty
    ''' <summary>Hidden sheets are not offered (the file of the operator carries an empty hidden one).</summary>
    Public Property Ascunsa As Boolean
    ''' <summary>The headers the sheet lacks, written as in the model file; empty = the sheet can be read.</summary>
    Public Property LipsaAntet As IReadOnlyList(Of String) = New List(Of String)()
    Public Property Randuri As IReadOnlyList(Of BurseImportRand) = New List(Of BurseImportRand)()
    ''' <summary>The sum of the amounts that read as numbers, for the operator to compare with the total of the file.</summary>
    Public Property Total As Decimal

    Public ReadOnly Property Valida As Boolean
        Get
            Return Not Ascunsa AndAlso LipsaAntet.Count = 0
        End Get
    End Property
End Class

''' <summary>
''' Slice AV20-07: the scholarship file as the page reads it (plan <c>PLAN_AV_BURSE.md</c> §1.1 and D7): one sheet = one bank; the first row names the columns
''' («Nr. Crt.», «Nume si prenume copil», «Clasa», «Tip bursa», «Cont IBAN», «Nume si prenume titular cont», «CNP Titular», «Suma») in any order, found by their
''' text without the diacritics, the case and the punctuation. A row is read when it has a child or a holder (the total row of the file has neither). The text of every cell goes
''' to the server as it is: the server checks and cleans it (CNP, IBAN, amount). Files with another structure are a later step (D12).
''' </summary>
Public NotInheritable Class BurseExcel

    Private Shared ReadOnly Headers As (Key As String, Label As String)() = {
        ("nrcrt", "Nr. Crt."), ("numesiprenumecopil", "Nume si prenume copil"), ("clasa", "Clasa"), ("tipbursa", "Tip bursa"), ("contiban", "Cont IBAN"),
        ("numesiprenumetitularcont", "Nume si prenume titular cont"), ("cnptitular", "CNP Titular"), ("suma", "Suma")}

    ' Clasa is not saved by the «Burse» import (plan §5): it is not needed for the file to be read; the list of «Stat burse» keeps it.
    Private Shared ReadOnly Optional_ As String() = {"clasa"}

    Private Sub New()
    End Sub

    ''' <summary>Reads every sheet of the file. I/O: logs and rethrows (an invalid file throws a message the operator can read).</summary>
    Public Shared Function Read(k_path As String) As List(Of BurseExcelFoaie)
        Try
            Return XlsxReader.Read(k_path).Select(AddressOf FromSheet).ToList()
        Catch ex As Exception
            GlobalErrorLog.Write("BurseExcel.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Function FromSheet(k_sheet As XlsxSheet) As BurseExcelFoaie
        Dim k_result As New BurseExcelFoaie() With {.Nume = k_sheet.Name, .Ascunsa = k_sheet.Hidden}
        If k_sheet.Hidden OrElse k_sheet.LastRow = 0 Then Return k_result
        Dim k_columns As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Dim k_headerRow As Dictionary(Of Integer, String) = Nothing
        If k_sheet.Cells.TryGetValue(1, k_headerRow) Then
            For Each k_pair In k_headerRow
                Dim k_key As String = Normal(k_pair.Value)
                If k_key.Length > 0 AndAlso Not k_columns.ContainsKey(k_key) Then k_columns(k_key) = k_pair.Key
            Next
        End If
        Dim k_missing As List(Of String) = Headers.Where(Function(k_h) Not k_columns.ContainsKey(k_h.Key) AndAlso Not Optional_.Contains(k_h.Key)).Select(Function(k_h) k_h.Label).ToList()
        k_result.LipsaAntet = k_missing
        If k_missing.Count > 0 Then Return k_result
        Dim k_rows As New List(Of BurseImportRand)()
        Dim k_total As Decimal = 0D
        For k_row As Integer = 2 To k_sheet.LastRow
            Dim k_child As String = k_sheet.Text(k_row, k_columns("numesiprenumecopil")).Trim()
            Dim k_holder As String = k_sheet.Text(k_row, k_columns("numesiprenumetitularcont")).Trim()
            If k_child.Length = 0 AndAlso k_holder.Length = 0 Then Continue For
            Dim k_sum As String = k_sheet.Text(k_row, k_columns("suma")).Trim()
            Dim k_classColumn As Integer
            Dim k_class As String = If(k_columns.TryGetValue("clasa", k_classColumn), k_sheet.Text(k_row, k_classColumn).Trim(), String.Empty)
            Dim k_number As Decimal
            If Decimal.TryParse(k_sum, NumberStyles.Float, CultureInfo.InvariantCulture, k_number) Then k_total += k_number
            k_rows.Add(New BurseImportRand() With {
                .Rand = k_row, .NrCrt = k_sheet.Text(k_row, k_columns("nrcrt")).Trim(), .Copil = k_child, .Clasa = k_class, .Titular = k_holder,
                .Cnp = k_sheet.Text(k_row, k_columns("cnptitular")).Trim(), .Iban = k_sheet.Text(k_row, k_columns("contiban")).Trim(), .Suma = k_sum,
                .Explicatie = k_sheet.Text(k_row, k_columns("tipbursa")).Trim()})
        Next
        k_result.Randuri = k_rows
        k_result.Total = k_total
        Return k_result
    End Function

    ' A header without the diacritics, the case, the spaces and the punctuation: «Nr. Crt.» and «nr crt» are the same column.
    Private Shared Function Normal(k_text As String) As String
        Dim k_decomposed As String = If(k_text, String.Empty).Normalize(NormalizationForm.FormD)
        Dim k_result As New StringBuilder()
        For Each k_char As Char In k_decomposed
            If CharUnicodeInfo.GetUnicodeCategory(k_char) = UnicodeCategory.NonSpacingMark Then Continue For
            If Char.IsLetterOrDigit(k_char) Then k_result.Append(Char.ToLowerInvariant(k_char))
        Next
        Return k_result.ToString()
    End Function

End Class
