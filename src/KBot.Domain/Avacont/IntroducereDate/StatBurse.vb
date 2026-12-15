Option Strict On
Imports System.Collections.Generic

' Slice BRS0-02: the monthly scholarship statement. The property names are the ones of the server (camel case on the wire).

''' <summary>The four kinds of scholarship, as the server knows them.</summary>
Public NotInheritable Class StatBurseTip
    Public Const Merit As String = "ME"
    Public Const Social As String = "SO"
    Public Const Tehnologica As String = "TE"
    Public Const Mame As String = "MM"

    Private Sub New()
    End Sub
End Class

Public NotInheritable Class StatBurseSubunitate
    Public Property IdSubunitate As Integer
    Public Property Denumire As String = ""
End Class

Public NotInheritable Class StatBurseLuna
    Public Property IdStat As Integer
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property Revizie As Integer
    ''' <summary>L = in work, C = calculated, V = validated.</summary>
    Public Property Stare As String = ""
    Public Property ValidatDe As String = ""
    Public Property ValidatLa As Date?
    Public Property Randuri As Integer
    Public Property Total As Decimal
    Public Property Preluate As Integer
End Class

Public NotInheritable Class StatBurseClasa
    Public Property IdClasa As Integer?
    ''' <summary>0 = preparatory class.</summary>
    Public Property Nivel As Integer
    Public Property Litera As String = ""
    Public Property Sfarsit As Date?
    Public Property Rezultate As Date?
End Class

Public NotInheritable Class StatBurseBanca
    Public Property IdBanca As Integer
    Public Property Banca As String = ""
End Class

Public NotInheritable Class StatBurseVacanta
    Public Property IdVacanta As Integer?
    Public Property Denumire As String = ""
    Public Property Dela As Date?
    Public Property Panala As Date?
End Class

Public NotInheritable Class StatBurseContext
    Public Property AnScolar As Integer
    Public Property Luni As List(Of StatBurseLuna) = New List(Of StatBurseLuna)()
    Public Property Clase As List(Of StatBurseClasa) = New List(Of StatBurseClasa)()
    Public Property Banci As List(Of StatBurseBanca) = New List(Of StatBurseBanca)()
    Public Property Vacante As List(Of StatBurseVacanta) = New List(Of StatBurseVacanta)()
End Class

Public NotInheritable Class StatBurseDrept
    Public Property IdDrept As Integer?
    Public Property Tip As String = ""
    Public Property Criteriu As String = ""
    Public Property Dela As Date?
    Public Property Panala As Date?
    ''' <summary>Nothing = the base right (the national amount); a value = a supplement.</summary>
    Public Property Suma As Decimal?
    Public Property Sursa As String = ""
    Public Property ActNumar As String = ""
    Public Property ActData As Date?
    Public Property Motiv As String = ""
End Class

Public NotInheritable Class StatBurseElev
    Public Property IdElev As Integer?
    Public Property Nume As String = ""
    Public Property CnpElev As String = ""
    Public Property CnpTitular As String = ""
    Public Property NumeTitular As String = ""
    Public Property Iban As String = ""
    Public Property IdBanca As Integer?
    Public Property Banca As String = ""
    ''' <summary>Only sent: the name of a bank to be added.</summary>
    Public Property BancaNoua As String = ""
    ''' <summary>V = transfer, N = cash, empty = not set.</summary>
    Public Property Plata As String = ""
    Public Property IdClasa As Integer?
    ''' <summary>Only sent: the day the pupil moves to another class.</summary>
    Public Property ClaseDeLa As Date?
    Public Property FaraSocialaVara As Boolean?
    Public Property PrezentExamen As Boolean?
    Public Property Drepturi As List(Of StatBurseDrept) = New List(Of StatBurseDrept)()
End Class

Public NotInheritable Class StatBurseConditii
    Public Property IdElev As Integer
    Public Property FaraSocialaVara As Boolean?
    Public Property PrezentExamen As Boolean?
End Class

Public NotInheritable Class StatBurseAbsenta
    Public Property IdElev As Integer
    ''' <summary>Nothing = not confirmed.</summary>
    Public Property Nr As Integer?
    ''' <summary>S = suspended, R = restored, empty = no decision.</summary>
    Public Property Decizie As String = ""
    Public Property Act As String = ""
End Class

Public NotInheritable Class StatBurseValoare
    Public Property Cod As String = ""
    Public Property Valoare As Decimal
    Public Property Unitate As String = ""
    Public Property Act As String = ""
    Public Property Articol As String = ""
    Public Property Sursa As String = ""
End Class

''' <summary>One edition of the national values (slice BRS0-03).</summary>
Public NotInheritable Class StatBurseEditie
    Public Property IdEditie As Integer
    Public Property IdAnterioara As Integer?
    Public Property Dela As Date
    Public Property Panala As Date?
    Public Property DataAct As Date?
    Public Property Metoda As Integer
    Public Property Descriere As String = ""
    Public Property Publicat As Date?
    Public Property Valori As List(Of StatBurseValoare) = New List(Of StatBurseValoare)()
