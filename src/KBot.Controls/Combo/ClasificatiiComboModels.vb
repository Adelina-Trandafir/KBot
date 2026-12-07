Option Strict On

''' <summary>What the face of <see cref="ClasificatiiCombo"/> shows for the chosen classification (slice CC00-01).</summary>
Public Enum ClasificatiiDisplayMode
    ''' <summary>Only the full code, "65.02.04.02.10.01.01".</summary>
    CodeOnly = 0
    ''' <summary>The full code and the name, "65.02.04.02.10.01.01 - Name".</summary>
    CodeAndName = 1
    ''' <summary>Only the name (the code when the classification has no name).</summary>
    NameOnly = 2
End Enum

''' <summary>
''' A level of the classification tree (slice CC00-01), top down: capitol, subcapitol, titlu (the first two digits of the articol), articol; the
''' alineat is the classification itself (the leaf). Used by <see cref="ClasificatiiCombo.StartCollapsedAt"/>.
''' </summary>
Public Enum ClasificatiiLevel
    ''' <summary>Nothing is folded: every level is open.</summary>
    None = 0
    ''' <summary>The capitols are folded: the list shows only them.</summary>
    Capitol = 1
    ''' <summary>The capitols are open, the subcapitols folded.</summary>
    Subcapitol = 2
    ''' <summary>Capitols and subcapitols are open, the titles folded.</summary>
    Titlu = 3
    ''' <summary>Everything is open down to the articles, which are folded (the classifications are hidden).</summary>
    Articol = 4
End Enum

''' <summary>
''' One classification for <see cref="ClasificatiiCombo"/> (slice CC00-01): the leaf of the tree, with the codes of the levels above it.
''' A plain model: the control knows nothing of the domain classes; the host fills it from them.
''' </summary>
Public NotInheritable Class ClasificatiiComboItem
    ''' <summary>The database id of the classification.</summary>
    Public Property IdClsf As Integer
    ''' <summary>The full code, "65.02.04.02.10.01.01".</summary>
    Public Property Clsf As String = String.Empty
    ''' <summary>The name of the classification.</summary>
    Public Property Denumire As String = String.Empty
    ''' <summary>"65.02".</summary>
    Public Property Capitol As String = String.Empty
    ''' <summary>"04.02".</summary>
    Public Property Subcapitol As String = String.Empty
    ''' <summary>"10.01".</summary>
    Public Property Articol As String = String.Empty
    ''' <summary>"01".</summary>
    Public Property Alineat As String = String.Empty
    ''' <summary>Sector-source, "02A". A capitol is listed once per source.</summary>
    Public Property Ss As String = String.Empty
    ''' <summary>The host's own object for this classification, handed back untouched.</summary>
    Public Property Tag As Object
    ''' <summary>The list also shows this classification in a group of its own at the top (the combo's PreferredCaption), e.g. those a supplier is set up with.</summary>
    Public Property Preferred As Boolean

    Private _isNone As Boolean

    ''' <summary>True for the «no classification» row (<see cref="CreateNone"/>): a choice that means "none", not an empty box.</summary>
    Public ReadOnly Property IsNone As Boolean
        Get
            Return _isNone
        End Get
    End Property

    ''' <summary>The «no classification» row: <paramref name="k_text"/> is what it shows. It is listed first, plain, never found by typing, and chosen like any row.</summary>
    Public Shared Function CreateNone(k_text As String, Optional k_tag As Object = Nothing) As ClasificatiiComboItem
        Return New ClasificatiiComboItem With {._isNone = True, .Denumire = If(k_text, String.Empty), .Tag = k_tag}
    End Function

    ''' <summary>
    ''' A classification from its full code, "65.02.04.02.10.01.01" (capitol 65.02, subcapitol 04.02, articol 10.01, alineat 01): the level codes are cut
    ''' from it. A code of another shape THROWS (a wrong tree is worse than none).
    ''' </summary>
    Public Shared Function FromCode(k_idClsf As Integer, k_clsf As String, k_denumire As String, k_ss As String, Optional k_tag As Object = Nothing) As ClasificatiiComboItem
        Dim k_parts As String() = If(k_clsf, String.Empty).Trim().Split("."c)
        If k_parts.Length <> 7 Then
            Throw New ArgumentException($"The classification code '{k_clsf}' does not have the shape 00.00.00.00.00.00.00.", NameOf(k_clsf))
        End If
        Return New ClasificatiiComboItem With {
            .IdClsf = k_idClsf,
            .Clsf = String.Join(".", k_parts),
            .Denumire = If(k_denumire, String.Empty),
            .Capitol = k_parts(0) & "." & k_parts(1),
            .Subcapitol = k_parts(2) & "." & k_parts(3),
            .Articol = k_parts(4) & "." & k_parts(5),
            .Alineat = k_parts(6),
            .Ss = If(k_ss, String.Empty),
            .Tag = k_tag}
    End Function

    Public Overrides Function ToString() As String
        If _isNone Then Return Denumire
        Return If(String.IsNullOrEmpty(Denumire), Clsf, Clsf & " - " & Denumire)
    End Function

    ''' <summary>Two items are the same classification when id, code and source are the same (a grid cell may hold a copy of the item the list offers).</summary>
    Public Overrides Function Equals(k_other As Object) As Boolean
        Dim k_item As ClasificatiiComboItem = TryCast(k_other, ClasificatiiComboItem)
        If k_item Is Nothing Then Return False
        Return _isNone = k_item._isNone AndAlso IdClsf = k_item.IdClsf AndAlso String.Equals(Clsf, k_item.Clsf, StringComparison.Ordinal) AndAlso String.Equals(Ss, k_item.Ss, StringComparison.Ordinal)
    End Function

    Public Overrides Function GetHashCode() As Integer
        Return HashCode.Combine(_isNone, IdClsf, Clsf, Ss)
    End Function
End Class

''' <summary>The names of the upper levels of the tree, which are not part of the classification rows (slice CC00-01). A missing name leaves the code alone.</summary>
Public NotInheritable Class ClasificatiiComboNames
    ''' <summary>Chapter names by the first two digits of the capitol: "65" -> name.</summary>
    Public Property Capitol As New Dictionary(Of String, String)(StringComparer.Ordinal)
    ''' <summary>Sub-chapter names by the first two digits of the capitol plus the subcapitol without the dot: "650402" -> name.</summary>
    Public Property Subcapitol As New Dictionary(Of String, String)(StringComparer.Ordinal)
    ''' <summary>Title names by the first two digits of the articol: "10" -> name.</summary>
    Public Property Titlu As New Dictionary(Of String, String)(StringComparer.Ordinal)
    ''' <summary>Article names by articol: "10.01" -> name.</summary>
    Public Property Articol As New Dictionary(Of String, String)(StringComparer.Ordinal)
    ''' <summary>Sector-source names: "02A" -> name.</summary>
    Public Property Ss As New Dictionary(Of String, String)(StringComparer.Ordinal)
End Class
