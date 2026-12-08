Option Strict On
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

''' <summary>
''' The right-click menu of the three grids (slice EXT0-01): «Deschide extrasul» and
''' «Tipărește extrasul» for the statement the row belongs to. The panel does not talk to the API:
''' it raises <see cref="ExtrasPdfRequested"/> and the host does the work.
''' </summary>
Partial Public Class ExtrasePanel

    Private Const MENU_DESCHIDE As String = "extras-deschide"
    Private Const MENU_TIPARESTE As String = "extras-tipareste"

    Public Event ExtrasPdfRequested As EventHandler(Of ExtrasPdfEventArgs)

    Private Sub Grids_MouseUp(sender As Object, e As MouseEventArgs) _
        Handles gridAntete.MouseUp, gridZi.MouseUp, gridOperatiuni.MouseUp
        Try
            If e.Button <> MouseButtons.Right Then Return
            Dim grid As KBotDataView = DirectCast(sender, KBotDataView)
            Dim index As Integer = grid.RowIndexAt(e.Location)
            If index < 0 Then Return   ' header, footer, group band or empty area
            grid.CurrentRowIndex = index

            Dim antet As ExtrasAntet = AntetOf(grid.CurrentRow)
            If antet Is Nothing OrElse Not antet.IdExf.HasValue Then Return

            Dim rows As New List(Of CustomPopupItem) From {
                New CustomPopupItem(MENU_DESCHIDE, "&Deschide extrasul"),
                New CustomPopupItem(MENU_TIPARESTE, "&Tipărește extrasul")
            }
            ' NOT in a «Using»: shown modeless, the popup disposes itself when it closes.
            Dim menu As New CustomPopup(rows)
            AddHandler menu.ItemClicked,
                Sub(k_sender As Object, k_args As CustomPopupItemEventArgs) PdfMenuChosen(k_args.Item.Key, antet)
            menu.ShowAt(grid, grid.PointToScreen(e.Location))
        Catch ex As Exception
            ' UI boundary (event handler): log and swallow.
            GlobalErrorLog.Write("ExtrasePanel.Grids_MouseUp", ex)
        End Try
    End Sub

    ' A row is either a statement header or an operation, which points at its header.
    Private Function AntetOf(row As KBotDataRow) As ExtrasAntet
        If row Is Nothing Then Return Nothing
        Dim antet As ExtrasAntet = TryCast(row.Tag, ExtrasAntet)
        If antet IsNot Nothing Then Return antet
        Dim operatiune As ExtrasOperatiune = TryCast(row.Tag, ExtrasOperatiune)
        If operatiune Is Nothing OrElse Not operatiune.IdFxh.HasValue Then Return Nothing
        _antetById.TryGetValue(operatiune.IdFxh.Value, antet)
        Return antet
    End Function

    Private Sub PdfMenuChosen(key As String, antet As ExtrasAntet)
        Try
            Select Case key
                Case MENU_DESCHIDE
                    RaiseEvent ExtrasPdfRequested(Me, New ExtrasPdfEventArgs(antet, ExtrasPdfAction.Deschide))
                Case MENU_TIPARESTE
                    RaiseEvent ExtrasPdfRequested(Me, New ExtrasPdfEventArgs(antet, ExtrasPdfAction.Tipareste))
                Case Else
                    Throw New ArgumentException("Rând necunoscut în meniul extraselor: «" & key & "».")
            End Select
        Catch ex As Exception
            ' UI boundary (popup event): log and swallow.
            GlobalErrorLog.Write("ExtrasePanel.PdfMenuChosen", ex)
        End Try
    End Sub

End Class
