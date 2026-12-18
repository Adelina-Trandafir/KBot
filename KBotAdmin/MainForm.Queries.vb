Option Strict On

''' <summary>
''' SLICE-ME23-13: «Interogări pe baze» has two pages, SQL (<see cref="MultiQueryView"/>) and PYTHON (<see cref="ApplicationSqlView"/>), chosen by the bar
''' over them; their buttons are in the right side of the ribbon.
''' </summary>
Partial Public Class MainForm

    Private Const KeySqlRun As String = "sql_run"
    Private Const KeySqlCheck As String = "sql_check"
    Private Const KeySqlExplain As String = "sql_explain"   ' SLICE-ME23-23
    Private Const KeySqlAnalyze As String = "sql_analyze"   ' SLICE-ME23-23
    Private Const KeyPyOpen As String = "py_open"
    Private Const KeyPyDefinition As String = "py_definition"
    Private Const KeyPyDiff As String = "py_diff"
    Private Const KeyPyClose As String = "py_close"

    ''' <summary>The page of the bar used last: the ribbon button «Interogări pe baze» comes back to it.</summary>
    Private _queryPageKey As String = KeyMulti

    ''' <summary>The bar shows only on its two pages, with the page on screen chosen.</summary>
    Private Sub ShowQueryBar(k_key As String)
        Dim k_mine As Boolean = String.Equals(k_key, KeyMulti, StringComparison.Ordinal) OrElse String.Equals(k_key, p_keyApplicationSql, StringComparison.Ordinal)
        navQuery.Visible = k_mine
        If Not k_mine Then Return
        _queryPageKey = k_key
        navQuery.SelectedKey = k_key   ' no event when it is chosen already
    End Sub

    Private Async Sub NavQuery_SelectionChanged(k_key As String) Handles navQuery.SelectionChanged
        Try
            ' The bar raises this while the window is being built and when ShowViewAsync moves it: nothing to open then.
            If _context Is Nothing OrElse k_key Is Nothing OrElse String.Equals(k_key, _activeKey, StringComparison.Ordinal) Then Return
            Await ShowViewAsync(k_key)
        Catch ex As Exception
            ' UI boundary (async void).
            GlobalErrorLog.Write("MainForm.NavQuery_SelectionChanged", ex)
        End Try
    End Sub

    ''' <summary>The buttons of the two pages: shown only on their page, enabled as the page says.</summary>
    Private Sub UpdateQueryButtons()
        Try
            Dim k_sql As Boolean = String.Equals(_activeKey, KeyMulti, StringComparison.Ordinal)
            Dim k_python As Boolean = String.Equals(_activeKey, p_keyApplicationSql, StringComparison.Ordinal)
            Dim k_canRun As Boolean = If(k_python, p_viewApplicationSql.CanRunNow, viewMulti.CanRunNow)
            SetQueryButton(KeySqlRun, k_sql OrElse k_python, k_canRun)
            SetQueryButton(KeySqlCheck, k_sql OrElse k_python, k_canRun)
            SetQueryButton(KeySqlExplain, k_sql OrElse k_python, k_canRun)
            SetQueryButton(KeySqlAnalyze, k_sql OrElse k_python, k_canRun)
            SetQueryButton(KeyPyOpen, k_python, p_viewApplicationSql.CanOpenCatalog)
            SetQueryButton(KeyPyDefinition, k_python, p_viewApplicationSql.CanShowDefinition)
            SetQueryButton(KeyPyDiff, k_python, p_viewApplicationSql.CanShowDiff)
            SetQueryButton(KeyPyClose, k_python AndAlso p_viewApplicationSql.IsFileOpen, True)
            ribbon.InvalidateLayout()
        Catch ex As Exception
            ' UI boundary (event of a page): logged, the window stays as it was.
            GlobalErrorLog.Write("MainForm.UpdateQueryButtons", ex)
        End Try
    End Sub

    Private Sub SetQueryButton(k_key As String, k_visible As Boolean, k_enabled As Boolean)
        ShowRibbonButton(k_key, k_visible)
        ribbon.FindButton(k_key).Enabled = k_enabled
    End Sub

    Private Sub RunQueryCommand(k_key As String)
        Dim k_python As Boolean = String.Equals(_activeKey, p_keyApplicationSql, StringComparison.Ordinal)
        Select Case k_key
            Case KeySqlRun
                If k_python Then p_viewApplicationSql.RunCommand() Else viewMulti.RunCommand()
            Case KeySqlCheck
                If k_python Then p_viewApplicationSql.CheckCommand() Else viewMulti.CheckCommand()
            Case KeySqlExplain
                If k_python Then p_viewApplicationSql.ExplainCommand() Else viewMulti.ExplainCommand()
            Case KeySqlAnalyze
                If k_python Then p_viewApplicationSql.AnalyzeCommand() Else viewMulti.AnalyzeCommand()
            Case KeyPyOpen
                p_viewApplicationSql.OpenCatalogCommand()
            Case KeyPyDefinition
                p_viewApplicationSql.ShowDefinitionCommand()
            Case KeyPyDiff
                p_viewApplicationSql.ShowDiffCommand()
            Case KeyPyClose
                p_viewApplicationSql.CloseFileCommand()
            Case Else
                Throw New ArgumentException("Buton de interogare necunoscut: " & k_key, NameOf(k_key))
        End Select
    End Sub

End Class
