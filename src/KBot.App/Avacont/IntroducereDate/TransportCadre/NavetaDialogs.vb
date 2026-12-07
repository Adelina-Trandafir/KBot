Option Strict On
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading
Imports KBot.Api
Imports KBot.Common
Imports KBot.Controls
Imports KBot.Domain

Friend MustInherit Class NavetaDialog
    Inherits KBotModalForm

    Protected Shared ReadOnly Ro As CultureInfo = CultureInfo.GetCultureInfo("ro-RO")
    Protected Shared ReadOnly Alfabetic As StringComparer = StringComparer.Create(Ro, True)
    Private ReadOnly _fields As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .AutoScroll = True,
        .Padding = New Padding(12, 8, 12, 0)}
    Protected ReadOnly Confirm As New KBotButton With {.Width = 122, .Height = 28, .Text = "Aplică"}
    Protected ReadOnly StatusLine As New Label With {.Dock = DockStyle.Fill, .AutoEllipsis = True, .TextAlign = ContentAlignment.MiddleLeft}

    Protected Sub New(p_title As String, p_height As Integer)
        Text = p_title
        StartPosition = FormStartPosition.CenterParent
        ClientSize = New Size(680, p_height)
        MinimumSize = New Size(550, 210)
        ShowInTaskbar = False
        AutoScaleDimensions = New SizeF(96, 96)
        AutoScaleMode = AutoScaleMode.Dpi
        Dim caption As New KBotCaptionBar With {.Text = p_title, .Dock = DockStyle.Fill, .ShowMinimize = False,
            .ShowMaximize = False, .ShowTextScaleSlider = False}
        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        _fields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 217))
        _fields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Dim buttons As New FlowLayoutPanel With {.FlowDirection = FlowDirection.RightToLeft, .Dock = DockStyle.Fill}
        Dim cancel As New Button With {.Text = "Renunță", .Width = 100, .Height = 28, .DialogResult = DialogResult.Cancel}
        buttons.Controls.AddRange({cancel, Confirm})
        CancelButton = cancel
        root.Controls.Add(caption, 0, 0)
        root.Controls.Add(_fields, 0, 1)
        root.Controls.Add(StatusLine, 0, 2)
        root.Controls.Add(buttons, 0, 3)
        Controls.Add(root)
    End Sub

    Protected Sub AddField(p_label As String, p_control As Control)
        Dim index As Integer = _fields.RowCount
        _fields.RowCount += 1
        _fields.RowStyles.Add(New RowStyle(SizeType.Absolute, 33))
        Dim label As New Label With {.Text = p_label, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft,
            .AutoEllipsis = True}
        p_control.Dock = DockStyle.Fill
        _fields.Controls.Add(label, 0, index)
        _fields.Controls.Add(p_control, 1, index)
    End Sub

    Protected Shared Function TextField(p_maximum As Integer, Optional p_value As String = "") As KBotTextBox
        Return New KBotTextBox With {.MaxLength = p_maximum, .Text = p_value}
    End Function

    Protected Shared Function ComboField(Of p_T As Class)(p_caption As Func(Of p_T, String)) As KBotComboBox
        Return New KBotComboBox With {.Editable = False, .CaptionSelector = Function(p_item) p_caption(DirectCast(p_item, p_T))}
    End Function

    Protected Shared Function ReadInt(p_field As KBotTextBox, p_label As String, p_min As Integer, p_max As Integer) As Integer
        Dim value As Integer
        If Not Integer.TryParse(p_field.Text.Trim(), NumberStyles.None, Ro, value) OrElse value < p_min OrElse value > p_max Then
            Throw New ArgumentException($"{p_label} trebuie să fie între {p_min} și {p_max}.")
        End If
        Return value
    End Function

    Protected Shared Function ReadMoney(p_field As KBotTextBox, p_label As String) As Integer
        Dim value As Decimal
        Dim input = p_field.Text.Trim()
        If Not Decimal.TryParse(input, NumberStyles.AllowDecimalPoint, Ro, value) AndAlso
           Not Decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, value) Then
            Throw New ArgumentException($"Completați {p_label} în lei.")
        End If
        If value <= 0D OrElse value > 10000000D OrElse Decimal.Truncate(value * 100D) <> value * 100D Then
            Throw New ArgumentException($"{p_label} trebuie să fie pozitivă și să aibă cel mult două zecimale.")
        End If
        Return CInt(value * 100D)
    End Function

    Protected Shared Function Money(p_value As Integer) As String
        Return (p_value / 100D).ToString("0.00", Ro)
    End Function

    Protected Sub ShowFailure(p_error As Exception)
        If IsDisposed Then Return
        If Not (TypeOf p_error Is ArgumentException OrElse TypeOf p_error Is ApiException) Then
            GlobalErrorLog.Write(NameOf(NavetaDialog), p_error)
            StatusLine.Text = "Operația nu a putut fi efectuată prin KBOT."
        Else
            StatusLine.Text = p_error.Message
        End If
    End Sub

    Protected Sub AcceptResult()
        DialogResult = DialogResult.OK
        Close()
    End Sub
End Class

