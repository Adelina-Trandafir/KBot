Option Strict On
Imports System.Globalization
Imports System.Text.Json

''' <summary>
''' SLICE-ME23-01: how a column of a query answer (<c>query-run</c>) is shown in a grid, decided by the type the server reports: format, value type and the typed
''' value of a cell. The widths are the grid's own (<see cref="KBotAutoSizeMode.ToContent"/>). The page «Tabele» has its own, richer rules
''' (<c>DbBrowserView</c>: keys, links, tick boxes); a query answer has none of those.
''' </summary>
Friend NotInheritable Class QueryColumnFormat

    Friend Enum CellKind
        Plain
        Whole
        Fixed
        Floating
        DateOnly
        Stamp
        TimeOnly
        Blob
    End Enum

    Friend Const BlobText As String = "<BLOB>"

    Private Sub New()
    End Sub

    Friend Shared Function KindOf(k_col As DbColumnInfo) As CellKind
        Select Case k_col.DataType
            Case "tinyint", "smallint", "mediumint", "int", "integer", "bigint", "year"
                Return CellKind.Whole
            Case "decimal", "numeric"
                Return CellKind.Fixed
            Case "float", "double", "real"
                Return CellKind.Floating
            Case "date"
                Return CellKind.DateOnly
            Case "datetime", "timestamp"
                Return CellKind.Stamp
            Case "time"
                Return CellKind.TimeOnly
            Case "tinyblob", "blob", "mediumblob", "longblob", "binary", "varbinary"
                Return CellKind.Blob
            Case Else
                Return CellKind.Plain
        End Select
    End Function

    Friend Shared Function ValueTypeOf(k_kind As CellKind) As KBotValueType
        Select Case k_kind
            Case CellKind.Whole, CellKind.Fixed, CellKind.Floating
                Return KBotValueType.Number
            Case CellKind.DateOnly, CellKind.Stamp
                Return KBotValueType.DateTime
            Case Else
                Return KBotValueType.Text
        End Select
    End Function

    ''' <summary>The .NET format of a column: Romanian dates, thousands separator, decimals as the column has them; an id or a year has no separator.</summary>
    Friend Shared Function FormatOf(k_kind As CellKind, k_col As DbColumnInfo) As String
        Select Case k_kind
            Case CellKind.Whole
                Return If(LooksLikeId(k_col.Name) OrElse String.Equals(k_col.DataType, "year", StringComparison.Ordinal), "0", "#,##0")
            Case CellKind.Fixed
                Dim k_scale As Integer = Math.Max(0, k_col.NumScale.GetValueOrDefault(0))
                Return If(k_scale > 0, "#,##0." & New String("0"c, k_scale), "#,##0")
            Case CellKind.Floating
                Return "#,##0.######"
            Case CellKind.DateOnly
                Return "dd.MM.yyyy"
            Case CellKind.Stamp
                Dim k_fraction As Integer = Math.Min(6, Math.Max(0, k_col.DtPrec.GetValueOrDefault(0)))
                Return "dd.MM.yyyy HH:mm:ss" & If(k_fraction > 0, "." & New String("f"c, k_fraction), String.Empty)
            Case Else
                Return String.Empty
        End Select
    End Function

    Private Shared Function LooksLikeId(k_name As String) As Boolean
        Return k_name.StartsWith("Id", StringComparison.OrdinalIgnoreCase) OrElse k_name.EndsWith("Id", StringComparison.OrdinalIgnoreCase) OrElse
               k_name.EndsWith("_id", StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>The typed value of a cell (Nothing = NULL; a number, a date or a string); a blob is «&lt;BLOB&gt;» and a text loses its line breaks.</summary>
    Friend Shared Function Parse(k_element As JsonElement, k_kind As CellKind) As Object
        Select Case k_element.ValueKind
            Case JsonValueKind.Null, JsonValueKind.Undefined
                Return Nothing
            Case JsonValueKind.True
                Return "1"
            Case JsonValueKind.False
                Return "0"
            Case JsonValueKind.Object
                Dim k_part As JsonElement
                If k_element.TryGetProperty("b", k_part) Then Return BlobText
                If k_element.TryGetProperty("t", k_part) Then Return OneLine(k_part.GetString())
                Return k_element.GetRawText()
            Case JsonValueKind.Number
                Select Case k_kind
                    Case CellKind.Whole
                        Dim k_long As Long
                        If k_element.TryGetInt64(k_long) Then Return k_long
                        Return k_element.GetDecimal()
                    Case CellKind.Fixed
                        Return k_element.GetDecimal()
                    Case CellKind.Floating
                        Return k_element.GetDouble()
                    Case Else
                        Return k_element.GetRawText()
                End Select
            Case Else
                Dim k_text As String = k_element.GetString()
                Select Case k_kind
                    Case CellKind.Fixed
                        Dim k_decimal As Decimal
                        If Decimal.TryParse(k_text, NumberStyles.Float, CultureInfo.InvariantCulture, k_decimal) Then Return k_decimal
                    Case CellKind.DateOnly, CellKind.Stamp
                        Dim k_date As DateTime
                        If DateTime.TryParse(k_text, CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then Return k_date
                    Case CellKind.Whole
                        Dim k_long As Long
                        If Long.TryParse(k_text, NumberStyles.Integer, CultureInfo.InvariantCulture, k_long) Then Return k_long
                End Select
                Return OneLine(k_text)
        End Select
    End Function

    Private Shared Function OneLine(k_text As String) As String
        If k_text Is Nothing Then Return String.Empty
        If k_text.IndexOfAny({ControlChars.Cr, ControlChars.Lf, ControlChars.Tab}) < 0 Then Return k_text
        Return k_text.Replace(vbCrLf, " ").Replace(vbCr, " ").Replace(vbLf, " ").Replace(vbTab, " ")
    End Function

End Class
