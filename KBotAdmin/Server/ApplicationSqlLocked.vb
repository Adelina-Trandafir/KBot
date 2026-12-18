Option Strict On
Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization

''' <summary>
''' SLICE-ME23-18: the queries whose result the Python code reads BY POSITION (column number, or unpacked into variables). Changing their columns
''' from here would break the code that reads them without any error, so the page shows them with a lock and does not let them be edited.
''' The list is made by tools/SqlLocked (file KBotAdmin/Json/sql_blocate.json of the repository); a query that went to dictionary=True leaves it
''' when the list is made again.
''' </summary>
Friend NotInheritable Class ApplicationSqlLocked

    Private Const RelativePath As String = "KBotAdmin/Json/sql_blocate.json"

    <JsonPropertyName("entries")>
    Public Property p_entries As New Dictionary(Of String, String)(StringComparer.Ordinal)

    ''' <summary>False = the file is missing or unreadable: no one knows which queries are safe, so every query that returns rows is locked.</summary>
    Friend Property p_known As Boolean

    Friend Shared Function Load(k_root As String) As ApplicationSqlLocked
        Try
            Dim k_path As String = Path.Combine(k_root, RelativePath)
            If Not File.Exists(k_path) Then Return New ApplicationSqlLocked With {.p_known = False}
            Dim k_list As ApplicationSqlLocked = JsonSerializer.Deserialize(Of ApplicationSqlLocked)(File.ReadAllBytes(k_path))
            If k_list Is Nothing Then Return New ApplicationSqlLocked With {.p_known = False}
            k_list.p_known = True
            Return k_list
        Catch ex As Exception
            GlobalErrorLog.Write("ApplicationSqlLocked.Load", ex)
            Return New ApplicationSqlLocked With {.p_known = False}
        End Try
    End Function

    ''' <summary>The operator's reason for the lock, or Nothing when the query may be edited.</summary>
    Friend Function Reason(k_entry As ApplicationSqlEntry) As String
        Dim k_why As String = Nothing
        If p_entries.TryGetValue(k_entry.p_id, k_why) Then
            Select Case k_why
                Case "position"
                    Return "Blocată: codul Python citește coloanele acestei interogări după poziție. Dacă le schimbați, codul se strică fără nicio eroare. Se modifică numai în cod."
                Case "part"
                    Return "Blocată: parte dintr-o interogare ale cărei coloane sunt citite după poziție. Se modifică numai în cod."
                Case Else
                    Return "Blocată: nu s-a putut stabili cum este citit rezultatul (poate după poziție). Se modifică numai în cod."
            End Select
        End If
        If Not p_known AndAlso (k_entry.p_operation = "SELECT" OrElse k_entry.p_operation = "WITH" OrElse k_entry.p_operation = "SHOW") Then
            Return "Blocată: lipsește lista interogărilor citite după poziție (KBotAdmin/Json/sql_blocate.json)."
        End If
        Return Nothing
    End Function

End Class
