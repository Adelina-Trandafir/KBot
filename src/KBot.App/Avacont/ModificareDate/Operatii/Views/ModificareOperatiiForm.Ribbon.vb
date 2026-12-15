Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV02-05 - «Modificare operatii»: the buttons of the ribbon's view group while the page is on screen (the Access ribbon «MNC», what of it is
' ported: the default order, clearing the filters, Excel of the list as shown or of the whole year, the two deletes, reload).
' The buttons are made in the designer of AvacontMain with these keys.
' Slice AV02-17: the two Excel exports are ONE button «Export Excel» and the two deletes ONE button «Sterge», each opening a small menu
' (like «Importa Stat» of «Burse»); «Modifica operatie» is the last button, next to «Iesire».
Partial Public Class ModificareOperatiiForm

    Friend Const KeyOrdonare As String = "modificare_operatii_ordonare"
    Friend Const KeyCurata As String = "modificare_operatii_curata"
    Friend Const KeySterge As String = "modificare_operatii_sterge"
    Friend Const KeyReincarca As String = "modificare_operatii_reincarca"

    ' The rows of the two menus (not ribbon keys).
    Private Const ItemExcelLista As String = "excel_lista"
    Private Const ItemExcelTot As String = "excel_tot"
    Private Const ItemStergeOperatie As String = "sterge_operatie"
    Private Const ItemStergeDocument As String = "sterge_document"

    ''' <summary>Every key of the page's view group (AvacontMain lists them among its view keys).</summary>
    Friend Shared ReadOnly Property AllRibbonKeys As String() = {
        KeyReincarca, KeyOrdonare, KeyCurata, KeySterge}

    Public ReadOnly Property RibbonCaption As String Implements IViewRibbon.RibbonCaption
        Get
            Return Caption
        End Get
    End Property

    Public ReadOnly Property RibbonKeys As IReadOnlyList(Of String) Implements IViewRibbon.RibbonKeys
        Get
            Return AllRibbonKeys
        End Get
    End Property

    Public Function RibbonButtonState(k_key As String) As ViewButtonState Implements IViewRibbon.RibbonButtonState
        If Not AllRibbonKeys.Contains(k_key) Then Return ViewButtonState.Hidden
        If _busy Then Return ViewButtonState.Dimmed
        Select Case k_key
            Case KeyReincarca
                Return ViewButtonState.Enabled
            Case KeySterge
                Return If(SelectedOperatie() IsNot Nothing, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyCurata
                Return If(gridOperatii.IsFiltered OrElse gridOperatii.SortDirection <> KBotSortDirection.None, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case KeyOrdonare
                Return If(gridOperatii.SortDirection <> KBotSortDirection.None, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case Else
                Throw New ArgumentException("Unknown ribbon key: " & k_key, NameOf(k_key))
        End Select
    End Function

    Private WithEvents _actions As New ViewRibbonActions()

    ''' <summary>The default commands of the ribbon this page takes (slice RBB0-01).</summary>
    Public ReadOnly Property RibbonActions As ViewRibbonActions Implements IRibbonActionsView.RibbonActions
        Get
            Return _actions
        End Get
    End Property

    ' Slice RBB0-01: «Modificare» is «Modifica operatie», «Export» is «Export Excel».
    Private Sub Actions_QueryState(sender As Object, e As ViewRibbonStateEventArgs) Handles _actions.QueryState
        Select Case e.Action
            Case KBotRibbonAction.Modify
                e.Show(Not _busy AndAlso SelectedOperatie() IsNot Nothing, "Modifică operație", "Deschide editorul pentru operația aleasă.")
            Case KBotRibbonAction.Export
                e.Show(Not _busy AndAlso gridOperatii.RowCount > 0, "Export în Excel",
                       "Alegeți ce se exportă în Excel: operațiile așa cum se văd acum în listă (cu filtrele și ordonarea alese) sau toate operațiile anului, fără filtre.")
        End Select
    End Sub

    Private Sub Actions_Modify(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ModifyClicked
        EditeazaOperatie()
    End Sub

    Private Sub Actions_Export(sender As Object, e As ViewRibbonActionEventArgs) Handles _actions.ExportClicked
        ShowMenu(New List(Of CustomPopupItem) From {
            New CustomPopupItem(ItemExcelLista, "Operațiile din &listă (cu filtre)", My.Resources.Resources.excel_export),
            New CustomPopupItem(ItemExcelTot, "Toate operațiile &anului", My.Resources.Resources.excel_export)}, e)
    End Sub

    Public Function RibbonButtonText(k_key As String) As String Implements IViewRibbon.RibbonButtonText
        ' No button of this page changes its text.
        Return String.Empty
    End Function

    Public Sub RunRibbonButton(k_key As String) Implements IViewRibbon.RunRibbonButton
        Try
            Select Case k_key
                Case KeyReincarca : LoadList()
                Case KeyOrdonare : OrdonareImplicita()
                Case KeyCurata : CurataFiltre()
                Case KeySterge : ShowMenu(New List(Of CustomPopupItem) From {
                    New CustomPopupItem(ItemStergeOperatie, "Șterge &operația", My.Resources.Resources.minus_red),
                    New CustomPopupItem(ItemStergeDocument, "Șterge &documentul", My.Resources.Resources.minus_red)})
                Case Else : Throw New ArgumentException("Unknown ribbon key: " & k_key, NameOf(k_key))
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("ModificareOperatiiForm.RunRibbonButton", ex)
        End Try
    End Sub

    ' Slice AV02-17: a small menu under the button pressed (at the cursor when its place is not given), the same way «Importa Stat» of «Burse» does it.
    ' UI boundary (ribbon command): log and swallow.
    Private Sub ShowMenu(k_rows As List(Of CustomPopupItem), Optional k_at As ViewRibbonActionEventArgs = Nothing)
        Try
            If CustomPopup.ClosedJustNow Then Return
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked, Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) Menu_ItemClicked(k_args.Item.Key)
            If k_at Is Nothing Then k_menu.ShowAtCursor(Me) Else k_menu.ShowBelow(k_at.Anchor, k_at.AnchorRect)
        Catch ex As Exception
            GlobalErrorLog.Write("ModificareOperatiiForm.ShowMenu", ex)
        End Try
    End Sub

    ' UI boundary (event of the menu).
    Private Sub Menu_ItemClicked(k_key As String)
        Try
            If IsDisposed Then Return
            Select Case k_key
                Case ItemExcelLista : ExportExcel(True)
                Case ItemExcelTot : ExportExcel(False)
                Case ItemStergeOperatie : StergeOperatie()
                Case ItemStergeDocument : StergeDocument()
            End Select
        Catch ex As Exception
            GlobalErrorLog.Write("ModificareOperatiiForm.Menu_ItemClicked", ex)
        End Try
    End Sub

    Private Async Sub EditeazaOperatie()
        Try
            Dim operatie As OperatieContabila = SelectedOperatie()
            Dim host As KbotForm = TryCast(_host, KbotForm)
            If _busy OrElse operatie Is Nothing OrElse host Is Nothing OrElse operatie.IdSubunitate <= 0 Then Return
            ' Slice AV02-16: the operation says its own subunit, so «Modificare» works on «Toate» too.
            Await host.DeschideNotaManualaAsync(operatie.IdOper, operatie.IdSubunitate, _an)
        Catch ex As Exception
            GlobalErrorLog.Write("ModificareOperatiiForm.EditeazaOperatie", ex)
        End Try
    End Sub

    Private Sub GridOperatii_FilterChanged(sender As Object, e As EventArgs) Handles gridOperatii.FilterChanged
        RefreshButtons()
    End Sub

    ' «Exporta in Excel»: the rows as on screen (filters and sort applied), or the whole year in the default order.
    Private Sub ExportExcel(k_asShown As Boolean)
        Try
            If _busy OrElse gridOperatii.RowCount = 0 Then Return
            Dim k_rows As IEnumerable(Of KBotDataRow) = If(k_asShown, gridOperatii.VisibleRows(), gridOperatii.Rows)
            Dim k_ops As List(Of OperatieContabila) = k_rows.Select(Function(k_r) TryCast(k_r.Tag, OperatieContabila)).Where(Function(k_o) k_o IsNot Nothing).ToList()
            Using k_dialog As New SaveFileDialog()
                k_dialog.Title = "Salvează operațiile ca Excel"
                k_dialog.Filter = "Excel (*.xlsx)|*.xlsx"
                k_dialog.FileName = $"Operatii_contabile_{_an.ToString(CultureInfo.InvariantCulture)}{If(k_asShown AndAlso gridOperatii.IsFiltered, "_filtrat", String.Empty)}.xlsx"
                k_dialog.OverwritePrompt = True
                If k_dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                k_dialog.FileName = AsciiNames.FilePath(k_dialog.FileName)
                Try
                    System.IO.File.WriteAllBytes(k_dialog.FileName, ModificareOperatiiExcel.Build(k_ops))
                Catch ex As System.IO.IOException
                    GlobalErrorLog.Write("ModificareOperatiiForm.ExportExcel", ex)
                    KBotMessage.Show(Me, "Fișierul nu a putut fi scris. Este deschis în alt program sau locul nu permite scrierea.",
                                     Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Using
        Catch ex As Exception
            GlobalErrorLog.Write("ModificareOperatiiForm.ExportExcel", ex)
            If Not IsDisposed Then
                KBotMessage.Show(Me, "Excelul nu a putut fi salvat. Detalii în jurnalul de erori.", Caption, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

End Class
