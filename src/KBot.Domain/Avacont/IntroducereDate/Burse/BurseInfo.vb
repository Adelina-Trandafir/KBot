Option Strict On
Imports System.Collections.Generic

' Slice AV20-07: the scholarships as the server gives them (routes/avacont/introducere_date/burse/burse.py) and the rows of an Excel file as the server takes them.

''' <summary>A month of scholarships of the subunit (AV20-06: <c>GET /api/avacont/burse/context</c>).</summary>
Public NotInheritable Class BurseLuna
    Public Property IdLuna As Integer
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property Copii As Integer
    ''' <summary>How many of the rows have an evidence or a payment operation.</summary>
    Public Property Operati As Integer
    Public Property Total As Decimal
    ''' <summary>Slice AV20-12: the banks that have rows in the month.</summary>
    Public Property Banci As IReadOnlyList(Of BurseBanca) = New List(Of BurseBanca)()
End Class

''' <summary>A bank that has rows in a month.</summary>
Public NotInheritable Class BurseBanca
    Public Property IdBanca As Integer
    Public Property Banca As String = String.Empty
    Public Property IdPartener As Integer?
    ''' <summary>Slice AV20-12: the name of the partner associated with the bank; empty = none.</summary>
    Public Property Partener As String = String.Empty
    Public Property Conventie As Boolean
    Public Property Copii As Integer
    Public Property Operati As Integer
    Public Property Neoperati As Integer
    Public Property Total As Decimal
    Public Property TotalNeoperat As Decimal
End Class

''' <summary>A row of scholarships (a child, the holder of the account, the amount).</summary>
Public NotInheritable Class BurseBeneficiar
    Public Property IdBursa As Integer
    ''' <summary>Slice AV20-12: the month and the bank of the row (the page can show the rows of a whole month or year).</summary>
    Public Property IdLuna As Integer
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property IdBanca As Integer
    Public Property Banca As String = String.Empty
    Public Property NrCrt As Integer?
    Public Property Titular As String = String.Empty
    Public Property Copil As String = String.Empty
    Public Property Cnp As String = String.Empty
    Public Property Iban As String = String.Empty
    Public Property Suma As Decimal
    Public Property Explicatie As String = String.Empty
    Public Property Operat As Boolean
    ''' <summary>The lowest number of the orders of the row; Nothing = none.</summary>
    Public Property NrOp As Integer?
End Class

''' <summary>The beneficiaries of a bank and their totals.</summary>
Public NotInheritable Class BurseBeneficiari
    Public Property Randuri As IReadOnlyList(Of BurseBeneficiar) = New List(Of BurseBeneficiar)()
    Public Property Total As Decimal
    Public Property TotalNeoperat As Decimal
End Class

''' <summary>A row of the Excel file, as it was read: the text of every cell, never changed. The server checks and cleans it.</summary>
Public NotInheritable Class BurseImportRand
    ''' <summary>The row number in the Excel file (the first row is 1).</summary>
    Public Property Rand As Integer
    Public Property NrCrt As String = String.Empty
    Public Property Copil As String = String.Empty
    ''' <summary>The class column; only the list of «Stat burse» uses it (slice BRS0-02), it is not sent by the «Burse» import.</summary>
    Public Property Clasa As String = String.Empty
    Public Property Titular As String = String.Empty
    Public Property Cnp As String = String.Empty
    Public Property Iban As String = String.Empty
    Public Property Suma As String = String.Empty
    Public Property Explicatie As String = String.Empty
End Class

''' <summary>A sheet of the file = a bank, with the choices the operator made for it.</summary>
Public NotInheritable Class BurseImportFoaie
    Public Property Foaie As String = String.Empty
    ''' <summary>An existing bank; Nothing = the one named like the sheet, or a new one.</summary>
    Public Property IdBanca As Integer?
    Public Property Banca As String = String.Empty
    Public Property IdPartener As Integer?
    Public Property Conventie As Boolean
    Public Property Randuri As IReadOnlyList(Of BurseImportRand) = New List(Of BurseImportRand)()
End Class

Public NotInheritable Class BurseImportCerere
    Public Property IdSubunitate As Integer
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property Foi As IReadOnlyList(Of BurseImportFoaie) = New List(Of BurseImportFoaie)()
End Class

''' <summary>What an import added, per sheet.</summary>
Public NotInheritable Class BurseImportFoaieRezultat
    Public Property Foaie As String = String.Empty
    Public Property IdBanca As Integer
    Public Property Banca As String = String.Empty
    Public Property Noi As Integer
    ''' <summary>Rows that were already there (the same CNP, child, account, amount and explanation).</summary>
    Public Property Deja As Integer
    Public Property Zero As Integer
    Public Property TotalNoi As Decimal
End Class

Public NotInheritable Class BurseImportRezultat
    Public Property IdLuna As Integer
    Public Property LunaNoua As Boolean
    Public Property Foi As IReadOnlyList(Of BurseImportFoaieRezultat) = New List(Of BurseImportFoaieRezultat)()
    Public Property Noi As Integer
    Public Property Deja As Integer
    Public Property Zero As Integer
End Class

''' <summary>A row of the file the server refused (CNP, IBAN or amount).</summary>
Public NotInheritable Class BurseImportEroareRand
    Public Property Foaie As String = String.Empty
    Public Property Rand As Integer?
    Public Property Camp As String = String.Empty
    Public Property Valoare As String = String.Empty
    Public Property Motiv As String = String.Empty
End Class
