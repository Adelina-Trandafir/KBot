Option Strict On
Imports System.Collections.Generic

' Slice 0093-01 -- the partners as they travel from an Access unit file (table Parteneri) to the K-BOT server
' (removed from the server in slice AV19-05). Plain data, no logic. The unit is never a column of the Access table: it is the file's.

''' <summary>A row of the Access table <c>Parteneri</c> (only the columns K-BOT keeps; the Access ids do not travel).</summary>
Public NotInheritable Class AccessPartner
    ''' <summary>Access <c>CodPartener</c>: the key of the partner inside its unit.</summary>
    Public Property CodPartener As String = String.Empty
    Public Property Denumire As String = String.Empty
    Public Property CodFiscal As String = String.Empty
    Public Property ContIban As String = String.Empty
    Public Property Banca As String = String.Empty
    Public Property Adresa As String = String.Empty
    Public Property Tip As String = String.Empty
    Public Property Ascuns As Boolean
End Class
