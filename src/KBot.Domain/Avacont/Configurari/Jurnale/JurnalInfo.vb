Option Strict On
Imports System.Collections.Generic

''' <summary>One accounting journal of the unit database (slice AV01-09, <c>TZ_Jurnale</c>): code (capitals) and name. It has no sector and source (slice AV04-01).</summary>
Public NotInheritable Class JurnalInfo
    ''' <summary>0 = a journal not saved yet.</summary>
    Public Property IdJurnal As Integer
    Public Property Cod As String = String.Empty
    Public Property Denumire As String = String.Empty
End Class

''' <summary>The journals of the unit database.</summary>
Public NotInheritable Class JurnaleCatalog
    Public Property Jurnale As IReadOnlyList(Of JurnalInfo) = New List(Of JurnalInfo)()
End Class
