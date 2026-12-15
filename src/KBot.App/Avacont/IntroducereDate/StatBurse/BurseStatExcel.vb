Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Linq
Imports System.Security
Imports System.Text
Imports KBot.Common
Imports KBot.Domain

''' <summary>
''' The documents of a statement (slice BRS0-02), as one .xlsx of three sheets made from the same saved version: the nominal
''' statement, the totals and the cash list. Neither CNP nor IBAN is written: no approved layout asks for them. A statement that
''' is not validated is marked «IN LUCRU». The file is written by hand (a zip of XML parts), as the other AVACONT exports are.
''' </summary>
Public NotInheritable Class BurseStatExcel

    Private Sub New()
    End Sub

    ' A row of a sheet: its cells and whether it is printed bold. A cell is a text, a Decimal (amount) or an Integer (count).
    Private NotInheritable Class Line
        Public ReadOnly Cells As Object()
        Public ReadOnly Bold As Boolean

        Public Sub New(k_bold As Boolean, ParamArray k_cells As Object())
            Bold = k_bold
            Cells = k_cells
        End Sub
    End Class

    Public Shared Function Build(k_stat As StatBurseStat, k_unit As String, k_subunit As String) As Byte()
        Try
            ArgumentNullException.ThrowIfNull(k_stat)
            Using k_stream As New MemoryStream()
                Using k_zip As New ZipArchive(k_stream, ZipArchiveMode.Create, True)
                    AddPart(k_zip, "[Content_Types].xml", ContentTypes)
                    AddPart(k_zip, "_rels/.rels", RootRels)
                    AddPart(k_zip, "xl/workbook.xml", Workbook)
                    AddPart(k_zip, "xl/_rels/workbook.xml.rels", WorkbookRels)
                    AddPart(k_zip, "xl/styles.xml", Styles)
                    AddPart(k_zip, "xl/worksheets/sheet1.xml", Sheet({6, 34, 10, 26, 14, 30}, Nominal(k_stat, k_unit, k_subunit)))
                    AddPart(k_zip, "xl/worksheets/sheet2.xml", Sheet({34, 16, 16}, Totals(k_stat, k_unit, k_subunit)))
                    AddPart(k_zip, "xl/worksheets/sheet3.xml", Sheet({6, 34, 10, 30, 14, 30}, Cash(k_stat, k_unit, k_subunit)))
                End Using
                Return k_stream.ToArray()
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("BurseStatExcel.Build", ex)
            Throw
        End Try
    End Function

    Private Shared Function Head(k_title As String, k_stat As StatBurseStat, k_unit As String, k_subunit As String) As List(Of Line)
        Dim k_lines As New List(Of Line) From {New Line(True, k_unit)}
        If k_subunit <> "" Then k_lines.Add(New Line(False, k_subunit))
        k_lines.Add(New Line(True, $"{k_title} – {LunaEticheta(k_stat.An, k_stat.Luna)}"))
        Dim k_year = If(k_stat.Luna >= 9, k_stat.An, k_stat.An - 1)
        k_lines.Add(New Line(False, $"Anul școlar {k_year}–{k_year + 1}, revizia {k_stat.Revizie}" &
                             If(k_stat.Stare = "V", $", validat de {k_stat.ValidatDe} la {DataText(k_stat.ValidatLa)}", " – ÎN LUCRU (nevalidat)")))
        k_lines.Add(New Line(False))
        Return k_lines
    End Function

    Private Shared Function PaidRows(k_stat As StatBurseStat) As List(Of StatBursePozitie)
        Return k_stat.Randuri.Where(Function(k_r) k_r.Suma.GetValueOrDefault() > 0D).ToList()
    End Function

    Private Shared Function Kind(k_row As StatBursePozitie) As String
        Return TipEticheta(k_row.Tip) & If(k_row.Supliment, " (supliment)", "")
    End Function

    Private Shared Function Nominal(k_stat As StatBurseStat, k_unit As String, k_subunit As String) As List(Of Line)
        Dim k_lines = Head("Stat de burse", k_stat, k_unit, k_subunit)
        k_lines.Add(New Line(True, "Nr.", "Elev", "Clasa", "Bursa", "Suma (lei)", "Explicație"))
        Dim k_number = 0
        For Each k_row In k_stat.Randuri
            k_number += 1
            k_lines.Add(New Line(False, k_number, k_row.Elev, ClasaEticheta(k_row.Nivel, k_row.Litera), Kind(k_row),
                                 If(k_row.Suma.HasValue, CObj(k_row.Suma.Value), "de lămurit"), k_row.Motiv))
        Next
        k_lines.Add(New Line(True, "", "TOTAL", "", "", k_stat.Randuri.Sum(Function(k_r) k_r.Suma.GetValueOrDefault()), ""))
        Return k_lines
    End Function

    Private Shared Sub AddGroup(k_lines As List(Of Line), k_title As String, k_rows As List(Of StatBursePozitie), k_key As Func(Of StatBursePozitie, String))
        k_lines.Add(New Line(True, k_title, "Burse", "Suma (lei)"))
        For Each k_group In k_rows.GroupBy(k_key).OrderBy(Function(k_g) k_g.Key, AlfabeticBurse)
            k_lines.Add(New Line(False, k_group.Key, k_group.Count(), k_group.Sum(Function(k_r) k_r.Suma.GetValueOrDefault())))
        Next
        k_lines.Add(New Line(False))
    End Sub

    Private Shared Function Totals(k_stat As StatBurseStat, k_unit As String, k_subunit As String) As List(Of Line)
        Dim k_lines = Head("Centralizator", k_stat, k_unit, k_subunit)
        Dim k_rows = PaidRows(k_stat)
        AddGroup(k_lines, "Tip de bursă", k_rows, AddressOf Kind)
        AddGroup(k_lines, "Clasa", k_rows, Function(k_r) ClasaEticheta(k_r.Nivel, k_r.Litera))
        AddGroup(k_lines, "Mod de plată", k_rows, Function(k_r) If(k_r.Plata = "V", "Virament", If(k_r.Plata = "N", "Numerar", "Nestabilit")))
        k_lines.Add(New Line(True, "Elevi cu bursă", k_rows.Select(Function(k_r) k_r.IdElev).Distinct().Count()))
        k_lines.Add(New Line(True, "Burse acordate", k_rows.Count))
        k_lines.Add(New Line(True, "Total de plată (lei)", "", k_rows.Sum(Function(k_r) k_r.Suma.GetValueOrDefault())))
        Return k_lines
    End Function

    Private Shared Function Cash(k_stat As StatBurseStat, k_unit As String, k_subunit As String) As List(Of Line)
        Dim k_lines = Head("Burse în numerar", k_stat, k_unit, k_subunit)
        k_lines.Add(New Line(True, "Nr.", "Elev", "Clasa", "Cine ridică", "Suma (lei)", "Semnătura"))
        Dim k_number = 0
        Dim k_total As Decimal
        For Each k_group In PaidRows(k_stat).Where(Function(k_r) k_r.Plata = "N").GroupBy(Function(k_r) k_r.IdElev)
            k_number += 1
            Dim k_first = k_group.First()
            Dim k_sum = k_group.Sum(Function(k_r) k_r.Suma.GetValueOrDefault())
            k_total += k_sum
            k_lines.Add(New Line(False, k_number, k_first.Elev, ClasaEticheta(k_first.Nivel, k_first.Litera), k_first.Titular, k_sum, ""))
        Next
        k_lines.Add(New Line(True, "", "TOTAL", "", "", k_total, ""))
        Return k_lines
    End Function

    Private Shared Sub AddPart(k_zip As ZipArchive, k_name As String, k_xml As String)
        Dim k_entry As ZipArchiveEntry = k_zip.CreateEntry(k_name, CompressionLevel.Optimal)
        Using k_writer As New StreamWriter(k_entry.Open(), New UTF8Encoding(False))
            k_writer.Write(k_xml)
        End Using
    End Sub

    Private Shared Function Sheet(k_widths As Integer(), k_lines As List(Of Line)) As String
        Dim k_b As New StringBuilder()
        k_b.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
        k_b.Append("<worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""><cols>")
        For k_i As Integer = 0 To k_widths.Length - 1
            k_b.Append($"<col min=""{k_i + 1}"" max=""{k_i + 1}"" width=""{k_widths(k_i)}"" customWidth=""1""/>")
        Next
        k_b.Append("</cols><sheetData>")
        For k_r As Integer = 0 To k_lines.Count - 1
            Dim k_line = k_lines(k_r)
            k_b.Append($"<row r=""{k_r + 1}"">")
            For k_c As Integer = 0 To k_line.Cells.Length - 1
                Dim k_reference = Chr(Asc("A"c) + k_c) & (k_r + 1).ToString(CultureInfo.InvariantCulture)
                Dim k_value = k_line.Cells(k_c)
                If TypeOf k_value Is Decimal Then
                    k_b.Append($"<c r=""{k_reference}"" s=""{If(k_line.Bold, 3, 1)}""><v>{CDec(k_value).ToString("0.00", CultureInfo.InvariantCulture)}</v></c>")
                ElseIf TypeOf k_value Is Integer Then
                    k_b.Append($"<c r=""{k_reference}"" s=""{If(k_line.Bold, 2, 0)}""><v>{CInt(k_value).ToString(CultureInfo.InvariantCulture)}</v></c>")
                Else
                    Dim k_text = Convert.ToString(k_value, CultureInfo.InvariantCulture)
                    If k_text <> "" Then
                        k_b.Append($"<c r=""{k_reference}"" s=""{If(k_line.Bold, 2, 0)}"" t=""inlineStr""><is><t xml:space=""preserve"">{SecurityElement.Escape(k_text)}</t></is></c>")
                    End If
                End If
            Next
            k_b.Append("</row>")
        Next
        k_b.Append("</sheetData><pageSetup paperSize=""9"" orientation=""portrait""/></worksheet>")
        Return k_b.ToString()
    End Function

    Private Const ContentTypes As String =
        "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
        "<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">" &
        "<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>" &
        "<Default Extension=""xml"" ContentType=""application/xml""/>" &
        "<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>" &
        "<Override PartName=""/xl/worksheets/sheet1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>" &
        "<Override PartName=""/xl/worksheets/sheet2.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>" &
        "<Override PartName=""/xl/worksheets/sheet3.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>" &
        "<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>" &
        "</Types>"

    Private Const RootRels As String =
        "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
        "<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
        "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>" &
        "</Relationships>"

    Private Const Workbook As String =
        "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
        "<workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">" &
        "<sheets><sheet name=""Stat"" sheetId=""1"" r:id=""rId1""/><sheet name=""Centralizator"" sheetId=""2"" r:id=""rId2""/>" &
        "<sheet name=""Numerar"" sheetId=""3"" r:id=""rId3""/></sheets></workbook>"

    Private Const WorkbookRels As String =
        "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
        "<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
        "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet1.xml""/>" &
        "<Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet2.xml""/>" &
        "<Relationship Id=""rId3"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet3.xml""/>" &
        "<Relationship Id=""rId4"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/>" &
        "</Relationships>"

    ' Styles: 0 plain, 1 amount (numFmt 4 = #,##0.00), 2 bold, 3 bold amount.
    Private Const Styles As String =
        "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
        "<styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">" &
        "<fonts count=""2""><font><sz val=""11""/><name val=""Calibri""/></font><font><b/><sz val=""11""/><name val=""Calibri""/></font></fonts>" &
        "<fills count=""2""><fill><patternFill patternType=""none""/></fill><fill><patternFill patternType=""gray125""/></fill></fills>" &
        "<borders count=""1""><border><left/><right/><top/><bottom/><diagonal/></border></borders>" &
        "<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>" &
        "<cellXfs count=""4"">" &
        "<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>" &
        "<xf numFmtId=""4"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1""/>" &
        "<xf numFmtId=""0"" fontId=""1"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1""/>" &
        "<xf numFmtId=""4"" fontId=""1"" fillId=""0"" borderId=""0"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1""/>" &
        "</cellXfs>" &
        "<cellStyles count=""1""><cellStyle name=""Normal"" xfId=""0"" builtinId=""0""/></cellStyles>" &
        "</styleSheet>"
End Class
