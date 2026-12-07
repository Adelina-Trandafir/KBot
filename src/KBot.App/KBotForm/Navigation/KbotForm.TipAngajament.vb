Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice 0131-04: the type of an angajament, set from the main tree. A right click on an angajament selects it
''' (as before) and opens the list of types with the current one ticked; choosing one saves it at once.
''' </summary>
Partial Public Class KbotForm

    ' Key of a type row: the prefix + IdTip; 0 = no type.
    Private Const TIP_PREFIX As String = "tip-"
    Private Const TIP_TITLU As String = "tip-titlu"

    ' Read once per run: the list is a fixed one of the common database.
    Private _tipuriAngajament As List(Of TipAngajament)

    ''' <summary>The list of types at the mouse. UI boundary (fire-and-forget from the tree): logs and shows.</summary>
    Private Async Sub ArataMeniulTipului(k_info As AngajamentTreeInfo)
        Try
            If k_info Is Nothing OrElse ModDirector Then Return
            Dim k_api As IDdfTipApi = TryCast(_apiClient, IDdfTipApi)
            If k_api Is Nothing Then Throw New InvalidOperationException("The API client does not implement IDdfTipApi.")
            Dim k_punct As Point = Cursor.Position
            If _tipuriAngajament Is Nothing Then
                _tipuriAngajament = Await WithReauth(Of List(Of TipAngajament))(
                    Function() k_api.GetTipuriAngajamentAsync(CancellationToken.None))
            End If
            If IsDisposed Then Return

            Dim k_rows As New List(Of CustomPopupItem) From {
                New CustomPopupItem(TIP_TITLU, "Tipul angajamentului") With {.Enabled = False},
                CustomPopupItem.Separator(),
                New CustomPopupItem(TIP_PREFIX & "0", TipAngajament.FaraTip) With {.Checked = Not k_info.IdTip.HasValue}}
            For Each k_tip As TipAngajament In _tipuriAngajament
                k_rows.Add(New CustomPopupItem(TIP_PREFIX & k_tip.IdTip.ToString(CultureInfo.InvariantCulture), k_tip.Denumire) With {
                    .Checked = Nullable.Equals(k_info.IdTip, CType(k_tip.IdTip, Integer?)),
                    .Tag = k_tip})
            Next

            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim k_menu As New CustomPopup(k_rows)
            AddHandler k_menu.ItemClicked,
                Sub(sender As Object, e As CustomPopupItemEventArgs)
                    SalveazaTipulAngajamentului(k_info, TryCast(e.Item.Tag, TipAngajament))
                End Sub
            k_menu.ShowAt(tree, k_punct)
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ArataMeniulTipului", ex)
            KBotMessage.Show(Me, If(TypeOf ex Is ApiException, ex.Message, "Tipurile de angajament nu au putut fi citite. Detalii în jurnalul de erori."),
                             "Tipul angajamentului", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' k_tip = Nothing means «no type». UI boundary (fire-and-forget from the menu): logs and shows.
    Private Async Sub SalveazaTipulAngajamentului(k_info As AngajamentTreeInfo, k_tip As TipAngajament)
        Try
            Dim k_idTip As Integer? = If(k_tip Is Nothing, CType(Nothing, Integer?), k_tip.IdTip)
            If Nullable.Equals(k_info.IdTip, k_idTip) Then Return
            Dim k_api As IDdfTipApi = DirectCast(_apiClient, IDdfTipApi)
            Await WithReauth(Of Boolean)(
                Function() k_api.SaveTipAngajamentAsync(k_info.CodAngajament, k_idTip, CancellationToken.None))
            If IsDisposed Then Return

            Dim k_nume As String = If(k_tip Is Nothing, String.Empty, k_tip.Denumire)
            k_info.IdTip = k_idTip
            k_info.TipAngajament = k_nume
            ' The tree may have been read again meanwhile: the row it holds now gets the same values.
            Dim k_actual As AngajamentTreeInfo = Nothing
            If _state.TreeInfos.TryGetValue(k_info.CodAngajament, k_actual) Then
                k_actual.IdTip = k_idTip
                k_actual.TipAngajament = k_nume
            End If
            RefreshInfoForm()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.SalveazaTipulAngajamentului", ex)
            KBotMessage.Show(Me, If(TypeOf ex Is ApiException, ex.Message, "Tipul angajamentului nu a putut fi salvat. Detalii în jurnalul de erori."),
                             "Tipul angajamentului", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

End Class
