Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Linq
Imports System.Xml.Linq

''' <summary>
''' One line of an Excel file of finantare.org (slice AV25-01): the whole budget of a version («Download Excel», columns
''' «Total Buget» and «Trimestrul 1..4») or the influences of a rectification («Download influente excel», the same columns
''' with «Influente» in front). A cell the file leaves empty counts as zero.
''' </summary>
Public NotInheritable Class FinantareExcelLinie
    ''' <summary>The source of financing: «A», «E»...</summary>
    Public Property Sursa As String = String.Empty
    ''' <summary>The functional code as the operator reads it: «65.04.02».</summary>
    Public Property Cf As String = String.Empty
    ''' <summary>The economic code: «20.01.01». Empty on a revenue line.</summary>
    Public Property Ce As String = String.Empty
    ''' <summary>The name of the economic code (the functional one on a revenue line).</summary>
    Public Property Denumire As String = String.Empty
    Public Property Trim1 As Decimal
    Public Property Trim2 As Decimal
    Public Property Trim3 As Decimal
    Public Property Trim4 As Decimal

    ''' <summary>The four quarters added up (the file's own total is not read: K-BOT's total is the quarters' sum too).</summary>
    Public ReadOnly Property Total As Decimal
        Get
            Return Trim1 + Trim2 + Trim3 + Trim4
        End Get
    End Property

    ''' <summary>A line with no economic code is a revenue line.</summary>
    Public ReadOnly Property Venit As Boolean
        Get
            Return Ce.Length = 0
        End Get
    End Property

    ''' <summary>The functional code without dots, as <c>Clasificatii.ClsfF</c> writes it: «650402».</summary>
    Public ReadOnly Property ClsfF As String
        Get
            Return Cf.Replace(".", String.Empty)
        End Get
    End Property

    ''' <summary>The economic code without dots, as <c>Clasificatii.ClsfE</c> writes it: «200101».</summary>
    Public ReadOnly Property ClsfE As String
        Get
            Return Ce.Replace(".", String.Empty)
        End Get
    End Property
End Class

''' <summary>An Excel file of finantare.org read whole: the unit it belongs to and its lines.</summary>
Public NotInheritable Class FinantareExcel
    ''' <summary>The fiscal code of the unit (column «CodFiscal»), normalized like <see cref="FinantareExcelReader.NormalizeCui"/>; empty when the file has no line.</summary>
    Public Property CuiUnitate As String = String.Empty
    Public ReadOnly Property Linii As New List(Of FinantareExcelLinie)()
    ''' <summary>True when the columns are «Influente Trimestrul N»: the file holds only what changed, not the budget.</summary>
    Public Property DoarInfluente As Boolean
End Class

''' <summary>
''' Reads the .xlsx that «Download Excel» / «Download influente excel» of finantare.org gives. No library: an .xlsx is a zip whose first
''' sheet holds the rows, and the header row (row 1) names the columns, so the columns are found by their names, not by their letters.
''' Throws <see cref="FormatException"/> on a file that is not that table (no logging here: KBot.Domain cannot reach the error log;
''' the caller logs).
''' </summary>
Public NotInheritable Class FinantareExcelReader

    Private Shared ReadOnly MainNs As XNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"

    Private Sub New()
    End Sub

    ''' <summary>
    ''' A fiscal code made comparable (slice ORG0-02): letters and digits only, upper case, a leading «RO» before a digit
    ''' dropped. The same rule the server applies (<c>utils/partner_accounts.normalize_cui</c>): change both or none.
    ''' </summary>
    Public Shared Function NormalizeCui(k_value As String) As String
        Dim k_clean As String = New String(If(k_value, String.Empty).Where(Function(k_ch) Char.IsLetterOrDigit(k_ch)).ToArray()).ToUpperInvariant()
        If k_clean.Length > 2 AndAlso k_clean.StartsWith("RO", StringComparison.Ordinal) AndAlso Char.IsDigit(k_clean(2)) Then
            k_clean = k_clean.Substring(2)
        End If
        Return k_clean
    End Function

    Public Shared Function ReadFile(k_path As String) As FinantareExcel
        If String.IsNullOrWhiteSpace(k_path) Then Throw New ArgumentException("path is empty.", NameOf(k_path))
        Try
            Using k_zip As ZipArchive = ZipFile.OpenRead(k_path)
                Dim k_strings As List(Of String) = ReadSharedStrings(k_zip)
                Dim k_sheet As ZipArchiveEntry = k_zip.Entries.
                    Where(Function(k_e) k_e.FullName.StartsWith("xl/worksheets/", StringComparison.OrdinalIgnoreCase) AndAlso
                                        k_e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase)).
                    OrderBy(Function(k_e) k_e.FullName, StringComparer.Ordinal).FirstOrDefault()
                If k_sheet Is Nothing Then Throw New FormatException("Fișierul Excel nu are nicio foaie de calcul.")
                Using k_stream As Stream = k_sheet.Open()
                    Return ParseSheet(XDocument.Load(k_stream), k_strings)
                End Using
            End Using
        Catch ex As InvalidDataException
            Throw New FormatException("Fișierul descărcat nu este un Excel (.xlsx) valid.", ex)
        End Try
    End Function

    Private Shared Function ReadSharedStrings(k_zip As ZipArchive) As List(Of String)
        Dim k_out As New List(Of String)()
        Dim k_entry As ZipArchiveEntry = k_zip.GetEntry("xl/sharedStrings.xml")
        If k_entry Is Nothing Then Return k_out
        Using k_stream As Stream = k_entry.Open()
            Dim k_doc As XDocument = XDocument.Load(k_stream)
            For Each k_si As XElement In k_doc.Descendants(MainNs + "si")
                ' A text can be cut in runs (rich text): the runs are joined.
                k_out.Add(String.Concat(k_si.Descendants(MainNs + "t").Select(Function(k_t) k_t.Value)))
            Next
        End Using
        Return k_out
    End Function

    Private Shared Function ParseSheet(k_doc As XDocument, k_strings As List(Of String)) As FinantareExcel
        Dim k_rows As New List(Of Dictionary(Of Integer, String))()
        For Each k_row As XElement In k_doc.Descendants(MainNs + "row")
            Dim k_cells As New Dictionary(Of Integer, String)()
            For Each k_cell As XElement In k_row.Elements(MainNs + "c")
                Dim k_ref As XAttribute = k_cell.Attribute("r")
                If k_ref Is Nothing Then Continue For
                k_cells(ColumnIndex(k_ref.Value)) = CellText(k_cell, k_strings)
            Next
            k_rows.Add(k_cells)
        Next
        If k_rows.Count = 0 Then Throw New FormatException("Fișierul Excel este gol.")

        ' Header row: name (lower case) -> column.
        Dim k_header As New Dictionary(Of String, Integer)(StringComparer.Ordinal)
        Dim k_quarter(3) As Integer
        For k_i As Integer = 0 To 3
            k_quarter(k_i) = -1
        Next
        For Each k_pair As KeyValuePair(Of Integer, String) In k_rows(0)
            Dim k_name As String = k_pair.Value.Trim().ToLowerInvariant()
            If k_name.Length = 0 Then Continue For
            If Not k_header.ContainsKey(k_name) Then k_header.Add(k_name, k_pair.Key)
            For k_i As Integer = 0 To 3
                If k_name.Contains("trimestrul " & (k_i + 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal) Then k_quarter(k_i) = k_pair.Key
            Next
        Next
        Dim k_cui As Integer = RequireColumn(k_header, "codfiscal")
        Dim k_sursa As Integer = RequireColumn(k_header, "sursa")
        Dim k_cf As Integer = RequireColumn(k_header, "cf")
        Dim k_ce As Integer = RequireColumn(k_header, "ce")
        Dim k_ceDen As Integer = If(k_header.ContainsKey("ce denumire"), k_header("ce denumire"), -1)
        Dim k_cfDen As Integer = If(k_header.ContainsKey("cf denumire"), k_header("cf denumire"), -1)
        For k_i As Integer = 0 To 3
            If k_quarter(k_i) < 0 Then Throw New FormatException($"Fișierul Excel nu are coloana «Trimestrul {k_i + 1}».")
        Next

        Dim k_result As New FinantareExcel() With {
            .DoarInfluente = k_header.Keys.Any(Function(k_h) k_h.Contains("influente trimestrul", StringComparison.Ordinal))}
        For k_r As Integer = 1 To k_rows.Count - 1
            Dim k_cells As Dictionary(Of Integer, String) = k_rows(k_r)
            Dim k_cfText As String = Text(k_cells, k_cf)
            If k_cfText.Length = 0 Then Continue For
            If k_result.CuiUnitate.Length = 0 Then k_result.CuiUnitate = NormalizeCui(Text(k_cells, k_cui))
            Dim k_line As New FinantareExcelLinie() With {
                .Sursa = Text(k_cells, k_sursa), .Cf = k_cfText, .Ce = Text(k_cells, k_ce),
                .Trim1 = Amount(k_cells, k_quarter(0), k_r), .Trim2 = Amount(k_cells, k_quarter(1), k_r),
                .Trim3 = Amount(k_cells, k_quarter(2), k_r), .Trim4 = Amount(k_cells, k_quarter(3), k_r)}
            k_line.Denumire = If(k_line.Venit, Text(k_cells, k_cfDen), Text(k_cells, k_ceDen))
            k_result.Linii.Add(k_line)
        Next
        Return k_result
    End Function

    Private Shared Function RequireColumn(k_header As Dictionary(Of String, Integer), k_name As String) As Integer
        Dim k_index As Integer = 0
        If Not k_header.TryGetValue(k_name, k_index) Then
            Throw New FormatException($"Fișierul Excel nu are coloana «{k_name}».")
        End If
        Return k_index
    End Function

    Private Shared Function Text(k_cells As Dictionary(Of Integer, String), k_column As Integer) As String
        Dim k_value As String = Nothing
        If k_column >= 0 AndAlso k_cells.TryGetValue(k_column, k_value) Then Return If(k_value, String.Empty).Trim()
        Return String.Empty
    End Function

    ' An empty cell is zero; a text that is not a number is a damaged file, not a zero.
    Private Shared Function Amount(k_cells As Dictionary(Of Integer, String), k_column As Integer, k_rowIndex As Integer) As Decimal
        Dim k_text As String = Text(k_cells, k_column)
        If k_text.Length = 0 Then Return 0D
        Dim k_value As Decimal
        If Not Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_value) Then
            Throw New FormatException($"Valoare care nu este număr în fișierul Excel (rândul {k_rowIndex + 1}): «{k_text}».")
        End If
        Return k_value
    End Function

    Private Shared Function CellText(k_cell As XElement, k_strings As List(Of String)) As String
        Dim k_type As String = If(k_cell.Attribute("t") Is Nothing, String.Empty, k_cell.Attribute("t").Value)
        If String.Equals(k_type, "inlineStr", StringComparison.Ordinal) Then
            Return String.Concat(k_cell.Descendants(MainNs + "t").Select(Function(k_t) k_t.Value))
        End If
        Dim k_v As XElement = k_cell.Element(MainNs + "v")
        If k_v Is Nothing Then Return String.Empty
        If String.Equals(k_type, "s", StringComparison.Ordinal) Then
            Dim k_index As Integer
            If Integer.TryParse(k_v.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, k_index) AndAlso
               k_index >= 0 AndAlso k_index < k_strings.Count Then Return k_strings(k_index)
            Return String.Empty
        End If
        Return k_v.Value
    End Function

    ' «A» = 0, «B» = 1, ... «AA» = 26 (the letters of a cell reference such as «AB12»).
    Private Shared Function ColumnIndex(k_reference As String) As Integer
        Dim k_index As Integer = 0
        For Each k_ch As Char In k_reference
            If Not Char.IsLetter(k_ch) Then Exit For
            k_index = k_index * 26 + (AscW(Char.ToUpperInvariant(k_ch)) - AscW("A"c) + 1)
        Next
        Return k_index - 1
    End Function
End Class
