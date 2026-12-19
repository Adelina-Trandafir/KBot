Option Strict On
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Ajutoare geometrice partajate de controalele tematizate (KBotCaptionBar,
''' KBotTextField, KBotBusyBar, KBotNotice, KBotNavList): scalare DPI, cale dreptunghi
''' rotunjit, amestec de culori și umplerea „modern" cu gradient. Pur funcțional, fără stare.
''' PUBLIC (nu Friend): controalele care le folosesc trăiesc acum în KBot.Controls —
''' toate controalele K-BOT stau în acel proiect, motorul de teme rămâne doar motor.
''' </summary>
Public Module ThemeShapes

    ''' <summary>
    ''' Scalează o valoare logică (px @96dpi) la scara controlului.
    '''
    ''' <para>Din felia 0036 formula NU mai stă aici: răspunsul vine din
    ''' <see cref="AppScaling"/>, sursa unică a scării, fiindcă operatorul o poate acum fixa la
    ''' 100% sau pune un factor al lui. Funcția rămâne pe loc — o cheamă vreo 157 de locuri din
    ''' pictura controalelor — dar e un drum, nu o decizie.</para>
    '''
    ''' <para>Comportamentul implicit e neschimbat: pe <see cref="ScalingMode.Automatic"/> tot
    ''' <c>DeviceDpi / 96</c> se calculează, cu aceeași cădere pe 96 când handle-ul încă nu
    ''' există.</para>
    ''' </summary>
    Public Function ScaleDpi(ctrl As Control, logical As Integer) As Integer
        Return AppScaling.Scale(ctrl, logical)
    End Function

    ''' <summary>
    ''' Slice 00EF-37: THE place the corner radius of the controls comes from. <paramref name="pinnedLogical"/> is what the operator set
    ''' on the control (logical px, -1 = «not set»); not set = the radius of the current theme (<c>Style.CornerRadius</c>, one number per
    ''' scheme in <c>BuiltInSchemes</c>). Returns DPI-scaled px, never below 0. Combo, text boxes, date pickers, popups and buttons all
    ''' read it, so changing the number of a scheme changes them together.
    ''' </summary>
    Public Function CornerRadiusPx(ctrl As Control, pinnedLogical As Integer) As Integer
        Dim logical As Integer = If(pinnedLogical >= 0, pinnedLogical, ThemeManager.Current.Style.CornerRadius)
        Return ScaleDpi(ctrl, Math.Max(0, logical))
    End Function

    ''' <summary>
    ''' Cale dreptunghi cu colțuri rotunjite. <paramref name="radius"/> e deja în px
    ''' scalați. radius &lt;= 0 => dreptunghi simplu. Diametrul e limitat la latura mică.
    ''' </summary>
    Public Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height))
        If d <= 0 Then
            path.AddRectangle(bounds)
            Return path
        End If
        Dim arc As New Rectangle(bounds.Location, New Size(d, d))
        path.AddArc(arc, 180, 90)                 ' stânga-sus
        arc.X = bounds.Right - d
        path.AddArc(arc, 270, 90)                 ' dreapta-sus
        arc.Y = bounds.Bottom - d
        path.AddArc(arc, 0, 90)                   ' dreapta-jos
        arc.X = bounds.Left
        path.AddArc(arc, 90, 90)                  ' stânga-jos
        path.CloseFigure()
        Return path
    End Function

    ''' <summary>
    ''' The colour BEHIND a control with rounded corners: the first ancestor with an opaque BackColor, else the theme's surface. A
    ''' control with an opaque BackColor of its own (a white text box) must paint this in the corners outside its arc: the default
    ''' background pass fills the whole rectangle with the control's own colour, which shows as white corner squares on a grey page.
    ''' </summary>
    Public Function BackdropColor(k_ctrl As Control) As Color
        Dim k_child As Control = k_ctrl
        Dim k_parent As Control = k_ctrl.Parent
        Do While k_parent IsNot Nothing
            ' A container may paint more than a flat colour behind the child (a lit row of a popup).
            Dim k_provider As IBackdropProvider = TryCast(k_parent, IBackdropProvider)
            If k_provider IsNot Nothing Then
                Dim k_own As Color = k_provider.BackdropColorFor(k_child)
                If k_own.A = 255 Then Return k_own
            End If
            If k_parent.BackColor.A = 255 Then Return k_parent.BackColor
            k_child = k_parent
            k_parent = k_parent.Parent
        Loop
        Return ThemeManager.Current.Palette.SurfaceColor
    End Function

    ''' <summary>
    ''' Same as <see cref="RoundedRect"/> but on float bounds, so a frame can sit on HALF pixels: a pen of width t centred on a path at
    ''' integer coordinates straddles two pixel rows and, anti-aliased, paints both at ~50% (a washed, doubled outline, worst on the
    ''' rounded corners). <see cref="FrameBounds"/> gives the bounds that put the stroke exactly inside the control.
    ''' </summary>
    Public Function RoundedRectF(k_bounds As RectangleF, k_radius As Single) As GraphicsPath
        Dim k_path As New GraphicsPath()
        Dim k_d As Single = Math.Min(k_radius * 2.0F, Math.Min(k_bounds.Width, k_bounds.Height))
        If k_d <= 0.0F Then
            k_path.AddRectangle(k_bounds)
            Return k_path
        End If
        Dim k_arc As New RectangleF(k_bounds.Location, New SizeF(k_d, k_d))
        k_path.AddArc(k_arc, 180, 90)
        k_arc.X = k_bounds.Right - k_d
        k_path.AddArc(k_arc, 270, 90)
        k_arc.Y = k_bounds.Bottom - k_d
        k_path.AddArc(k_arc, 0, 90)
        k_arc.X = k_bounds.Left
        k_path.AddArc(k_arc, 90, 90)
        k_path.CloseFigure()
        Return k_path
    End Function

    ''' <summary>
    ''' The path bounds for a frame whose outline (<paramref name="k_thickness"/> px, centred on the path) must lie fully inside a
    ''' control of <paramref name="k_size"/>: inset by half the stroke on every side. 1px -> 0.5, so the line fills exactly one pixel.
    ''' </summary>
    Public Function FrameBounds(k_size As Size, k_thickness As Integer) As RectangleF
        Dim k_half As Single = Math.Max(0, k_thickness) / 2.0F
        Return New RectangleF(k_half, k_half, k_size.Width - 2.0F * k_half, k_size.Height - 2.0F * k_half)
    End Function

    ''' <summary>Amestec liniar între două culori: t=0 => a, t=1 => b (t clamp-at 0..1).</summary>
    Public Function Blend(a As Color, b As Color, t As Double) As Color
        Dim tt As Double = Math.Max(0.0, Math.Min(1.0, t))
        Dim r As Integer = CInt(CDbl(a.R) + (CDbl(b.R) - a.R) * tt)
        Dim g As Integer = CInt(CDbl(a.G) + (CDbl(b.G) - a.G) * tt)
        Dim bl As Integer = CInt(CDbl(a.B) + (CDbl(b.B) - a.B) * tt)
        Return Color.FromArgb(r, g, bl)
    End Function

    ''' <summary>Aceeași culoare, trasă spre alb cu o fracție (0..1).</summary>
    Public Function Lighten(c As Color, amount As Double) As Color
        Return Blend(c, Color.White, amount)
    End Function

    ''' <summary>Aceeași culoare, trasă spre negru cu o fracție (0..1).</summary>
    Public Function Darken(c As Color, amount As Double) As Color
        Return Blend(c, Color.Black, amount)
    End Function

    ''' <summary>
    ''' Umple o cale cu aspectul „modern": un gradient vertical fin în jurul culorii de bază, mai
    ''' deschis sus și mai închis jos. Culoarea de bază vine din PALETĂ (fundal de selecție, de
    ''' hover, …) — de aici, tot ce se pictează rămâne al schemei active: nu se introduce nicio
    ''' culoare nouă, doar două nuanțe derivate din una existentă. Merge la fel pe schemele deschise
    ''' și pe cele întunecate, fiindcă amândouă capetele se calculează din bază, nu din constante.
    '''
    ''' <paramref name="strength"/> e 0..100 (se limitează). **0 => umplere PLATĂ**, fără gradient
    ''' și fără alocare — exact ce se picta înainte de 0025-08, deci o schemă sau un control care
    ''' nu cere gradient arată bit cu bit ca înainte.
    '''
    ''' Cele două capete NU sunt simetrice: partea de jos se închide cu doar 3/4 din cât se deschide
    ''' partea de sus. Un gradient simetric arată a buton Windows XP; unul deschis-sus/abia-închis-jos
    ''' citește ca lumină căzând de sus, care e tot ce înseamnă „modern" aici.
    ''' </summary>
    Public Sub FillModern(g As Graphics, path As GraphicsPath, bounds As Rectangle,
                          baseColor As Color, strength As Integer)
        Dim s As Integer = Math.Max(0, Math.Min(100, strength))
        If s = 0 OrElse bounds.Width <= 0 OrElse bounds.Height <= 1 Then
            Using b As New SolidBrush(baseColor)
                g.FillPath(b, path)
            End Using
            Return
        End If
        ' 100 = ±32% față de bază: destul cât să se vadă pe un rând de 36 px, nu cât să pară lucios.
        Dim amount As Double = s / 100.0 * 0.32
        ' LinearGradientBrush pictează primul/ultimul RÂND cu culoarea capătului opus (artefact
        ' vechi de rotunjire). Se umflă zona pe verticală cu un pixel de fiecare parte, iar rândurile
        ' stricate cad în afara căii.
        Dim area As New Rectangle(bounds.X, bounds.Y - 1, Math.Max(1, bounds.Width), bounds.Height + 2)
        Using b As New LinearGradientBrush(area, Lighten(baseColor, amount),
                                           Darken(baseColor, amount * 0.75), LinearGradientMode.Vertical)
            g.FillPath(b, path)
        End Using
    End Sub

End Module
