Option Strict On
Imports System.Collections.Generic
Imports KBot.Theming

''' <summary>
''' Slice AV10-01: the «Clasificatii» window as a tutorial host. It is modal, so the tutorial builds its ring, veil and
''' bubble for THIS window after it is shown. Every control a step names is found by name; the buttons of the window are
''' in the ribbon, so their anchors and signals come from <c>AvacontMain</c>.
''' </summary>
Partial Public Class ClasificatiiForm
    Implements IKBotTutorialHost

    ''' <summary>The flows this window serves: their <c>host-key:</c> starts with this.</summary>
    Private Const TutorialKeyPrefix As String = "clasificatii-"

    ' The window raises no signal of its own: nothing here needs one.
    Public Event TutorialSignal(k_name As String) Implements IKBotTutorialHost.TutorialSignal

    Public Function TutorialSupports(k_key As String) As Boolean Implements IKBotTutorialHost.TutorialSupports
        Return k_key IsNot Nothing AndAlso k_key.StartsWith(TutorialKeyPrefix, StringComparison.OrdinalIgnoreCase)
    End Function

    Public Sub TutorialBegin(k_request As KBotTutorialRequest) Implements IKBotTutorialHost.TutorialBegin
        ' The window works as always while a tutorial points at it.
    End Sub

    Public Sub TutorialEnd() Implements IKBotTutorialHost.TutorialEnd
        ' Nothing to put back.
    End Sub

    Public Function TutorialAnchor(k_name As String) As IReadOnlyList(Of Rectangle) Implements IKBotTutorialHost.TutorialAnchor
        Return New List(Of Rectangle)()
    End Function

End Class
