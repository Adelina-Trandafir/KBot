Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain
Imports KBot.Theming

''' <summary>An item of a fixed list: the key the server knows and the words the operator reads.</summary>
Friend NotInheritable Class BurseAlegere
    Public ReadOnly Key As String
    Public ReadOnly Caption As String

    Public Sub New(k_key As String, k_caption As String)
        Key = k_key
        Caption = k_caption
    End Sub

    Public Overrides Function ToString() As String
        Return Caption
    End Function

    Public Shared Sub Fill(k_combo As KBotComboBox, k_choices As IEnumerable(Of BurseAlegere), Optional k_selected As String = Nothing)
        k_combo.CaptionSelector = Function(k_item) DirectCast(k_item, BurseAlegere).Caption
        k_combo.SelectedIndex = -1
        k_combo.Items.Clear()
        For Each k_choice In k_choices
            k_combo.Items.Add(k_choice)
        Next
        If k_selected IsNot Nothing Then [Select](k_combo, k_selected)
    End Sub

    Public Shared Sub [Select](k_combo As KBotComboBox, k_key As String)
        For k_index As Integer = 0 To k_combo.Items.Count - 1
            If DirectCast(k_combo.Items(k_index), BurseAlegere).Key <> k_key Then Continue For
            k_combo.SelectedIndex = k_index
            Return
        Next
    End Sub

    ''' <summary>The key of the chosen item; empty when nothing is chosen.</summary>
    Public Shared Function Selected(k_combo As KBotComboBox) As String
        Return If(TryCast(k_combo.SelectedItem, BurseAlegere)?.Key, "")
    End Function
End Class

''' <summary>What the windows of «Stat burse» share (slice BRS0-02). Only warnings and errors reach the operator.</summary>
Friend Module BurseStatUi
    Friend Const TitluStat As String = "Stat burse"
    Friend ReadOnly RoBurse As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")
    Friend ReadOnly AlfabeticBurse As StringComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ro-RO"), True)

    Private ReadOnly Romane As String() = {"P", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI", "XII", "XIII"}

    Friend Function ClasaEticheta(k_nivel As Integer?, k_litera As String) As String
        If Not k_nivel.HasValue OrElse k_nivel.Value < 0 OrElse k_nivel.Value >= Romane.Length Then Return ""
        Return (Romane(k_nivel.Value) & " " & If(k_litera, "")).Trim()
    End Function

    Friend Function ClasaEticheta(k_clasa As StatBurseClasa) As String
        Return If(k_clasa Is Nothing, "", ClasaEticheta(k_clasa.Nivel, k_clasa.Litera))
    End Function

    Friend Function TipEticheta(k_tip As String) As String
        Select Case k_tip
            Case StatBurseTip.Merit : Return "Merit"
            Case StatBurseTip.Social : Return "Socială"
            Case StatBurseTip.Tehnologica : Return "Tehnologică"
            Case StatBurseTip.Mame : Return "Mame minore"
            Case Else : Return ""
        End Select
    End Function

    Friend Function TipAlegeri() As List(Of BurseAlegere)
        Return New String() {StatBurseTip.Merit, StatBurseTip.Social, StatBurseTip.Tehnologica, StatBurseTip.Mame}.
            Select(Function(k_tip) New BurseAlegere(k_tip, TipEticheta(k_tip))).ToList()
    End Function

    Friend Function LunaEticheta(k_an As Integer, k_luna As Integer) As String
        Return RoBurse.TextInfo.ToTitleCase(New Date(k_an, k_luna, 1).ToString("MMMM yyyy", RoBurse))
    End Function

    Friend Function StareEticheta(k_stare As String) As String
        Select Case k_stare
            Case "L" : Return "în lucru"
            Case "C" : Return "calculat"
            Case "V" : Return "validat"
            Case Else : Return ""
        End Select
    End Function

    ''' <summary>The school year of a day: it starts on the first of September.</summary>
    Friend Function AnScolarAl(k_zi As Date) As Integer
        Return If(k_zi.Month >= 9, k_zi.Year, k_zi.Year - 1)
    End Function

    Friend Function DataText(k_zi As Date?) As String
        Return If(k_zi.HasValue, k_zi.Value.ToString("dd.MM.yyyy", RoBurse), "")
    End Function

    ''' <summary>A typed date (zz.ll.aaaa); empty = none. A wrong one is refused with the name of the field.</summary>
    Friend Function CitesteData(k_value As Object, k_label As String) As Date?
        Dim k_text = Convert.ToString(k_value, CultureInfo.CurrentCulture).Trim()
        If k_text.Length = 0 Then Return Nothing
        Dim k_date As Date
        If Not Date.TryParseExact(k_text, {"dd.MM.yyyy", "d.M.yyyy"}, CultureInfo.InvariantCulture, DateTimeStyles.None, k_date) Then
            Throw New ArgumentException($"{k_label}: scrieți data ca zz.ll.aaaa.")
        End If
        Return k_date
    End Function

    ''' <summary>A typed amount; empty = none. Romanian or invariant decimal separator.</summary>
    Friend Function CitesteSuma(k_value As Object, k_label As String) As Decimal?
        If TypeOf k_value Is Decimal Then Return CDec(k_value)
        Dim k_text = Convert.ToString(k_value, CultureInfo.CurrentCulture).Trim()
        If k_text.Length = 0 Then Return Nothing
        Dim k_number As Decimal
        If Not Decimal.TryParse(k_text, NumberStyles.AllowDecimalPoint, RoBurse, k_number) AndAlso
           Not Decimal.TryParse(k_text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, k_number) Then
            Throw New ArgumentException($"{k_label}: scrieți o sumă în lei.")
        End If
        Return k_number
    End Function

    Friend Function TextCelula(k_value As Object) As String
        Return Convert.ToString(k_value, CultureInfo.CurrentCulture).Trim()
    End Function

    Friend Sub AvertizeazaBurse(k_owner As Form, k_text As String)
        KBotMessage.Show(k_owner, k_text, TitluStat, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    ''' <summary>A refused value is a warning; a failure is an error, logged.</summary>
    Friend Sub ArataEroareaBurse(k_owner As Form, k_error As Exception, k_source As String)
        If TypeOf k_error Is ArgumentException Then
            AvertizeazaBurse(k_owner, k_error.Message)
            Return
        End If
        GlobalErrorLog.Write(k_source, k_error)
        Dim k_text = If(TypeOf k_error Is ApiException, k_error.Message, "Operația nu a putut fi efectuată prin KBOT.")
        KBotMessage.Show(k_owner, k_text, TitluStat, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>A question with a yes on the right and a no on the left.</summary>
    Friend Function Intreaba(k_owner As Form, k_text As String) As Boolean
        Return KBotMessage.Show(k_owner, k_text, TitluStat, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes
    End Function
End Module
