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

    Public Function RibbonState(k_key As String) As ViewButtonState Implements ISablonRibbonPage.RibbonState
        Select Case k_key
            Case OperatiiRibbon.KeyImportBurse
                If Not _bound Then Return ViewButtonState.Hidden
                Return If(_loaded AndAlso Not _busy, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case OperatiiRibbon.KeySave
                If Not _bound Then Return ViewButtonState.Hidden
                Return If(CanSave(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case OperatiiRibbon.KeyDiscard
                If Not _bound Then Return ViewButtonState.Hidden
                Return If(_dirty AndAlso CanSave(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case OperatiiRibbon.KeyEliminaBurse
                If Not _bound Then Return ViewButtonState.Hidden
                Return If(CanEliminate(), ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case Else
                Return OperatiiRibbon.StateOf(k_key, False, False)
        End Select
    End Function

    Private Const ImportExcelKey As String = "excel"
    Private Const ImportOpmeKey As String = "opme"

    ' Slice AV20-14: «Importa Stat» opens a small menu under the cursor (the ribbon click): import from Excel or from OPME.
    ' UI boundary (called from RunRibbon): log and swallow.
    Private Sub ShowImportMenu()
        Try
            If CustomPopup.ClosedJustNow Then Return
            Dim k_rows As New List(Of CustomPopupItem) From {
                New CustomPopupItem(ImportExcelKey, "Import din &Excel", My.Resources.Resources.cells),
                New CustomPopupItem(ImportOpmeKey, "Import din &OPME", My.Resources.Resources.xml_import)}
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) ImportMenu_ItemClicked(k_args.Item.Key)
            k_menu.ShowAtCursor(Me)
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
    Public Sub RunRibbon(k_key As String) Implements ISablonRibbonPage.RunRibbon
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            Select Case k_key
                Case OperatiiRibbon.KeyImportBurse
                    ShowImportMenu()
                Case OperatiiRibbon.KeySave
                    SaveFromRibbon()
                Case OperatiiRibbon.KeyDiscard
                    DiscardEdits()
                Case OperatiiRibbon.KeyEliminaBurse
                    EliminateFromRibbon()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.RunRibbon", ex)
        End Try
    End Sub

End Class
