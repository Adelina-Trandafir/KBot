Option Strict On
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

' Slice AV02-11: when no subunit is in force at open, the WINDOW says why, once, after it is on screen; the pages stay empty and say nothing.
Partial Public Class OperatiiSabloaneForm

    ' UI boundary: logs and swallows. The warning comes after the window is on screen, so it never covers a half-drawn one.
    Protected Overrides Sub OnShown(e As EventArgs)
        Try
            MyBase.OnShown(e)
            If _session Is Nothing OrElse _idSubunitate.HasValue Then Return
            ' Slice AV02-13: on «Toate» the operator is told to choose, and the list is dropped down so the place to choose from is plain.
            If _mustPickSubunit Then
                KBotMessage.Show(Me, "Alegeți o subunitate în bara de titlu: operațiile contabile se salvează pe o subunitate.",
                                 "Operații contabile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                If Not IsDisposed Then BeginInvoke(New Action(AddressOf DropSubunitList))
                Return
            End If
            KBotMessage.Show(Me, NoSubunitText(), "Operații contabile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.OnShown", ex)
        End Try
    End Sub

    ' Drops the subunit list down: on the window's own bar, or on the application's when the window is maximised and its own bar is hidden
    ' (the application's bar then holds the window's choices and the pick comes back through it). UI boundary: logs and swallows.
    Private Sub DropSubunitList()
        Try
            If IsDisposed OrElse _idSubunitate.HasValue Then Return
            Dim k_bar As KBotCaptionBar = If(capBar.Visible, capBar, _mainBar)
            If k_bar IsNot Nothing Then k_bar.OpenSelector(KBotCaptionBar.SelectorSubunit)
        Catch ex As Exception
            GlobalErrorLog.Write("OperatiiSabloaneForm.DropSubunitList", ex)
        End Try
    End Sub

    ' Why no subunit is in force, in the operator's words. Each cause has its own text and its own way out.
    Private Function NoSubunitText() As String
        Dim k_break As String = Environment.NewLine & Environment.NewLine
        If _subunits Is Nothing Then
            Return "Lista de subunități nu a fost citită, așa că fereastra nu știe pe ce subunitate să lucreze." & k_break &
                   "Închideți fereastra și deschideți-o din nou. Dacă mesajul revine, cauza este scrisă în jurnalul de erori."
        End If
        Return "Unitatea nu are nicio subunitate activă pentru anul ales, iar operațiile se salvează pe o subunitate." & k_break &
               "Creați sau activați subunitatea în «Plan de conturi», apoi deschideți din nou această fereastră."
    End Function

End Class
