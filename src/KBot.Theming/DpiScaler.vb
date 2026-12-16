Option Strict On
Imports System.Drawing
Imports System.Windows.Forms
Imports KBot.Common

''' <summary>
''' THE calculator of the K-BOT pixel measures (slice 0066-04): the only place that turns a logical
''' number (px at 96 dpi) into pixels on this screen and back, and the only place that reads in
''' which dpi a designer wrote its numbers.
'''
''' <para><b>Why it exists.</b> The tree, the grid and the table each carried their own copy of
''' «read the scale, multiply, round, divide back», and every other measure rounded in
''' <see cref="AppScaling.Scale"/>. The copies drifted: one of them took its snapshot before there
''' was anything to read the designer's dpi from, and only the windows built on it were wrong. A
''' control with measures of its own now keeps one <see cref="DpiScaler"/> and asks it; it writes
''' no multiplication and no rounding of its own.</para>
'''
''' <para><b>A structure on purpose.</b> A control may be asked for a measure while the base
''' constructor still runs, before any of its own fields exist; a fresh structure answers there
''' with the scale 1.</para>
''' </summary>
Public Structure DpiScaler

    ' 0 = never read; Factor says 1 then.
    Private _factor As Single

    ''' <summary>The scale last read (1 = 96 dpi).</summary>
    Public ReadOnly Property Factor As Single
        Get
            Return If(_factor > 0F, _factor, 1.0F)
        End Get
    End Property

    ''' <summary>
    ''' Reads the scale of the control again from <see cref="AppScaling.FactorFor"/> (screen dpi x
    ''' the operator's text size). True when it changed. <paramref name="k_oneAtDesignTime"/> is for
    ''' a control whose designer already writes screen pixels into what is being scaled (the table's
    ''' styles): scaling them again on the design surface would show them twice as big.
    ''' </summary>
    Public Function Refresh(k_control As Control, Optional k_oneAtDesignTime As Boolean = False) As Boolean
        Dim k_fresh As Single = If(k_oneAtDesignTime AndAlso KBotDesignTime.IsDesignTime(k_control), 1.0F, AppScaling.FactorFor(k_control))
        If k_fresh <= 0F OrElse Single.IsNaN(k_fresh) OrElse Single.IsInfinity(k_fresh) OrElse k_fresh = Factor Then Return False
        _factor = k_fresh
        Return True
    End Function

    ' ── Logical -> screen ────────────────────────────────────────────────────

    ''' <summary>Logical px to whole screen px, at the scale last read.</summary>
    Public Function Px(k_logical As Integer) As Integer
        Return ToPx(k_logical, Factor)
    End Function

    ''' <summary>The same for a measure held as a fraction (a table style).</summary>
    Public Function Px(k_logical As Single) As Single
        Return ToPx(k_logical, Factor)
    End Function

    ''' <summary>A size, side by side.</summary>
    Public Function Px(k_logical As Size) As Size
        Return New Size(Px(k_logical.Width), Px(k_logical.Height))
    End Function

    ' ── Screen -> logical ────────────────────────────────────────────────────

    ''' <summary>Screen px back to whole logical px (a column dragged with the mouse, a measured height).</summary>
    Public Function Logical(k_device As Integer) As Integer
        Return CInt(Math.Round(k_device / Factor))
    End Function

    ''' <summary>The same without rounding, for a measure held as a fraction.</summary>
    Public Function Logical(k_device As Single) As Single
        Return k_device / Factor
    End Function

    ' ── The one rounding ─────────────────────────────────────────────────────

    ''' <summary>A value times a factor, in whole pixels. Every K-BOT measure is rounded here and nowhere else.</summary>
    Public Shared Function ToPx(k_value As Single, k_factor As Single) As Integer
        Return CInt(Math.Round(k_value * k_factor))
    End Function

    ''' <summary>A padding times a factor, side by side, in whole pixels.</summary>
    Public Shared Function ToPx(k_padding As Padding, k_factor As Single) As Padding
        Return New Padding(ToPx(k_padding.Left, k_factor), ToPx(k_padding.Top, k_factor),
                           ToPx(k_padding.Right, k_factor), ToPx(k_padding.Bottom, k_factor))
    End Function

    ' ── The dpi a designer wrote in ──────────────────────────────────────────

    ''' <summary>
    ''' The dpi the designer numbers of this control are in: the <c>AutoScaleDimensions</c> of the
    ''' nearest container that scales for itself (<c>AutoScaleMode</c> other than Inherit) when it
    ''' scales by Dpi; 96 for a Font-mode or None container, for no container at all and at design
    ''' time, where the surface shows the authored pixels as they are.
    ''' </summary>
    Public Shared Function DesignDpiOf(k_control As Control) As Single
        ArgumentNullException.ThrowIfNull(k_control)
        If KBotDesignTime.IsDesignTime(k_control) Then Return 96.0F
        Dim k_box As ContainerControl = ScalingContainerOf(k_control)
        If k_box IsNot Nothing AndAlso k_box.AutoScaleMode = AutoScaleMode.Dpi AndAlso k_box.AutoScaleDimensions.Width > 0F Then
            Return k_box.AutoScaleDimensions.Width
        End If
        Return 96.0F
    End Function

    ''' <summary>
    ''' True when there is somebody to read the designer's dpi from. A parent alone is not enough:
    ''' a designer builds the tree from the leaves up and the form takes it last, so a control can
    ''' have a parent, a grandparent and no form yet.
    ''' </summary>
    Public Shared Function HasScalingContainer(k_control As Control) As Boolean
        ArgumentNullException.ThrowIfNull(k_control)
        Return ScalingContainerOf(k_control) IsNot Nothing
    End Function

    Private Shared Function ScalingContainerOf(k_control As Control) As ContainerControl
        Dim k_p As Control = k_control.Parent
        While k_p IsNot Nothing
            Dim k_box As ContainerControl = TryCast(k_p, ContainerControl)
            If k_box IsNot Nothing AndAlso k_box.AutoScaleMode <> AutoScaleMode.Inherit Then Return k_box
            k_p = k_p.Parent
        End While
        Return Nothing
    End Function

End Structure
