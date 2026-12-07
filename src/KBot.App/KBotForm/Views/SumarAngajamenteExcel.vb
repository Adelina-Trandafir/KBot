Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' Slice 0097-14 -- reads FOREXE's export «informatii_complete_angajamente_active.xlsx» (the file the robot downloads with
''' «Afisare informatii complete angajamente active» -> «Export XLS»). The sheet has three merged header rows and then one
''' row per angajament AND indicator. The layout is checked first: a file whose headers are not where they were when this
''' was written is refused with a message, never read column by column into wrong figures.
''' </summary>
Friend NotInheritable Class SumarAngajamenteExcel

    ' Columns (1-based), as in the file seen on 04.12.2026.
    Private Const ColNr As Integer = 1
    Private Const ColInstitutie As Integer = 2
    Private Const ColDataCreare As Integer = 4
    Private Const ColDataDerulare As Integer = 5
    Private Const ColCodAngajament As Integer = 6
    Private Const ColIndicatorAng As Integer = 7
    Private Const ColDescriere As Integer = 8
    Private Const ColCodProgram As Integer = 9
    Private Const ColSector As Integer = 12
    Private Const ColSursa As Integer = 13
    Private Const ColCodIndicator As Integer = 14
    Private Const ColDenumireIndicator As Integer = 15
    Private Const ColCreditBugetar As Integer = 17          ' Prevedere bugetara / Credit bugetar / An curent
    Private Const ColRezDefinitive As Integer = 22          ' Rezervari definitive / Credit bugetar rezervat definitiv / An curent
    Private Const ColReceptiiAniPrec As Integer = 23
    Private Const ColReceptiiAnCurent As Integer = 24
    Private Const ColPlatiTrezorPrec As Integer = 25
    Private Const ColPlatiNonTrezorPrec As Integer = 26
    Private Const ColPlatiTrezorCurent As Integer = 27
    Private Const ColPlatiNonTrezorCurent As Integer = 28
    Private Const ColStare As Integer = 29

    Private Const FirstDataRow As Integer = 4

    Private Sub New()
    End Sub

    ''' <summary>
    ''' The lines of the file, in the order of the file. Throws <see cref="InvalidDataException"/> (a sentence the operator can
    ''' read) for a file that is not the expected export or holds a figure that is not a number.
    ''' </summary>
    Friend Shared Function Read(k_path As String) As List(Of SumarAngajamentFx)
        Try
            If String.IsNullOrWhiteSpace(k_path) Then Throw New ArgumentException("Calea fișierului este goală.", NameOf(k_path))
            Dim k_sheets As List(Of XlsxSheet) = XlsxReader.Read(k_path)
            Dim k_sheet As XlsxSheet = k_sheets.FirstOrDefault(Function(k_s) Not k_s.Hidden)
            If k_sheet Is Nothing Then Throw New InvalidDataException("Fișierul Excel nu conține nicio foaie vizibilă.")
            CheckLayout(k_sheet)

            Dim k_result As New List(Of SumarAngajamentFx)()
            For k_row As Integer = FirstDataRow To k_sheet.LastRow
                Dim k_cod As String = k_sheet.Text(k_row, ColCodAngajament).Trim()
                If k_cod.Length = 0 Then Continue For   ' an empty row, not a line
                Dim k_line As New SumarAngajamentFx() With {
                    .Nr = CInt(Math.Round(Number(k_sheet, k_row, ColNr))),
                    .Institutie = k_sheet.Text(k_row, ColInstitutie).Trim(),
                    .CodAngajament = k_cod,
                    .CodIndicatorAng = k_sheet.Text(k_row, ColIndicatorAng).Trim(),
                    .Descriere = k_sheet.Text(k_row, ColDescriere).Trim(),
                    .CodIndicator = k_sheet.Text(k_row, ColCodIndicator).Trim(),
                    .DenumireIndicator = k_sheet.Text(k_row, ColDenumireIndicator).Trim(),
                    .CodProgram = k_sheet.Text(k_row, ColCodProgram).Trim(),
                    .CodSector = k_sheet.Text(k_row, ColSector).Trim(),
                    .CodSursa = k_sheet.Text(k_row, ColSursa).Trim(),
                    .DataCreare = k_sheet.Text(k_row, ColDataCreare).Trim(),
                    .DataDerulare = k_sheet.Text(k_row, ColDataDerulare).Trim(),
                    .Stare = k_sheet.Text(k_row, ColStare).Trim(),
                    .CreditBugetar = Number(k_sheet, k_row, ColCreditBugetar),
                    .RezervariDefinitive = Number(k_sheet, k_row, ColRezDefinitive),
                    .Receptii = Number(k_sheet, k_row, ColReceptiiAniPrec) + Number(k_sheet, k_row, ColReceptiiAnCurent),
                    .Plati = Number(k_sheet, k_row, ColPlatiTrezorPrec) + Number(k_sheet, k_row, ColPlatiNonTrezorPrec) +
                             Number(k_sheet, k_row, ColPlatiTrezorCurent) + Number(k_sheet, k_row, ColPlatiNonTrezorCurent)}
                If k_line.CodIndicatorAng.Length = 0 Then
                    Throw New InvalidDataException($"Rândul {k_row} din Excel (angajamentul {k_cod}) nu are «Indicator angajament».")
                End If
                k_result.Add(k_line)
            Next
            Return k_result
        Catch ex As Exception
            GlobalErrorLog.Write("SumarAngajamenteExcel.Read", ex)
            Throw
        End Try
    End Function

    ' The headers that anchor the layout: if one of them moved, the columns above are no longer these figures.
    Private Shared Sub CheckLayout(k_sheet As XlsxSheet)
        Dim k_expected As (Row As Integer, Col As Integer, Text As String)() = {
            (1, ColCodAngajament, "cod angajament"),
            (1, ColIndicatorAng, "indicator angajament"),
            (1, ColCodIndicator, "cod indicator"),
            (1, 16, "prevedere bugetara"),
            (2, ColCreditBugetar, "credit bugetar"),
            (1, 18, "rezervari initiale"),
            (1, 20, "rezervari definitive"),
            (2, ColRezDefinitive, "credit bugetar rezervat definitiv"),
            (1, ColReceptiiAniPrec, "receptii"),
            (1, ColPlatiTrezorPrec, "plati"),
            (1, ColStare, "stare angajament")}
        For Each k_e In k_expected
            Dim k_found As String = Plain(k_sheet.Text(k_e.Row, k_e.Col))
            If Not String.Equals(k_found, k_e.Text, StringComparison.Ordinal) Then
                Throw New InvalidDataException(
                    $"Excel-ul descărcat din FOREXE nu are forma așteptată: în celula {ColumnName(k_e.Col)}{k_e.Row} se aștepta «{k_e.Text}», " &
                    $"dar scrie «{k_sheet.Text(k_e.Row, k_e.Col)}». Nu am citit cifrele, ca să nu apară valori puse pe coloane greșite.")
            End If
        Next
    End Sub

    ' An empty cell is 0 (FOREXE leaves a cell without a figure empty); text that is not a number is an error that names the cell.
    Private Shared Function Number(k_sheet As XlsxSheet, k_row As Integer, k_col As Integer) As Decimal
        Dim k_text As String = k_sheet.Text(k_row, k_col).Trim()
        If k_text.Length = 0 Then Return 0D
        Dim k_value As Decimal
        If Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_value) Then Return k_value
        Throw New InvalidDataException($"În Excel, celula {ColumnName(k_col)}{k_row} nu conține un număr: «{k_text}».")
    End Function

    ' Lower case, without diacritics, single spaces: the header compared on its words only.
    Private Shared Function Plain(k_text As String) As String
        Dim k_decomposed As String = k_text.Normalize(NormalizationForm.FormD)
        Dim k_sb As New StringBuilder(k_decomposed.Length)
        For Each k_ch As Char In k_decomposed
            If CharUnicodeInfo.GetUnicodeCategory(k_ch) <> UnicodeCategory.NonSpacingMark Then k_sb.Append(k_ch)
        Next
        Return String.Join(" ", k_sb.ToString().ToLowerInvariant().Split(New Char() {" "c, ChrW(160), ControlChars.Tab, ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries))
    End Function

    Private Shared Function ColumnName(k_col As Integer) As String
        Dim k_name As String = String.Empty
        Dim k_n As Integer = k_col
        Do While k_n > 0
            Dim k_rest As Integer = (k_n - 1) Mod 26
            k_name = ChrW(65 + k_rest) & k_name
            k_n = (k_n - 1) \ 26
        Loop
        Return k_name
    End Function

End Class