Friend NotInheritable Class NavetaApprovalDialog
    Inherits NavetaDialog

    Private ReadOnly _number As KBotTextBox = TextField(200)
    Public ReadOnly Property Approval As String
        Get
            Return _number.Text.Trim()
        End Get
    End Property

    Public Sub New()
        MyBase.New("Închide luna", 220)
        AddField("Hotărârea CA — număr și dată", _number)
        StatusLine.Text = "Închiderea fixează sumele și versiunile tarifelor din decont."
        Confirm.Text = "Închide luna"
        AddHandler Confirm.Click, AddressOf CloseMonth
    End Sub

    Private Sub CloseMonth(p_sender As Object, p_event As EventArgs)
        If Approval.Length = 0 Then
            StatusLine.Text = "Completați numărul și data hotărârii consiliului de administrație."
            Return
        End If
        AcceptResult()
    End Sub
End Class

Friend NotInheritable Class NavetaPresenceDialog
    Inherits NavetaDialog

    Private ReadOnly _api As ApiClient
    Private ReadOnly _gate As ReauthGate
    Private ReadOnly _sid As Integer
    Private ReadOnly _maxDays As Integer
    Private ReadOnly _used As HashSet(Of Integer)
    Private ReadOnly _search As KBotTextBox = TextField(120)
    Private ReadOnly _person As KBotComboBox = ComboField(Of NavetaPersoana)(Function(p_item) p_item.Nume)
    Private ReadOnly _working As KBotTextBox
    Private ReadOnly _active As KBotTextBox
    Private ReadOnly _leave As KBotTextBox
    Private ReadOnly _suspended As KBotTextBox
    Public Property Result As NavetaPrezenta

    Public Sub New(p_api As ApiClient, p_gate As ReauthGate, p_sid As Integer, p_month As Date,
                   p_existing As IEnumerable(Of NavetaPrezenta), p_person As NavetaPrezenta)
        MyBase.New("Pontaj lunar", 365)
        _api = p_api
        _gate = p_gate
        _sid = p_sid
        _maxDays = Date.DaysInMonth(p_month.Year, p_month.Month)
        _used = New HashSet(Of Integer)(p_existing.Select(Function(p_item) p_item.IdOm))
        AddField("Cadru didactic", _person)
        If p_person Is Nothing Then
            Dim button As New KBotButton With {.Text = "Caută în Persoane"}
            AddField("Nume pentru căutare", _search)
            AddField("", button)
            AddHandler button.Click, AddressOf SearchPerson
        Else
            _person.Items.Add(p_person)
            _person.SelectedIndex = 0
            _person.Enabled = False
        End If
        _working = TextField(2, If(p_person Is Nothing, "", p_person.ZileProgram.ToString(Ro)))
        _active = TextField(2, If(p_person Is Nothing, "", p_person.ZilePrezente.ToString(Ro)))
        _leave = TextField(2, If(p_person Is Nothing, "0", p_person.ZileConcediu.ToString(Ro)))
        _suspended = TextField(2, If(p_person Is Nothing, "0", p_person.ZileSuspendate.ToString(Ro)))
        AddField("Zile din programul lunii", _working)
        AddField("Zile de prezență la unitate", _active)
        AddField("Zile de concediu", _leave)
        AddField("Zile de suspendare", _suspended)
        AddHandler Confirm.Click, AddressOf ApplyPresence
    End Sub

    Private Async Sub SearchPerson(p_sender As Object, p_event As EventArgs)
        Dim button = DirectCast(p_sender, KBotButton)
        If _search.Text.Trim().Length = 0 Then Return
        button.Enabled = False
        Confirm.Enabled = False
        _person.Items.Clear()
        Try
            Dim results = Await _gate.RunAsync(Function() _api.GetNavetaPersoaneAsync(_sid, _search.Text.Trim(), CancellationToken.None))
            If IsDisposed Then Return
            _person.Items.AddRange(results.Where(Function(p_item) Not _used.Contains(p_item.IdOm)).OrderBy(Function(p_item) p_item.Nume, Alfabetic))
            If _person.Items.Count = 1 Then _person.SelectedIndex = 0
            StatusLine.Text = If(_person.Items.Count = 0, "Nu există persoane noi cu acest nume în nomenclator.", "Alegeți persoana din listă.")
        Catch ex As Exception
            ShowFailure(ex)
        Finally
            If Not IsDisposed Then
                button.Enabled = True
                Confirm.Enabled = True
            End If
        End Try
    End Sub

    Private Sub ApplyPresence(p_sender As Object, p_event As EventArgs)
        Try
            Dim person = TryCast(_person.SelectedItem, NavetaPersoana)
            If person Is Nothing Then Throw New ArgumentException("Alegeți cadrul didactic din nomenclatorul Persoane.")
            Dim working = ReadInt(_working, "Zilele din program", 1, _maxDays)
            Dim active = ReadInt(_active, "Zilele de prezență", 0, working)
            Dim leave = ReadInt(_leave, "Zilele de concediu", 0, working)
            Dim suspended = ReadInt(_suspended, "Zilele de suspendare", 0, working)
            If active + leave + suspended > working Then Throw New ArgumentException("Prezența, concediul și suspendarea depășesc zilele din program.")
            Result = New NavetaPrezenta With {.IdOm = person.IdOm, .Nume = person.Nume, .ZileProgram = working,
                .ZilePrezente = active, .ZileConcediu = leave, .ZileSuspendate = suspended}
            AcceptResult()
        Catch ex As Exception
            ShowFailure(ex)
        End Try
    End Sub
End Class
