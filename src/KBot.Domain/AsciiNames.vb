Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' Slice 0132-01 (operator, 08.12.2026): no file or folder K-BOT saves has diacritics -- each such letter is replaced by
''' its plain ASCII letter. Every place that builds a name from data, or writes a file under a name chosen in a window,
''' goes through here.
''' </summary>
Public NotInheritable Class AsciiNames

    Private Sub New()
    End Sub

    ' Letters that Unicode does not split into «plain letter + mark», written by code point (the code stays ASCII).
    Private Shared ReadOnly Special As New Dictionary(Of Char, String) From {
        {ChrW(&HDF), "ss"}, {ChrW(&HC6), "AE"}, {ChrW(&HE6), "ae"}, {ChrW(&HD8), "O"}, {ChrW(&HF8), "o"},
        {ChrW(&H110), "D"}, {ChrW(&H111), "d"}, {ChrW(&H141), "L"}, {ChrW(&H142), "l"},
        {ChrW(&H152), "OE"}, {ChrW(&H153), "oe"},
        {ChrW(&HA0), " "}, {ChrW(&H2013), "-"}, {ChrW(&H2014), "-"}}

    ''' <summary>
    ''' The text in ASCII: a letter with a mark becomes the plain letter, any other character outside ASCII becomes «_».
    ''' ASCII characters are left as they are, also the ones Windows refuses in a name (the caller's job). Nothing -> "".
    ''' </summary>
    Public Shared Function Fold(k_text As String) As String
        If String.IsNullOrEmpty(k_text) Then Return String.Empty
        Dim k_result As New StringBuilder(k_text.Length)
        For Each k_char As Char In k_text.Normalize(NormalizationForm.FormD)
            If AscW(k_char) >= 0 AndAlso AscW(k_char) < 128 Then
                k_result.Append(k_char)
                Continue For
            End If
            ' The mark split off its letter: dropped.
            If CharUnicodeInfo.GetUnicodeCategory(k_char) = UnicodeCategory.NonSpacingMark Then Continue For
            Dim k_plain As String = Nothing
            If Special.TryGetValue(k_char, k_plain) Then
                k_result.Append(k_plain)
            Else
                k_result.Append("_"c)
            End If
        Next
        Return k_result.ToString()
    End Function

    ''' <summary>
    ''' The path to write when a window (or a download) gave <paramref name="k_path"/>: only the FILE NAME is changed, the
    ''' folder already exists and stays. A path with nothing to change comes back as it is. When the changed name is taken
    ''' by another file, «(2)», «(3)»... is added, because the window never asked about overwriting that one.
    ''' </summary>
    Public Shared Function FilePath(k_path As String) As String
        If String.IsNullOrEmpty(k_path) Then Return k_path
        Dim k_name As String = Path.GetFileName(k_path)
        Dim k_folded As String = Fold(k_name)
        If String.Equals(k_name, k_folded, StringComparison.Ordinal) Then Return k_path
        Dim k_folder As String = If(Path.GetDirectoryName(k_path), String.Empty)
        Dim k_candidate As String = Path.Combine(k_folder, k_folded)
        Dim k_stem As String = Path.GetFileNameWithoutExtension(k_folded)
        Dim k_extension As String = Path.GetExtension(k_folded)
        Dim k_n As Integer = 2
        While File.Exists(k_candidate)
            k_candidate = Path.Combine(k_folder, $"{k_stem} ({k_n.ToString(CultureInfo.InvariantCulture)}){k_extension}")
            k_n += 1
        End While
        Return k_candidate
    End Function

End Class
