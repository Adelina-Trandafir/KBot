Option Strict On
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Linq

Public Enum KBotGraphicSelectionOperation
    CenterHorizontal
    CenterVertical
    AlignLeft
    AlignRight
    AlignTop
    AlignBottom
    SameWidth
    SameHeight
End Enum

Partial Public NotInheritable Class KBotGraphicEditor
    Private ReadOnly p_selection As New List(Of KBotGraphicElement)()
    Private ReadOnly p_dragOrigins As New Dictionary(Of KBotGraphicElement, PointF)()

    ''' <summary>Selection in click order; the last item is the alignment reference.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public ReadOnly Property SelectedElements As IReadOnlyList(Of KBotGraphicElement)
        Get
            Return p_selection.AsReadOnly()
        End Get
    End Property

    Public Sub SelectElements(p_elements As IEnumerable(Of KBotGraphicElement))
        Try
            Dim p_next As KBotGraphicElement() = Array.Empty(Of KBotGraphicElement)()
            If p_layout IsNot Nothing AndAlso p_elements IsNot Nothing Then
                p_next = p_elements.Where(Function(p_element) p_element IsNot Nothing AndAlso p_layout.Elements.Contains(p_element)).Distinct().ToArray()
            End If
            If p_selection.SequenceEqual(p_next) Then Return
            p_selection.Clear()
            p_selection.AddRange(p_next)
            p_selected = p_selection.LastOrDefault()
            p_rotationHandle = RectangleF.Empty
            ClearResizeHandles()
            Invalidate()
            RaiseEvent SelectionChanged(p_selected)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.SelectElements", p_error)
        End Try
    End Sub

    Private Sub ToggleSelection(p_element As KBotGraphicElement)
        Try
            If p_element Is Nothing Then Return
            Dim p_next As New List(Of KBotGraphicElement)(p_selection)
            If Not p_next.Remove(p_element) Then p_next.Add(p_element)
            SelectElements(p_next)
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ToggleSelection", p_error)
        End Try
    End Sub

    Private Sub NotifySelectionMoved()
        Try
            Invalidate()
            For Each p_element As KBotGraphicElement In p_selection
                RaiseEvent PositionChanged(p_element)
            Next
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.NotifySelectionMoved", p_error)
        End Try
    End Sub

    ''' <summary>Applies an operation to the selection as one undoable edit.</summary>
    Public Function ApplySelectionOperation(p_operation As KBotGraphicSelectionOperation) As String
        Dim p_previous As New List(Of SelectionGeometry)()
        Dim p_applied As Boolean = False
        Try
            If p_layout Is Nothing OrElse p_selection.Count < 2 OrElse Capture Then Return "Selectați cel puțin două elemente."
            Dim p_reference As RectangleF
            If Not TryGetVisibleBounds(p_selected, p_reference) Then Return "Elementul de referință nu are un contur disponibil."
            For Each p_element As KBotGraphicElement In p_selection
                If ReferenceEquals(p_element, p_selected) Then Continue For
                Dim p_bounds As RectangleF
                If Not TryGetVisibleBounds(p_element, p_bounds) Then Return "Elementul «" & p_element.Caption & "» nu are un contur disponibil."
                p_previous.Add(New SelectionGeometry(p_element))
                Select Case p_operation
                    Case KBotGraphicSelectionOperation.CenterHorizontal
                        p_element.X += (p_reference.Left + p_reference.Right - p_bounds.Left - p_bounds.Right) / 2.0F
                    Case KBotGraphicSelectionOperation.CenterVertical
                        p_element.Y += (p_reference.Top + p_reference.Bottom - p_bounds.Top - p_bounds.Bottom) / 2.0F
                    Case KBotGraphicSelectionOperation.AlignLeft
                        p_element.X += p_reference.Left - p_bounds.Left
                    Case KBotGraphicSelectionOperation.AlignRight
                        p_element.X += p_reference.Right - p_bounds.Right
                    Case KBotGraphicSelectionOperation.AlignTop
                        p_element.Y += p_reference.Top - p_bounds.Top
                    Case KBotGraphicSelectionOperation.AlignBottom
                        p_element.Y += p_reference.Bottom - p_bounds.Bottom
                    Case KBotGraphicSelectionOperation.SameWidth, KBotGraphicSelectionOperation.SameHeight
                        Dim p_horizontal As Boolean = p_operation = KBotGraphicSelectionOperation.SameWidth
                        Dim p_target As Single = If(p_horizontal, p_reference.Width, p_reference.Height)
                        If Not ResizeToExtent(p_element, p_bounds, p_target, p_horizontal) Then
                            Return "Dimensiunea elementului «" & p_element.Caption & "» nu poate fi egalată în limitele sale de redimensionare."
                        End If
                    Case Else
                        Return "Comanda de aliniere nu este disponibilă."
                End Select
            Next
            p_applied = True
            Invalidate()
            For Each p_state As SelectionGeometry In p_previous
                If p_operation = KBotGraphicSelectionOperation.SameWidth OrElse p_operation = KBotGraphicSelectionOperation.SameHeight Then
                    RaiseEvent ElementResized(p_state.Element)
                Else
                    RaiseEvent PositionChanged(p_state.Element)
                End If
            Next
            RaiseEvent EditCompleted()
            Return String.Empty
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ApplySelectionOperation", p_error)
            Return "Comanda nu a putut fi executată. Detalii în jurnalul de erori."
        Finally
            If Not p_applied Then
                Try
                    For Each p_state As SelectionGeometry In p_previous
                        p_state.Restore()
                    Next
                    Invalidate()
                Catch p_restoreError As Exception
                    If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ApplySelectionOperation.Restore", p_restoreError)
                End Try
            End If
        End Try
    End Function

    Private Function TryGetVisibleBounds(p_element As KBotGraphicElement, ByRef p_bounds As RectangleF) As Boolean
        Try
            Dim p_path As GraphicsPath = Nothing
            If p_layout.CreateElementPath(p_element, p_path).Length <> 0 Then Return False
            Using p_path
                If p_path.PointCount = 0 Then Return False
                p_bounds = p_path.GetBounds()
                Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
                If p_stroked IsNot Nothing Then p_bounds.Inflate(p_stroked.StrokeWidth / 2.0F, p_stroked.StrokeWidth / 2.0F)
                Return True
            End Using
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.TryGetVisibleBounds", p_error)
            Return False
        End Try
    End Function

    Private Function ResizeToExtent(p_element As KBotGraphicElement, p_original As RectangleF, p_target As Single, p_horizontal As Boolean) As Boolean
        Try
            Const p_tolerance As Single = 0.01F
            Dim p_bounds As RectangleF = p_original
            Dim p_box As KBotGraphicBoxElement = TryCast(p_element, KBotGraphicBoxElement)
            Dim p_line As KBotGraphicLine = TryCast(p_element, KBotGraphicLine)
            Dim p_text As KBotGraphicText = TryCast(p_element, KBotGraphicText)
            Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
            Dim p_angle As Double = p_element.RotationDegrees * Math.PI / 180.0
            ' Text and oblique boxes are resized proportionally; an axis-aligned box changes only the requested dimension.
            For p_attempt As Integer = 0 To 8
                Dim p_extent As Single = If(p_horizontal, p_bounds.Width, p_bounds.Height)
                If Math.Abs(p_target - p_extent) <= p_tolerance Then
                    p_element.X += p_original.Left - p_bounds.Left
                    p_element.Y += p_original.Top - p_bounds.Top
                    Return True
                End If
                If p_attempt = 8 Then Return False
                Dim p_stroke As Single = If(p_stroked Is Nothing, 0.0F, p_stroked.StrokeWidth)
                Dim p_pathExtent As Single = p_extent - p_stroke
                If p_line IsNot Nothing AndAlso p_pathExtent < 0.001F Then
                    ' A perpendicular line has only its stroke thickness on this axis.
                    p_line.StrokeWidth = p_target
                Else
                    If p_pathExtent <= 0 OrElse p_target <= p_stroke Then Return False
                    Dim p_factor As Single = (p_target - p_stroke) / p_pathExtent
                    If p_box IsNot Nothing Then
                        If Math.Abs(Math.Sin(p_angle)) < 0.00001 Then
                            If p_horizontal Then
                                p_box.Width *= p_factor
                            Else
                                p_box.Height *= p_factor
                            End If
                        ElseIf Math.Abs(Math.Cos(p_angle)) < 0.00001 Then
                            If p_horizontal Then
                                p_box.Height *= p_factor
                            Else
                                p_box.Width *= p_factor
                            End If
                        Else
                            p_box.Width *= p_factor
                            p_box.Height *= p_factor
                        End If
                    ElseIf p_line IsNot Nothing Then
                        p_line.Length *= p_factor
                    ElseIf p_text IsNot Nothing Then
                        p_text.FontSize *= p_factor
                    Else
                        Return False
                    End If
                End If
                If Not TryGetVisibleBounds(p_element, p_bounds) Then Return False
            Next
            Return False
        Catch p_error As Exception
            If Not KBotDesignTime.IsDesignTime(Me) Then GlobalErrorLog.Write("KBotGraphicEditor.ResizeToExtent", p_error)
            Return False
        End Try
    End Function

    Private NotInheritable Class SelectionGeometry
        Private ReadOnly p_element As KBotGraphicElement
        Private ReadOnly p_origin As PointF
        Private ReadOnly p_width As Single
        Private ReadOnly p_height As Single
        Private ReadOnly p_stroke As Single
        Private ReadOnly p_length As Single
        Private ReadOnly p_font As Single

        Public Sub New(p_value As KBotGraphicElement)
            p_element = p_value
            p_origin = New PointF(p_value.X, p_value.Y)
            Dim p_box As KBotGraphicBoxElement = TryCast(p_value, KBotGraphicBoxElement)
            Dim p_line As KBotGraphicLine = TryCast(p_value, KBotGraphicLine)
            Dim p_text As KBotGraphicText = TryCast(p_value, KBotGraphicText)
            Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_value, KBotGraphicStrokedElement)
            If p_box IsNot Nothing Then
                p_width = p_box.Width
                p_height = p_box.Height
            End If
            If p_line IsNot Nothing Then p_length = p_line.Length
            If p_stroked IsNot Nothing Then p_stroke = p_stroked.StrokeWidth
            If p_text IsNot Nothing Then p_font = p_text.FontSize
        End Sub

        Public ReadOnly Property Element As KBotGraphicElement
            Get
                Return p_element
            End Get
        End Property

        Public Sub Restore()
            p_element.X = p_origin.X
            p_element.Y = p_origin.Y
            Dim p_box As KBotGraphicBoxElement = TryCast(p_element, KBotGraphicBoxElement)
            Dim p_line As KBotGraphicLine = TryCast(p_element, KBotGraphicLine)
            Dim p_text As KBotGraphicText = TryCast(p_element, KBotGraphicText)
            Dim p_stroked As KBotGraphicStrokedElement = TryCast(p_element, KBotGraphicStrokedElement)
            If p_box IsNot Nothing Then
                p_box.Width = p_width
                p_box.Height = p_height
            End If
            If p_line IsNot Nothing Then p_line.Length = p_length
            If p_stroked IsNot Nothing Then p_stroked.StrokeWidth = p_stroke
            If p_text IsNot Nothing Then p_text.FontSize = p_font
        End Sub
    End Class
End Class
