Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Linq
Imports System.Text
Imports System.Xml.Linq

''' <summary>One sheet of an .xlsx file: its name, whether it is hidden, and the text of its cells (row number and column number start at 1).</summary>
Public NotInheritable Class XlsxSheet

    Public Sub New(k_name As String, k_hidden As Boolean, k_cells As Dictionary(Of Integer, Dictionary(Of Integer, String)))
        Name = k_name
        Hidden = k_hidden
        Cells = k_cells
    End Sub

    Public ReadOnly Property Name As String
    Public ReadOnly Property Hidden As Boolean
    ''' <summary>Row number ▸ column number ▸ the text of the cell. A cell without a value is not there.</summary>
    Public ReadOnly Property Cells As Dictionary(Of Integer, Dictionary(Of Integer, String))

    ''' <summary>The last row that has a value; 0 for an empty sheet.</summary>
    Public ReadOnly Property LastRow As Integer
        Get
            Return If(Cells.Count = 0, 0, Cells.Keys.Max())
        End Get
    End Property

    ''' <summary>The text of a cell, empty when there is none.</summary>
    Public Function Text(k_row As Integer, k_column As Integer) As String
        Dim k_columns As Dictionary(Of Integer, String) = Nothing
        Dim k_value As String = Nothing
        If Cells.TryGetValue(k_row, k_columns) AndAlso k_columns.TryGetValue(k_column, k_value) Then Return k_value
        Return String.Empty
    End Function
End Class

