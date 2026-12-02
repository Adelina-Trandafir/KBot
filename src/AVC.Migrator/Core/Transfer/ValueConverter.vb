Imports System.Globalization
Imports KBot.Common

''' <summary>
''' Turns a value into the SQL literal of the journal file (the script the run writes next to the report).
''' </summary>
''' <remarks>
''' Moved from KBot.Migrator (ME01-46, 02.12.2026) when AVC.Migrator stopped depending on it; only the literal is kept, the rest of the old
''' converter served the old transfer.
''' </remarks>
Friend NotInheritable Class ValueConverter

    Private Sub New()
    End Sub

    ''' <summary>
    ''' A SQL literal for the journal file.
    ''' </summary>
    ''' <remarks>
    ''' <b>Reconstruction, never a transcript.</b> The driver sends parameters, not text, so
    ''' what lands on disk is this method's rendering of the same value - not the bytes on
    ''' the wire. Every journal file says so in its own header.
    ''' </remarks>
    Public Shared Function ToLiteral(value As Object) As String
        Try
            If value Is Nothing OrElse value Is DBNull.Value Then Return "NULL"

            Dim bytes = TryCast(value, Byte())
            If bytes IsNot Nothing Then
                If bytes.Length = 0 Then Return "''"
                Dim sb As New Text.StringBuilder(bytes.Length * 2 + 2)
                sb.Append("0x")
                For Each b In bytes
                    sb.Append(b.ToString("x2", CultureInfo.InvariantCulture))
                Next
                Return sb.ToString()
            End If

            If TypeOf value Is DateTime Then
                Return "'" & CDate(value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) & "'"
            End If

            If TypeOf value Is Boolean Then Return If(CBool(value), "1", "0")

            If TypeOf value Is Byte OrElse TypeOf value Is Short OrElse TypeOf value Is Integer OrElse
               TypeOf value Is Long OrElse TypeOf value Is Single OrElse TypeOf value Is Double OrElse
               TypeOf value Is Decimal Then
                Return Convert.ToString(value, CultureInfo.InvariantCulture)
            End If

            Return "'" & Escape(Convert.ToString(value, CultureInfo.InvariantCulture)) & "'"

        Catch ex As Exception
            GlobalErrorLog.Write("ValueConverter.ToLiteral", ex)
            ' The journal must never be the thing that breaks a migration.
            Return "'<valoare nereprezentabilă>'"
        End Try
    End Function

    ''' <summary>Escapes a string for a single-quoted MariaDB literal.</summary>
    Private Shared Function Escape(value As String) As String
        If value Is Nothing Then Return String.Empty
        Dim sb As New Text.StringBuilder(value.Length + 8)
        For Each c In value
            Select Case c
                Case ChrW(0) : sb.Append("\0")
                Case ChrW(8) : sb.Append("\b")
                Case ChrW(10) : sb.Append("\n")
                Case ChrW(13) : sb.Append("\r")
                Case ChrW(9) : sb.Append("\t")
                Case ChrW(26) : sb.Append("\Z")
                Case """"c : sb.Append("\""")
                Case "'"c : sb.Append("\'")
                Case "\"c : sb.Append("\\")
                Case Else : sb.Append(c)
            End Select
        Next
        Return sb.ToString()
    End Function

End Class
