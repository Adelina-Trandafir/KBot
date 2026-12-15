Option Strict On
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Theming

' Slices AV20-08 / AV20-09 / AV20-10: the buttons of the page in the ribbon of the main window: «Importa Excel» (AV20-08), «Salveaza» and «Renunta» (AV20-09: the operations of the ticked
' beneficiaries), «Elimina debifatii» (AV20-10).
Partial Public Class BursePage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    ''' <summary>What was typed in the documents and is not saved yet (and there is something to save).</summary>
    Public ReadOnly Property HasPending As Boolean Implements ISablonPagina.HasPending
        Get
            Return _dirty AndAlso CanSave()
        End Get
    End Property

    Public Async Function CommitAsync() As Task(Of Boolean) Implements ISablonPagina.CommitAsync
        Try
            If Not HasPending Then Return True
            Dim k_answer As DialogResult = KBotMessage.Show(Me, "Ce ați completat nu este salvat." & vbLf & "Salvați?", "Burse", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
            If k_answer = DialogResult.Cancel Then Return False
            If k_answer = DialogResult.Yes Then Return Await SaveAsync().ConfigureAwait(True)
            _dirty = False
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.CommitAsync", ex)
            Return False
        End Try
    End Function

    Public Sub FlushTyped() Implements ISablonRibbonPage.FlushTyped
    End Sub

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        If Not _bound Then Return
        Select Case e.Action
            Case KBotRibbonAction.Import
                e.Show(_loaded AndAlso Not _busy, "Importă Stat",
                       "Alegeți cum se importă statul de burse: din Excel (câte o foaie pe bancă; dacă un singur rând are CNP, IBAN sau sumă greșită, nu se importă nimic) sau din OPME.")
            Case KBotRibbonAction.Save
                OperatiiRibbon.Answer(e, CanSave(), False)
            Case KBotRibbonAction.Discard
                OperatiiRibbon.Answer(e, False, _dirty AndAlso CanSave())
        End Select
    End Sub

    Private Sub Actions_Import(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ImportClicked
        ShowImportMenu(e)
    End Sub

    Private Sub Actions_Save(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.SaveClicked
        SaveFromRibbon()
    End Sub

    Private Sub Actions_Discard(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.DiscardClicked
        Try
            DiscardEdits()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.Actions_Discard", ex)
        End Try
    End Sub

    Public Function RibbonState(k_key As String) As ViewButtonState Implements IOperatiiRibbonPage.RibbonState
        If Not String.Equals(k_key, OperatiiRibbon.KeyEliminaBurse, StringComparison.Ordinal) Then Return OperatiiRibbon.StateOf(k_key)
        If Not _bound Then Return ViewButtonState.Hidden
        Return If(CanEliminate(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
    End Function

    Private Const ImportExcelKey As String = "excel"
    Private Const ImportOpmeKey As String = "opme"

    ' Slice AV20-14: «Importa Stat» opens a small menu under the button: import from Excel or from OPME.
    ' UI boundary (ribbon command): log and swallow.
    Private Sub ShowImportMenu(k_at As ViewRibbonActionEventArgs)
        Try
            If CustomPopup.ClosedJustNow Then Return
            Dim k_rows As New List(Of CustomPopupItem) From {
                New CustomPopupItem(ImportExcelKey, "Import din &Excel", My.Resources.Resources.cells),
                New CustomPopupItem(ImportOpmeKey, "Import din &OPME", My.Resources.Resources.xml_import)}
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) ImportMenu_ItemClicked(k_args.Item.Key)
            k_menu.ShowBelow(k_at.Anchor, k_at.AnchorRect)
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ShowImportMenu", ex)
        End Try
    End Sub

    ' UI boundary (event of the menu).
    Private Sub ImportMenu_ItemClicked(k_key As String)
        Try
            If IsDisposed Then Return
            Select Case k_key
                Case ImportExcelKey
                    ImportFromRibbon()
                Case ImportOpmeKey
                    KBotMessage.Show(Me, "Importul din OPME nu este disponibil încă.", "Burse", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.ImportMenu_ItemClicked", ex)
        End Try
    End Sub

    ' UI boundary (ribbon click, passed by the window): log and swallow.
    Public Sub RunRibbon(k_key As String) Implements IOperatiiRibbonPage.RunRibbon
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            Select Case k_key
                Case OperatiiRibbon.KeyEliminaBurse
                    EliminateFromRibbon()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.RunRibbon", ex)
        End Try
    End Sub

End Class
