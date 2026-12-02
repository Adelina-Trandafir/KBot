Option Strict On
Imports System.Threading.Tasks
Imports KBot.Common
Imports KBot.Theming

' Slice AV20-08: the buttons of the page in the ribbon of the main window. Only «Importa Excel» is the page's own; «Salveaza» and «Renunta» stay hidden until the save of
' the scholarships is ported (the next step of the plan).
Partial Public Class BursePage

    Public Event RibbonStateChanged As EventHandler Implements ISablonRibbonPage.RibbonStateChanged

    ''' <summary>Nothing is typed on this page and nothing waits to be saved.</summary>
    Public ReadOnly Property HasPending As Boolean Implements ISablonPagina.HasPending
        Get
            Return False
        End Get
    End Property

    Public Function CommitAsync() As Task(Of Boolean) Implements ISablonPagina.CommitAsync
        Return Task.FromResult(True)
    End Function

    Public Sub FlushTyped() Implements ISablonRibbonPage.FlushTyped
    End Sub

    Public Function RibbonState(k_key As String) As ViewButtonState Implements ISablonRibbonPage.RibbonState
        Select Case k_key
            Case OperatiiRibbon.KeyImportBurse
                If Not _bound Then Return ViewButtonState.Hidden
                Return If(_loaded AndAlso Not _busy, ViewButtonState.Enabled, ViewButtonState.Dimmed)
            Case OperatiiRibbon.KeySave, OperatiiRibbon.KeyDiscard
                Return ViewButtonState.Hidden
            Case Else
                Return OperatiiRibbon.StateOf(k_key, False, False)
        End Select
    End Function

    ' UI boundary (ribbon click, passed by the window): log and swallow.
    Public Sub RunRibbon(k_key As String) Implements ISablonRibbonPage.RunRibbon
        Try
            If RibbonState(k_key) <> ViewButtonState.Enabled Then Return
            If String.Equals(k_key, OperatiiRibbon.KeyImportBurse, StringComparison.Ordinal) Then ImportFromRibbon()
        Catch ex As Exception
            GlobalErrorLog.Write("BursePage.RunRibbon", ex)
        End Try
    End Sub

End Class
