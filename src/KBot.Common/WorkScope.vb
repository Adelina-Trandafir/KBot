Imports System.Threading

''' <summary>
''' Slice 0097-19: the context a robot operation works in. When an operation enters the robot queue, the queue takes a
''' <see cref="SessionContext.WorkSnapshot"/> (unit, year, subunit, source, program as they were when the operator asked) and runs the
''' operation inside this scope; whatever the operation reads through <see cref="Resolve"/> is that snapshot, not what the title bar shows
''' by then. Outside a queued operation <see cref="Resolve"/> gives the live session.
''' </summary>
''' <remarks>The value flows through the awaits of the operation (AsyncLocal) and is never visible to code that is not part of it.</remarks>
Public NotInheritable Class WorkScope

    Private Shared ReadOnly _current As New AsyncLocal(Of SessionContext)()

    Private Sub New()
    End Sub

    ''' <summary>The snapshot of the operation that is running; Nothing outside a queued operation.</summary>
    Public Shared Property Current As SessionContext
        Get
            Return _current.Value
        End Get
        Set(k_value As SessionContext)
            _current.Value = k_value
        End Set
    End Property

    ''' <summary>The snapshot of the running operation, or <paramref name="k_live"/> when none runs.</summary>
    Public Shared Function Resolve(k_live As SessionContext) As SessionContext
        Return If(_current.Value, k_live)
    End Function
End Class