''' <summary>
''' Slice AV20-07: reads an .xlsx file without any library (a zip of XML files): the sheets in the order of the workbook, hidden ones marked, and the TEXT of every cell
''' exactly as the file keeps it (a number as the digits Excel stored, a string as it is). Nothing is converted or rounded. The file may be open in Excel. A file that is not an
''' .xlsx (an old .xls, a damaged file) throws <see cref="InvalidDataException"/> with a message the operator can read.
''' </summary>
Public NotInheritable Class XlsxReader

    Private Shared ReadOnly Main As XNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
    Private Shared ReadOnly Rel As XNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
    Private Shared ReadOnly Pkg As XNamespace = "http://schemas.openxmlformats.org/package/2006/relationships"

    Private Sub New()
    End Sub

    ''' <summary>I/O: logs and rethrows.</summary>
    Public Shared Function Read(k_path As String) As List(Of XlsxSheet)
        Try
            ArgumentException.ThrowIfNullOrWhiteSpace(k_path)
            Using k_stream As New FileStream(k_path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite Or FileShare.Delete)
                Dim k_archive As ZipArchive
                Try
                    k_archive = New ZipArchive(k_stream, ZipArchiveMode.Read)
                Catch ex As InvalidDataException
                    Throw New InvalidDataException("Fișierul nu este un registru Excel .xlsx (un fișier .xls vechi se salvează întâi ca .xlsx).", ex)
                End Try
                Using k_archive
                    Dim k_workbook As XDocument = Load(k_archive, "xl/workbook.xml")
                    If k_workbook Is Nothing Then Throw New InvalidDataException("Fișierul nu este un registru Excel .xlsx.")
                    Dim k_targets As Dictionary(Of String, String) = Targets(k_archive)
                    Dim k_strings As List(Of String) = SharedStrings(k_archive)
                    Dim k_result As New List(Of XlsxSheet)()
                    For Each k_sheet As XElement In k_workbook.Root.Descendants(Main + "sheet")
                        Dim k_id As String = CStr(k_sheet.Attribute(Rel + "id"))
                        Dim k_target As String = Nothing
                        If k_id Is Nothing OrElse Not k_targets.TryGetValue(k_id, k_target) Then Continue For
                        Dim k_doc As XDocument = Load(k_archive, k_target)
                        If k_doc Is Nothing Then Continue For
                        Dim k_state As String = CStr(k_sheet.Attribute("state"))
                        k_result.Add(New XlsxSheet(If(CStr(k_sheet.Attribute("name")), String.Empty),
                                                   String.Equals(k_state, "hidden", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(k_state, "veryHidden", StringComparison.OrdinalIgnoreCase),
                                                   Cells(k_doc, k_strings)))
                    Next
                    Return k_result
                End Using
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("XlsxReader.Read", ex)
            Throw
        End Try
    End Function

    Private Shared Function Load(k_archive As ZipArchive, k_name As String) As XDocument
        Dim k_entry As ZipArchiveEntry = k_archive.GetEntry(k_name)
        If k_entry Is Nothing Then Return Nothing
        Using k_in As Stream = k_entry.Open()
            Return XDocument.Load(k_in)
        End Using
    End Function

    ' relationship id ▸ the path of the part inside the zip.
    Private Shared Function Targets(k_archive As ZipArchive) As Dictionary(Of String, String)
        Dim k_result As New Dictionary(Of String, String)(StringComparer.Ordinal)
        Dim k_rels As XDocument = Load(k_archive, "xl/_rels/workbook.xml.rels")
        If k_rels Is Nothing Then Return k_result
        For Each k_rel As XElement In k_rels.Root.Descendants(Pkg + "Relationship")
            Dim k_id As String = CStr(k_rel.Attribute("Id"))
            Dim k_target As String = CStr(k_rel.Attribute("Target"))
            If k_id Is Nothing OrElse k_target Is Nothing Then Continue For
            k_result(k_id) = If(k_target.StartsWith("/", StringComparison.Ordinal), k_target.TrimStart("/"c), "xl/" & k_target)
        Next
        Return k_result
    End Function

    Private Shared Function SharedStrings(k_archive As ZipArchive) As List(Of String)
        Dim k_result As New List(Of String)()
        Dim k_doc As XDocument = Load(k_archive, "xl/sharedStrings.xml")
        If k_doc Is Nothing Then Return k_result
        For Each k_si As XElement In k_doc.Root.Elements(Main + "si")
            ' the text of the runs (rich text) in order; the phonetic hints (rPh) are not text of the cell
            k_result.Add(String.Concat(k_si.Descendants(Main + "t").Where(Function(k_t) k_t.Parent IsNot Nothing AndAlso k_t.Parent.Name <> Main + "rPh").Select(Function(k_t) k_t.Value)))
        Next
        Return k_result
    End Function

    Private Shared Function Cells(k_doc As XDocument, k_strings As List(Of String)) As Dictionary(Of Integer, Dictionary(Of Integer, String))
        Dim k_result As New Dictionary(Of Integer, Dictionary(Of Integer, String))()
        Dim k_nextRow As Integer = 0
        For Each k_row As XElement In k_doc.Descendants(Main + "row")
            k_nextRow += 1
            Dim k_rowNumber As Integer = k_nextRow
            Dim k_declared As Integer
            If Integer.TryParse(CStr(k_row.Attribute("r")), NumberStyles.Integer, CultureInfo.InvariantCulture, k_declared) Then k_rowNumber = k_declared
            k_nextRow = k_rowNumber
            Dim k_nextColumn As Integer = 0
            For Each k_cell As XElement In k_row.Elements(Main + "c")
                k_nextColumn += 1
                Dim k_column As Integer = k_nextColumn
                Dim k_ref As String = CStr(k_cell.Attribute("r"))
                If k_ref IsNot Nothing Then k_column = ColumnOf(k_ref, k_column)
                k_nextColumn = k_column
                Dim k_text As String = TextOf(k_cell, k_strings)
                If k_text.Length = 0 Then Continue For
                Dim k_columns As Dictionary(Of Integer, String) = Nothing
                If Not k_result.TryGetValue(k_rowNumber, k_columns) Then
                    k_columns = New Dictionary(Of Integer, String)()
                    k_result(k_rowNumber) = k_columns
                End If
                k_columns(k_column) = k_text
            Next
        Next
        Return k_result
    End Function

    ' «B12» ▸ 2.
    Private Shared Function ColumnOf(k_ref As String, k_fallback As Integer) As Integer
        Dim k_number As Integer = 0
        For Each k_char As Char In k_ref
            If k_char >= "A"c AndAlso k_char <= "Z"c Then
                k_number = k_number * 26 + (AscW(k_char) - AscW("A"c) + 1)
            ElseIf k_char >= "a"c AndAlso k_char <= "z"c Then
                k_number = k_number * 26 + (AscW(k_char) - AscW("a"c) + 1)
            Else
                Exit For
            End If
        Next
        Return If(k_number > 0, k_number, k_fallback)
    End Function

    Private Shared Function TextOf(k_cell As XElement, k_strings As List(Of String)) As String
        Dim k_type As String = CStr(k_cell.Attribute("t"))
        If String.Equals(k_type, "inlineStr", StringComparison.Ordinal) Then
            Return String.Concat(k_cell.Descendants(Main + "t").Select(Function(k_t) k_t.Value))
        End If
        Dim k_value As XElement = k_cell.Element(Main + "v")
        If k_value Is Nothing Then Return String.Empty
        If String.Equals(k_type, "s", StringComparison.Ordinal) Then
            Dim k_index As Integer
            Return If(Integer.TryParse(k_value.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, k_index) AndAlso k_index >= 0 AndAlso k_index < k_strings.Count,
                      k_strings(k_index), String.Empty)
        End If
        If String.Equals(k_type, "b", StringComparison.Ordinal) Then Return If(k_value.Value = "1", "TRUE", "FALSE")
        Return k_value.Value
    End Function

End Class
