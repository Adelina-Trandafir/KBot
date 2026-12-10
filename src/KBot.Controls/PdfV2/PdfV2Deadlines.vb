Option Strict On
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' The ONLY timer of a PDFV2 trap (slice PDFV-01): a set of named one-shot deadlines on one WinForms timer. It is armed
''' for the NEAREST deadline only and stops when none is left, so an idle trap has NO timer running -- the old trap swept
''' every 200 ms (100 / 50 ms in a burst) for as long as a document was open.
'''
''' What a deadline is for: things that must happen WHEN TIME PASSES with no event to announce it -- «the Save As has been
''' hidden for 1 s: it is done», «the click was 700 ms ago and the box is still there: press again», «no script box for
''' 1.2 s: the burst is over», «20 s and the dialog never closed: cancel». Everything else is driven by window events.
'''
''' Every arm / re-arm / cancel / fire is counted and written to <see cref="PdfV2Log"/>. UI thread only.
''' </summary>
Public NotInheritable Class PdfV2Deadlines
    Implements IDisposable

    Private ReadOnly _owner As String
    Private ReadOnly _timer As New Timer()
    ' name -> when it is due, on the PdfV2Log clock (ms).
    Private ReadOnly _due As New Dictionary(Of String, Long)(StringComparer.Ordinal)

    ''' <summary>Raised on the UI thread for each deadline that came due. Argument = its name.</summary>
    Public Event Due As Action(Of String)

    Public Sub New(k_owner As String)
        _owner = k_owner
        AddHandler _timer.Tick, AddressOf OnTick
    End Sub

    ''' <summary>How many deadlines wait now.</summary>
    Public ReadOnly Property Pending As Integer
        Get
            Return _due.Count
        End Get
    End Property

    ''' <summary>True while the timer runs (something is waiting).</summary>
    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _timer.Enabled
        End Get
    End Property

    ''' <summary>The names waiting now, with the milliseconds left, for the state line of the log.</summary>
    Public Function Describe() As String
        If _due.Count = 0 Then Return "none"
        Dim k_now As Long = PdfV2Log.Elapsed()
        Dim k_parts As New List(Of String)()
        For Each k_pair As KeyValuePair(Of String, Long) In _due
            k_parts.Add($"{k_pair.Key}:{k_pair.Value - k_now}ms")
        Next
        Return String.Join(",", k_parts)
    End Function

    ''' <summary>Arms (or re-arms, restarting it) the deadline <paramref name="k_name"/> to come due in <paramref name="k_ms"/>.</summary>
    Public Sub Arm(k_name As String, k_ms As Integer)
        Try
            Dim k_again As Boolean = _due.ContainsKey(k_name)
            _due(k_name) = PdfV2Log.Elapsed() + Math.Max(0, k_ms)
            PdfV2Log.Count("deadline." & If(k_again, "rearmed.", "armed.") & k_name)
            PdfV2Log.Write(_owner, $"DEADLINE {If(k_again, "re-armed", "armed")} «{k_name}» in {k_ms} ms; waiting: {Describe()}")
            Reschedule()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Deadlines.Arm", ex)
        End Try
    End Sub

    ''' <summary>True when <paramref name="k_name"/> is waiting.</summary>
    Public Function IsArmed(k_name As String) As Boolean
        Return _due.ContainsKey(k_name)
    End Function

    ''' <summary>Drops one deadline. Safe when it is not armed.</summary>
    Public Sub Cancel(k_name As String)
        Try
            If Not _due.Remove(k_name) Then Return
            PdfV2Log.Count("deadline.cancelled." & k_name)
            PdfV2Log.Write(_owner, $"DEADLINE cancelled «{k_name}»; waiting: {Describe()}")
            Reschedule()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Deadlines.Cancel", ex)
        End Try
    End Sub

    ''' <summary>Drops every deadline and stops the timer.</summary>
    Public Sub CancelAll(k_why As String)
        Try
            If _due.Count > 0 Then
                PdfV2Log.Count("deadline.cancelled-all")
                PdfV2Log.Write(_owner, $"DEADLINE cancel all ({k_why}); were: {Describe()}")
            End If
            _due.Clear()
            _timer.Stop()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Deadlines.CancelAll", ex)
        End Try
    End Sub

    ' Sets the timer for the nearest deadline, or stops it. Reached from Arm / Cancel / OnTick (wrapped).
    Private Sub Reschedule()
        If _due.Count = 0 Then
            If _timer.Enabled Then
                _timer.Stop()
                PdfV2Log.Write(_owner, "TIMER stopped (no deadline left)")
            End If
            Return
        End If
        Dim k_nearest As Long = Long.MaxValue
        For Each k_value As Long In _due.Values
            If k_value < k_nearest Then k_nearest = k_value
        Next
        Dim k_wait As Integer = CInt(Math.Max(1L, Math.Min(k_nearest - PdfV2Log.Elapsed(), 60000L)))
        _timer.Stop()
        _timer.Interval = k_wait
        _timer.Start()
    End Sub

    ' Timer tick = UI boundary: log and swallow.
    Private Sub OnTick(k_sender As Object, k_e As EventArgs)
        Try
            _timer.Stop()
            Dim k_now As Long = PdfV2Log.Elapsed()
            Dim k_names As New List(Of String)()
            For Each k_pair As KeyValuePair(Of String, Long) In _due
                If k_pair.Value <= k_now Then k_names.Add(k_pair.Key)
            Next
            For Each k_name As String In k_names
                Dim k_late As Long = k_now - _due(k_name)
                _due.Remove(k_name)
                PdfV2Log.Count("deadline.fired." & k_name)
                PdfV2Log.Write(_owner, $"DEADLINE fired «{k_name}» ({k_late} ms after its time)")
                Try
                    RaiseEvent Due(k_name)
                Catch ex As Exception
                    GlobalErrorLog.Write("PdfV2Deadlines.Due(" & k_name & ")", ex)
                End Try
            Next
            Reschedule()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Deadlines.OnTick", ex)
        End Try
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Try
            RemoveHandler _timer.Tick, AddressOf OnTick
            _timer.Stop()
            _timer.Dispose()
            _due.Clear()
        Catch ex As Exception
            GlobalErrorLog.Write("PdfV2Deadlines.Dispose", ex)
        End Try
    End Sub

End Class
