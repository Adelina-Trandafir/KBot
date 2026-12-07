Option Strict On

''' <summary>
''' Slice 0131: one type of angajament (<c>AVACONT_COMUN.FX_TipAngajament</c>). An angajament without a type
''' (<c>FX_Angajamente.IdTip</c> NULL) is an ordinary one, per supplier, and has no entry in this list.
''' </summary>
Public NotInheritable Class TipAngajament
    Public Property IdTip As Integer
    Public Property Denumire As String = String.Empty

    ''' <summary>What the operator reads for an angajament with no type.</summary>
    Public Const FaraTip As String = "Furnizor"
End Class
