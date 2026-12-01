''' <summary>Slice AV04-01: the database keys the migration relies on (rows recognised by their Access keys).</summary>
Friend NotInheritable Class AvcSchemaKeys

    Private Sub New()
    End Sub

    ''' <summary>The one-time query that gives the databases those keys (the file name is the one the server ledger knows).</summary>
    Public Const SchemaScript As String = "sql/AVACONT/Configurari/Migrare/AV04_01_chei_migrare_v2.sql"

    ''' <summary>A blocking message about a database that does not have the keys.</summary>
    Public Shared Function ScriptNeeded(k_what As String) As String
        Return $"{k_what} Rulați {SchemaScript} ca «Interogare unică» (pe AVACONT_SURSA și pe baza unității), apoi verificați din nou."
    End Function

    ''' <summary>The one-time query of slice AV03-11: salary keys renamed (IDS, IDL, IDLVA) and «no partner» = NULL.</summary>
    Public Const SalaryScript As String = "sql/AVACONT/IntroducereDate/Salarii/AV03_11_salarii_chei.sql"

    ''' <summary>A blocking message about a database that does not have the shape of slice AV03-11.</summary>
    Public Shared Function SalaryScriptNeeded(k_what As String) As String
        Return $"{k_what} Rulați {SalaryScript} ca «Interogare unică» (pe AVACONT_SURSA și pe baza unității), apoi verificați din nou."
    End Function

End Class
