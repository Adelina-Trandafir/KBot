Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports KBot.Common
Imports KBot.Domain
Imports KBot.Theming

''' <summary>
''' Slice AV03-04: the month, year and explanation of a new pay roll, with the rules of the Access form LA_STAT: the month with two characters, the year
''' with four, the explanation at most 8 letters or digits, written in capitals, «SALARII» when left empty.
''' AV03-06: a new pay roll also chooses its form here; the same box renames a saved pay roll (month, year, explanation), as LA_STAT does when opened
''' from Salarii2019: it asks before it closes, an explanation left as it was is kept whatever its length, an empty one becomes «Stat lunar».
''' </summary>
Public Class SalariiStatNouForm

    Private Const Titlu As String = "Salarii"
    Private Const ExplicatieImplicita As String = "SALARII"
    Private Const ExplicatieRedenumire As String = "Stat lunar"

    ' Set by PrepareRename: the explanation the pay roll has now.
    Private _renaming As Boolean
    Private _explicatieVeche As String = String.Empty

    ''' <summary>The chosen form (a new pay roll only).</summary>
    Public Property ClsfF As String = String.Empty

    ''' <summary>The chosen month (set when the box closes with OK).</summary>
    Public Property Luna As Integer

    ''' <summary>The chosen year.</summary>
    Public Property An As Integer

    ''' <summary>The explanation of the pay roll.</summary>
    Public Property Explicatie As String = String.Empty

    Public Sub New()
        InitializeComponent()
        cmbForma.CaptionSelector = Function(k_o) CaptionOfForm(k_o)
    End Sub

    ''' <summary>A new pay roll: the forms to choose from and the one to start on (the only one, when there is one).</summary>
    Public Sub PrepareNew(k_forms As IReadOnlyList(Of SalariiForma), k_chosen As String)
        ArgumentNullException.ThrowIfNull(k_forms)
        _renaming = False
        cmbForma.Items.Clear()
        cmbForma.SelectedIndex = -1
        For Each k_form As SalariiForma In k_forms
            cmbForma.Items.Add(CType(k_form, Object))
            If String.Equals(k_form.ClsfF, k_chosen, StringComparison.Ordinal) Then cmbForma.SelectedIndex = cmbForma.Items.Count - 1
        Next
        If cmbForma.SelectedIndex < 0 AndAlso cmbForma.Items.Count = 1 Then cmbForma.SelectedIndex = 0
        txtAn.Text = Date.Today.Year.ToString(CultureInfo.InvariantCulture)
    End Sub

    ''' <summary>A saved pay roll: its month, year and explanation. The form is not changed.</summary>
    Public Sub PrepareRename(k_header As SalariiAntet)
        ArgumentNullException.ThrowIfNull(k_header)
        _renaming = True
        _explicatieVeche = k_header.Explicatie
        txtLuna.Text = k_header.Luna.ToString("00", CultureInfo.InvariantCulture)
        txtAn.Text = k_header.An.ToString(CultureInfo.InvariantCulture)
        txtDetalii.Text = k_header.Explicatie
        Text = "Modifică denumire"
        capBar.Text = "Modifică denumire"
        btnAdauga.Text = "Acceptă"
        tips.SetToolTipText(txtDetalii, "Cel mult 8 litere sau cifre. Lăsată goală, devine «Stat lunar».")
    End Sub

    Private Shared Function CaptionOfForm(k_item As Object) As String
        Dim k_form As SalariiForma = TryCast(k_item, SalariiForma)
        If k_form Is Nothing Then Return Convert.ToString(k_item, CultureInfo.InvariantCulture)
        Return SalariiPage.FormCaption(k_form.ClsfF, k_form.Denumire)
    End Function

    ' UI boundary: the row of the form goes away when a pay roll is renamed.
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Try
            If Not _renaming Then Return
            Dim k_row As Integer = tlyCorp.GetRowHeights()(0)
            lblForma.Visible = False
            cmbForma.Visible = False
            tlyCorp.RowStyles(0).Height = 0
            Height -= k_row
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiStatNouForm.OnLoad", ex)
        End Try
    End Sub

    ' UI boundary (event handler): only a valid box closes with OK.
    Private Sub BtnAdauga_Click(sender As Object, e As EventArgs) Handles btnAdauga.Click
        Try
            Dim k_form As SalariiForma = TryCast(cmbForma.SelectedItem, SalariiForma)
            If Not _renaming AndAlso k_form Is Nothing Then
                Refuz("Alegeți forma.", cmbForma)
                Return
            End If
            Dim k_luna As Integer
            Dim k_an As Integer
            Dim k_monthText As String = txtLuna.Text.Trim()
            Dim k_yearText As String = txtAn.Text.Trim()
            If k_monthText.Length <> 2 OrElse Not Integer.TryParse(k_monthText, NumberStyles.None, CultureInfo.InvariantCulture, k_luna) Then
                Refuz("Luna nu a fost introdusă corect!" & vbCrLf & "FORMATUL CORECT: 01; 02; 03; etc.", txtLuna)
                Return
            End If
            If k_yearText.Length <> 4 OrElse Not Integer.TryParse(k_yearText, NumberStyles.None, CultureInfo.InvariantCulture, k_an) OrElse k_an < 1000 Then
                Refuz("Anul nu a fost introdus corect!" & vbCrLf & "FORMATUL CORECT: 2018; 2019; etc.", txtAn)
                Return
            End If
            Dim k_typed As String = txtDetalii.Text.Trim()
            Dim k_text As String = k_typed.ToUpper(CultureInfo.CurrentCulture)
            ' A renamed pay roll keeps an explanation the operator did not change.
            Dim k_unchanged As Boolean = _renaming AndAlso String.Equals(k_typed, _explicatieVeche.Trim(), StringComparison.OrdinalIgnoreCase)
            If Not k_unchanged AndAlso (k_text.Length > 8 OrElse k_text.Any(Function(k_c) Not Char.IsLetterOrDigit(k_c))) Then
                Refuz("Explicația poate avea cel mult 8 (opt) litere sau cifre, fără spații.", txtDetalii)
                Return
            End If
            If _renaming AndAlso KBotMessage.Show(Me, "Dorești redenumirea statului selectat?", Titlu,
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            ClsfF = If(k_form Is Nothing, String.Empty, k_form.ClsfF)
            Luna = k_luna
            An = k_an
            If k_unchanged AndAlso k_typed.Length > 0 Then
                Explicatie = k_typed
            ElseIf k_text.Length = 0 Then
                Explicatie = If(_renaming, ExplicatieRedenumire, ExplicatieImplicita)
            Else
                Explicatie = k_text
            End If
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiStatNouForm.BtnAdauga_Click", ex)
        End Try
    End Sub

    Private Sub Refuz(k_message As String, k_box As Control)
        KBotMessage.Show(Me, k_message, Titlu, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        k_box.Focus()
    End Sub

    ' UI boundary (event handler): capitals, except an explanation left as it was.
    Private Sub TxtDetalii_Leave(sender As Object, e As EventArgs) Handles txtDetalii.Leave
        Try
            If _renaming AndAlso String.Equals(txtDetalii.Text, _explicatieVeche, StringComparison.Ordinal) Then Return
            txtDetalii.Text = txtDetalii.Text.ToUpper(CultureInfo.CurrentCulture)
        Catch ex As Exception
            GlobalErrorLog.Write("SalariiStatNouForm.TxtDetalii_Leave", ex)
        End Try
    End Sub

End Class