End Class

Public NotInheritable Class StatBurseValori
    Public Property An As Integer
    Public Property Luna As Integer
    ''' <summary>The edition of the month; Nothing = none (see Motiv).</summary>
    Public Property Aplicabila As Integer?
    Public Property Motiv As String = ""
    Public Property Editii As List(Of StatBurseEditie) = New List(Of StatBurseEditie)()
End Class

Public NotInheritable Class StatBursePozitie
    Public Property IdRand As Integer
    Public Property IdEditie As Integer?
    Public Property IdElev As Integer
    Public Property IdClasa As Integer?
    Public Property Nivel As Integer?
    Public Property Litera As String = ""
    Public Property Elev As String = ""
    Public Property Titular As String = ""
    Public Property Iban As String = ""
    Public Property Plata As String = ""
    Public Property Tip As String = ""
    Public Property Criteriu As String = ""
    Public Property Supliment As Boolean
    Public Property Cuantum As Decimal
    Public Property Nzl As Integer?
    Public Property Nzv As Integer?
    ''' <summary>Nothing = the position is blocked.</summary>
    Public Property Suma As Decimal?
    Public Property Motiv As String = ""
    Public Property Preluat As Boolean
End Class

Public NotInheritable Class StatBurseStat
    Public Property IdStat As Integer
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property Revizie As Integer
    Public Property Stare As String = ""
    Public Property Motiv As String = ""
    Public Property ValidatDe As String = ""
    Public Property ValidatLa As Date?
    ''' <summary>False = a newer revision of the month exists.</summary>
    Public Property Ultima As Boolean
    Public Property Randuri As List(Of StatBursePozitie) = New List(Of StatBursePozitie)()
End Class

' ── Import of the list ──────────────────────────────────────────────────────

Public NotInheritable Class StatBurseRandImport
    Public Property Rand As Integer
    Public Property Foaie As String = ""
    Public Property Copil As String = ""
    Public Property Clasa As String = ""
    Public Property Titular As String = ""
    Public Property Cnp As String = ""
    Public Property Iban As String = ""
    Public Property Tip As String = ""
    ''' <summary>The pupil the operator chose for this row; Nothing = a new one (or the exact match).</summary>
    Public Property IdElev As Integer?
End Class

Public NotInheritable Class StatBurseTipText
    Public Property Text As String = ""
    Public Property Tip As String = ""
    Public Property Criteriu As String = ""
End Class

Public NotInheritable Class StatBurseCandidat
    Public Property IdElev As Integer
    Public Property Nume As String = ""
End Class

Public NotInheritable Class StatBurseRandAnalizat
    Public Property Index As Integer
    ''' <summary>nou / existent / eroare.</summary>
    Public Property Stare As String = ""
    Public Property Motiv As String = ""
    Public Property IdElev As Integer?
    Public Property Candidati As List(Of StatBurseCandidat) = New List(Of StatBurseCandidat)()
    Public Property ClasaNecunoscuta As Boolean
End Class

Public NotInheritable Class StatBurseAnaliza
    Public Property Tipuri As List(Of StatBurseTipText) = New List(Of StatBurseTipText)()
    Public Property Randuri As List(Of StatBurseRandAnalizat) = New List(Of StatBurseRandAnalizat)()
End Class

Public NotInheritable Class StatBurseImportRezultat
    Public Property EleviNoi As Integer
    Public Property DrepturiNoi As Integer
    Public Property Randuri As Integer
End Class

' ── Takeover into «Burse» ───────────────────────────────────────────────────

Public NotInheritable Class StatBursePreluareRand
    Public Property IdRand As Integer
    Public Property An As Integer
    Public Property Luna As Integer
    Public Property Elev As String = ""
    Public Property Titular As String = ""
    Public Property Banca As String = ""
    Public Property Suma As Decimal
    Public Property Explicatie As String = ""
    ''' <summary>nou / legat / conflict / problema / numerar.</summary>
    Public Property Actiune As String = ""
    Public Property Motiv As String = ""
End Class

Public NotInheritable Class StatBursePreluare
    Public Property Randuri As List(Of StatBursePreluareRand) = New List(Of StatBursePreluareRand)()
    Public Property TotalVirament As Decimal
    Public Property TotalNumerar As Decimal
    Public Property DejaPreluate As Integer
End Class

Public NotInheritable Class StatBursePreluareRezultat
    Public Property Adaugate As Integer
    Public Property Legate As Integer
    Public Property Ramase As Integer
End Class
