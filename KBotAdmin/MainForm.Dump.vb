Option Strict On
Imports System.IO

''' <summary>
''' SLICE-ME24-01: the ribbon buttons of the page «Tabele» that save a dump: the chosen table or the chosen database (structure, or structure and
''' rows) and the structure of AVACONT_SURSA. The file chosen is remembered per button (<see cref="AdminSettings.DumpPaths"/>).
''' </summary>
Partial Public Class MainForm

    Private Const KeyDumpTableSchema As String = "dump_table_schema"
    Private Const KeyDumpTableData As String = "dump_table_data"
    Private Const KeyDumpDbSchema As String = "dump_db_schema"
    Private Const KeyDumpDbData As String = "dump_db_data"
    Private Const KeyDumpSourceSchema As String = "dump_source_schema"
    Private Const DumpCaption As String = "Salvare în fișier"

    ''' <summary>Only on the page «Tabele»; the two buttons of a table only while a table (a bold row) is chosen in its tree.</summary>
    Private Sub UpdateDumpButtons()
        Try
            Dim k_page As Boolean = String.Equals(_activeKey, KeyTabele, StringComparison.Ordinal)
            Dim k_table As Boolean = k_page AndAlso viewDbBrowser.SelectedTableName.Length > 0
            ShowRibbonButton(KeyDumpTableSchema, k_table)
            ShowRibbonButton(KeyDumpTableData, k_table)
            ShowRibbonButton(KeyDumpDbSchema, k_page)
            ShowRibbonButton(KeyDumpDbData, k_page)
            ShowRibbonButton(KeyDumpSourceSchema, k_page)
            ribbon.InvalidateLayout()
        Catch ex As Exception
            ' UI boundary (event of the page): logged, the window stays as it was.
            GlobalErrorLog.Write("MainForm.UpdateDumpButtons", ex)
        End Try
    End Sub

    Private Sub ShowRibbonButton(k_key As String, k_visible As Boolean)
        Dim k_button As KBotRibbonButton = ribbon.FindButton(k_key)
        If k_button Is Nothing Then Throw New InvalidOperationException("Lipseste butonul '" & k_key & "' din ribbon.")
        k_button.Visible = k_visible
    End Sub

    ''' <summary>What a dump button saves, then where, then the dump itself.</summary>
    Private Async Function SaveDumpAsync(k_key As String) As Task
        Dim k_db As String
        Dim k_table As String = String.Empty
        Select Case k_key
            Case KeyDumpTableSchema, KeyDumpTableData
                k_table = viewDbBrowser.SelectedTableName
                k_db = viewDbBrowser.LoadedDatabase
                If k_table.Length = 0 OrElse k_db.Length = 0 Then
                    KBotMessage.Show("Alegeți un tabel din arborele paginii «Tabele».", DumpCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
            Case KeyDumpDbSchema, KeyDumpDbData
                k_db = If(_context.IsAll, AdminContext.CommonDatabase, _context.SelectedDb)
            Case KeyDumpSourceSchema
                k_db = AdminContext.SourceDatabase
            Case Else
                Throw New ArgumentException("Buton de salvare necunoscut: " & k_key, NameOf(k_key))
        End Select
        Dim k_withData As Boolean = String.Equals(k_key, KeyDumpTableData, StringComparison.Ordinal) OrElse String.Equals(k_key, KeyDumpDbData, StringComparison.Ordinal)
        Dim k_what As String = If(k_table.Length > 0, "tabelul " & k_db & "." & k_table, "baza " & k_db) & If(k_withData, ", schema + date", ", schema")
        Dim k_name As String = k_db & If(k_table.Length > 0, "." & k_table, String.Empty) & If(k_withData, "_schema_date", "_schema") & ".sql"
        Dim k_path As String = AskDumpPath(k_key, k_name, "Salvează " & k_what)
        If k_path.Length = 0 Then Return

        Await UiRun.Guard("MainForm.SaveDumpAsync", _context,
            Async Function()
                ' Remembered as soon as it is chosen, so a dump that fails does not lose the choice.
                _client.Settings.DumpPaths(k_key) = k_path
                AdminSettingsStore.Save(_client.Settings)
                _context.Say("Se salvează " & k_what & "...")
                Dim k_size As Long = Await SchemaDumpRunner.SaveAsync(_client, k_db, k_table, k_withData, k_path)
                _context.Say("Salvat " & k_what & " în " & k_path & " (" & UiRun.FormatBytes(k_size) & ").")
            End Function)
    End Function

    ''' <summary>The save window, on the folder and name used last for this kind of dump (else <paramref name="k_defaultName"/>); empty when cancelled.</summary>
    Private Function AskDumpPath(k_key As String, k_defaultName As String, k_title As String) As String
        Try
            Using k_dialog As New SaveFileDialog With {.Title = k_title, .Filter = "SQL (*.sql)|*.sql|Toate fișierele (*.*)|*.*",
                                                       .DefaultExt = "sql", .FileName = k_defaultName, .OverwritePrompt = True}
                Dim k_last As String = Nothing
                If _client.Settings.DumpPaths.TryGetValue(k_key, k_last) AndAlso Not String.IsNullOrWhiteSpace(k_last) Then
                    k_dialog.FileName = Path.GetFileName(k_last)
                    Dim k_folder As String = Path.GetDirectoryName(k_last)
                    If Not String.IsNullOrEmpty(k_folder) AndAlso Directory.Exists(k_folder) Then k_dialog.InitialDirectory = k_folder
                End If
                Return If(k_dialog.ShowDialog(Me) = DialogResult.OK, k_dialog.FileName, String.Empty)
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.AskDumpPath", ex)
            Throw
        End Try
    End Function

End Class
