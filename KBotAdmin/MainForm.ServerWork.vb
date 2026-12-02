Option Strict On

''' <summary>
''' The window refuses clicks while the server works (slice ME01-47): it listens to <see cref="ServerWork"/> and disables
''' the ribbon and the area of the trees and pages. The caption bar (minimize, close into the tray) and the status bar
''' (busy bar, status text) stay usable. Text inputs are left out (slice ME20-01): see <see cref="DisableAroundTextInputs"/>.
''' Only controls that were enabled are switched and remembered, so nothing a page had disabled is switched on by mistake.
''' </summary>
Partial Public Class MainForm

    ''' <summary>The control that had the focus when the work started; it gets it back at the end.</summary>
    Private _focusBeforeWork As Control

    ''' <summary>True while the window is locked for server work (slice ME20-01).</summary>
    Private _lockedByWork As Boolean

    ''' <summary>The controls this lock disabled; only these are enabled again at the end.</summary>
    Private ReadOnly _disabledByWork As New List(Of Control)

    ''' <summary>Called from the constructor.</summary>
    Private Sub ListenToServerWork()
        AddHandler ServerWork.StartWorking, AddressOf ServerWork_StartWorking
        AddHandler ServerWork.StopWorking, AddressOf ServerWork_StopWorking
        AddHandler ServerWork.ErrorWorking, AddressOf ServerWork_ErrorWorking
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        RemoveHandler ServerWork.StartWorking, AddressOf ServerWork_StartWorking
        RemoveHandler ServerWork.StopWorking, AddressOf ServerWork_StopWorking
        RemoveHandler ServerWork.ErrorWorking, AddressOf ServerWork_ErrorWorking
        MyBase.OnFormClosed(e)
    End Sub

    Private Sub ServerWork_StartWorking()
        FollowServerWork()
    End Sub

    Private Sub ServerWork_StopWorking()
        FollowServerWork()
    End Sub

    ''' <summary>The error is already in the log; the page that asked for the work shows it to the operator.</summary>
    Private Sub ServerWork_ErrorWorking(k_error As Exception)
        FollowServerWork()
    End Sub

    ''' <summary>
    ''' The events can come from a worker thread (Publicare runs its server work inside Task.Run): then the change is
    ''' posted to the window's thread. Whoever runs it applies the state of that moment, so the order cannot leave it wrong.
    ''' </summary>
    Private Sub FollowServerWork()
        Try
            If IsDisposed OrElse Not IsHandleCreated Then Return
            If InvokeRequired Then
                BeginInvoke(New Action(AddressOf ApplyServerWork))
            Else
                ApplyServerWork()
            End If
        Catch ex As Exception
            ' UI boundary (event of another thread): logged, never rethrown into the server work.
            GlobalErrorLog.Write("MainForm.FollowServerWork", ex)
        End Try
    End Sub

    Private Sub ApplyServerWork()
        Try
            Dim k_locking As Boolean = ServerWork.IsWorking
            If k_locking = _lockedByWork Then Return
            _lockedByWork = k_locking
            If k_locking Then
                _focusBeforeWork = InnermostFocus()
                DisableAroundTextInputs(ribbon)
                DisableAroundTextInputs(tlyMain)
                Return
            End If
            For Each k_control As Control In _disabledByWork
                If Not k_control.IsDisposed Then k_control.Enabled = True
            Next
            _disabledByWork.Clear()
            Dim k_focus As Control = _focusBeforeWork
            _focusBeforeWork = Nothing
            If k_focus IsNot Nothing AndAlso Not k_focus.IsDisposed AndAlso k_focus.CanFocus Then k_focus.Focus()
        Catch ex As Exception
            GlobalErrorLog.Write("MainForm.ApplyServerWork", ex)
        End Try
    End Sub

    ''' <summary>
    ''' Disables everything under <paramref name="k_control"/> except the text inputs. A control that holds a text input
    ''' (at any depth) stays enabled, because a disabled parent would disable the input too; its children are visited one
    ''' by one. A control with no text input inside is disabled whole. Only controls that were enabled are switched
    ''' (and remembered), so the end of the work never enables what a page had disabled.
    ''' </summary>
    Private Sub DisableAroundTextInputs(k_control As Control)
        If IsTextInput(k_control) Then Return
        If Not IsPlainContainer(k_control) OrElse Not ContainsTextInput(k_control) Then
            If k_control.Enabled Then
                k_control.Enabled = False
                _disabledByWork.Add(k_control)
            End If
            Return
        End If
        For Each k_child As Control In k_control.Controls
            DisableAroundTextInputs(k_child)
        Next
    End Sub

    ''' <summary>
    ''' Only layout containers are opened. The ribbon, the trees and the grids paint themselves and keep hidden helper
    ''' children (a filter box, an inline editor): they are disabled whole, never searched for text inputs.
    ''' </summary>
    Private Shared Function IsPlainContainer(k_control As Control) As Boolean
        Return TypeOf k_control Is Panel OrElse TypeOf k_control Is TableLayoutPanel OrElse TypeOf k_control Is SplitContainer _
            OrElse TypeOf k_control Is TabControl OrElse TypeOf k_control Is GroupBox OrElse TypeOf k_control Is UserControl
    End Function

    Private Shared Function ContainsTextInput(k_control As Control) As Boolean
        For Each k_child As Control In k_control.Controls
            If IsTextInput(k_child) OrElse (IsPlainContainer(k_child) AndAlso ContainsTextInput(k_child)) Then Return True
        Next
        Return False
    End Function

    ''' <summary>The boxes the operator types or selects text in; they stay usable while the server works.</summary>
    Private Shared Function IsTextInput(k_control As Control) As Boolean
        Return TypeOf k_control Is TextBoxBase OrElse TypeOf k_control Is KBotTextBox _
            OrElse TypeOf k_control Is KBotTextField OrElse TypeOf k_control Is KBotRichTextEditor
    End Function

    ''' <summary>The control that really holds the focus (the active control of the active control ...).</summary>
    Private Function InnermostFocus() As Control
        Dim k_control As Control = ActiveControl
        Do While TypeOf k_control Is ContainerControl AndAlso DirectCast(k_control, ContainerControl).ActiveControl IsNot Nothing
            k_control = DirectCast(k_control, ContainerControl).ActiveControl
        Loop
        Return k_control
    End Function

End Class
