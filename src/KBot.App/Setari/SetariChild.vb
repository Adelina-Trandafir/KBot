Option Strict On
Imports KBot.Common
Imports KBot.Theming

''' <summary>
''' Slice 0114-32: a page of the settings window that sits INSIDE another page (a tab of a horizontal nav list): «Autentificare»
''' in «Informatii», «Finantare.Org» in «Aplicatie», «Semnare DDF» in «Unitate», «Pagina FOREXE» in «FOREXE». The page keeps its own work
''' (it is the same view as before); this only puts it into the host panel, themes it and passes its status line and its busy
''' flag on to the page that holds it.
''' </summary>
Friend NotInheritable Class SetariChild

    Private Sub New()
    End Sub

    ''' <summary>Puts <paramref name="k_view"/> into <paramref name="k_host"/> (fills it) and relays its status line and busy flag.</summary>
    Friend Shared Sub Embed(k_host As Control, k_view As ISetariView, k_onStatus As Action(Of String), k_onBusy As Action(Of Boolean))
        ArgumentNullException.ThrowIfNull(k_host)
        ArgumentNullException.ThrowIfNull(k_view)
        ArgumentNullException.ThrowIfNull(k_onStatus)
        ArgumentNullException.ThrowIfNull(k_onBusy)
        Try
            Dim k_control As Control = DirectCast(k_view, Control)
            k_control.Dock = DockStyle.Fill
            k_host.Controls.Add(k_control)
            ThemeManager.Apply(k_control)
            AddHandler k_view.StatusChanged, Sub(k_text As String) k_onStatus(k_text)
            AddHandler k_view.BusyChanged, Sub(k_busy As Boolean) k_onBusy(k_busy)
        Catch ex As Exception
            GlobalErrorLog.Write("SetariChild.Embed", ex)
            Throw
        End Try
    End Sub

End Class
