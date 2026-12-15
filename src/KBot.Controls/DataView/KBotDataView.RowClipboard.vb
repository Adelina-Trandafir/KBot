Option Strict On
Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.Json

Partial Class KBotDataView
    Private Const RowClipboardPrefix As String = "KBotDataView.Rows/1" & vbLf
    Private Const RowClipboardWithHeadersFormat As String = "KBotDataView.RowsWithHeaders/1"
    Private Shared ReadOnly ClipboardFieldSpecialChars As Char() = {ControlChars.Tab, ControlChars.Lf, ControlChars.Cr, """"c}
    Private _pastingRows As Boolean
    Private _rowsForPasteValidation As List(Of KBotDataRow)
    Private _allowRowAdd As Boolean
    Private _managedDraftRow As KBotDataRow

    ''' <summary>Păstrează un rând de adăugare al grilei. Ecranele cu rânduri proprii pot seta IsDraft pe acele rânduri.</summary>
    <Category("K-BOT: Body"), DefaultValue(False)>
    Public Property AllowRowAdd As Boolean
        Get
            Return _allowRowAdd
        End Get
        Set(p_value As Boolean)
            If _allowRowAdd = p_value Then Return
            _allowRowAdd = p_value
            RefreshManagedDraft()
        End Set
    End Property

    ''' <summary>Validarea unui rând complet, după aplicarea validărilor de celulă și înainte de inserarea lotului.</summary>
    Public Event RowValidating As EventHandler(Of KBotRowValidatingEventArgs)

    Friend ReadOnly Property HasRowsWithColumnSchema As Boolean
        Get
            Return RowCount > If(_managedDraftRow Is Nothing, 0, 1)
        End Get
    End Property

    Private Sub EnsureManagedDraft()
        If Not _allowRowAdd OrElse _readOnlyGrid OrElse _managedDraftRow IsNot Nothing Then Return
        _managedDraftRow = New KBotDataRow With {.IsDraft = True}
        _rows.Add(_managedDraftRow)
    End Sub

    Private Sub RefreshManagedDraft()
        If _allowRowAdd AndAlso Not _readOnlyGrid Then
            EnsureManagedDraft()
            RecomputeDerived()
            LayoutChanged()
        ElseIf _managedDraftRow IsNot Nothing Then
            Dim index As Integer = _rows.IndexOf(_managedDraftRow)
            _managedDraftRow = Nothing
            If index >= 0 Then RemoveRowAt(index)
        End If
    End Sub

    Private Function PromoteManagedDraft(p_row As KBotDataRow) As Boolean
        If Not ReferenceEquals(p_row, _managedDraftRow) Then Return False
        p_row.IsDraft = False
        _managedDraftRow = Nothing
        EnsureManagedDraft()
        Return True
    End Function

    Private Class RowClipboardCell
        Public Property ColumnType As KBotColumnType
        Public Property ValueType As KBotValueType
        Public Property HasValue As Boolean
        Public Property ScalarType As TypeCode
        Public Property ObjectKind As String
        Public Property Text As String

        Public Sub New()
        End Sub
    End Class

    Private Class PendingRowPaste
        Public ReadOnly Row As KBotDataRow
        Public ReadOnly Changes As New List(Of KBotCellValueEventArgs)

        Public Sub New(p_row As KBotDataRow)
            Row = p_row
        End Sub
    End Class

    Private Shared Function IsClipboardColumn(p_col As KBotDataColumn) As Boolean
        Return p_col.IncludeInRowClipboard AndAlso p_col.Visible <> KBotColumnVisibility.Hidden AndAlso
            p_col.Key <> CheckColumnKey AndAlso p_col.ColumnType <> KBotColumnType.Button AndAlso
            p_col.ColumnType <> KBotColumnType.ProgressBar
    End Function

    Private Shared Function EncodeClipboardCell(p_col As KBotDataColumn, p_row As KBotDataRow) As RowClipboardCell
        Dim result As New RowClipboardCell With {
            .ColumnType = p_col.ColumnType, .ValueType = p_col.ValueType, .HasValue = p_row.HasValue(p_col.Key)}
        Dim value As Object = p_row(p_col.Key)
        If value Is Nothing Then Return result
        Dim valueType As Type = value.GetType()
        result.ScalarType = If(valueType.IsEnum, TypeCode.Object, Type.GetTypeCode(valueType))
        Select Case result.ScalarType
            Case TypeCode.Object
                If TypeOf value Is Guid Then
                    result.ObjectKind = "Guid"
                    result.Text = DirectCast(value, Guid).ToString("D")
                ElseIf TypeOf value Is DateTimeOffset Then
                    result.ObjectKind = "DateTimeOffset"
                    result.Text = DirectCast(value, DateTimeOffset).ToString("O", CultureInfo.InvariantCulture)
                ElseIf TypeOf value Is TimeSpan Then
                    result.ObjectKind = "TimeSpan"
                    result.Text = DirectCast(value, TimeSpan).ToString("c", CultureInfo.InvariantCulture)
                ElseIf TypeOf value Is DateOnly Then
                    result.ObjectKind = "DateOnly"
                    result.Text = DirectCast(value, DateOnly).ToString("O", CultureInfo.InvariantCulture)
                ElseIf TypeOf value Is TimeOnly Then
                    result.ObjectKind = "TimeOnly"
                    result.Text = DirectCast(value, TimeOnly).ToString("O", CultureInfo.InvariantCulture)
                Else
                    result.Text = DefaultCellText(value, p_col)
                End If
            Case TypeCode.DBNull
                ' A stored DBNull is different from an absent value.
                Return result
            Case TypeCode.DateTime
                result.Text = DirectCast(value, DateTime).ToString("O", CultureInfo.InvariantCulture)
            Case Else
                result.Text = Convert.ToString(value, CultureInfo.InvariantCulture)
        End Select
        Return result
    End Function

    ''' <summary>Copiază în clipboard datele rândurilor selectate, cu cheile și tipurile coloanelor.</summary>
    Public Function CopySelectedRows() As Boolean
        Return CopySelectedRows(False)
    End Function

    Private Function CopySelectedRows(p_includeHeaders As Boolean) As Boolean
        If Not _showRowSelectors OrElse Not _selectable Then Return False
        Try
            Dim source As New List(Of Dictionary(Of String, RowClipboardCell))
            Dim columns As KBotDataColumn() = _columns.Where(AddressOf IsClipboardColumn).ToArray()
            If columns.Length = 0 Then Return False
            Dim textWithHeaders As StringBuilder = Nothing
            If p_includeHeaders Then
                textWithHeaders = New StringBuilder()
                textWithHeaders.AppendJoin(vbTab, columns.Select(Function(p_col) QuoteClipboardField(RowClipboardCaption(p_col))))
            End If
            For Each row As KBotDataRow In SelectedRows
                If row.IsDraft Then Continue For
                Dim cells As New Dictionary(Of String, RowClipboardCell)(StringComparer.Ordinal)
                For Each col As KBotDataColumn In columns
                    cells.Add(col.Key, EncodeClipboardCell(col, row))
                Next
                source.Add(cells)
                If textWithHeaders IsNot Nothing Then
                    textWithHeaders.Append(vbCrLf).AppendJoin(vbTab, columns.Select(
                        Function(p_col) QuoteClipboardField(DefaultCellText(row(p_col.Key), p_col))))
                End If
            Next
            If source.Count = 0 Then Return False
            Dim payload As String = JsonSerializer.Serialize(source)
            If textWithHeaders Is Nothing Then
                Clipboard.SetText(RowClipboardPrefix & payload, TextDataFormat.UnicodeText)
            Else
                Dim clipboardData As New DataObject()
                clipboardData.SetText(textWithHeaders.ToString(), TextDataFormat.UnicodeText)
                ' A line terminator delimits the JSON if clipboard memory includes trailing padding.
                Dim payloadStream As New MemoryStream(Encoding.UTF8.GetBytes(payload & vbLf), writable:=False)
                clipboardData.SetData(RowClipboardWithHeadersFormat, False, payloadStream)
                Clipboard.SetDataObject(clipboardData, True)
            End If
            Return True
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.CopySelectedRows", ex)
            ShowRowClipboardError("Copiere rânduri", ex.Message)
            Return False
        End Try
    End Function

    Private Shared Function QuoteClipboardField(p_text As String) As String
        If String.IsNullOrEmpty(p_text) Then Return String.Empty
        If p_text.IndexOfAny(ClipboardFieldSpecialChars) < 0 Then Return p_text
        Const quote As String = """"
        Return quote & p_text.Replace(quote, quote & quote) & quote
    End Function

    Private Shared Function GetRowClipboardPayload() As String
        Dim clipboardData As IDataObject = Clipboard.GetDataObject()
        If clipboardData Is Nothing Then Return Nothing
        Dim payloadStream = TryCast(clipboardData.GetData(RowClipboardWithHeadersFormat, False), MemoryStream)
        If payloadStream IsNot Nothing Then
            payloadStream.Position = 0
            Using reader As New StreamReader(payloadStream, leaveOpen:=True)
                Return reader.ReadLine()
            End Using
        End If
        Dim clipboardText = TryCast(clipboardData.GetData(DataFormats.UnicodeText, False), String)
        If clipboardText IsNot Nothing AndAlso clipboardText.StartsWith(RowClipboardPrefix, StringComparison.Ordinal) Then
            Return clipboardText.Substring(RowClipboardPrefix.Length)
        End If
        Return Nothing
    End Function

    Private Shared Function HasRowClipboardData() As Boolean
        Try
            Return GetRowClipboardPayload() IsNot Nothing
        Catch ex As Runtime.InteropServices.ExternalException
            Return False
        End Try
    End Function

    Private Function CanPasteOnCurrentRow() As Boolean
        Return _showRowSelectors AndAlso _selectable AndAlso Not _readOnlyGrid AndAlso Not _pastingRows AndAlso
            CurrentRow IsNot Nothing AndAlso CurrentRow.IsDraft AndAlso _selectedRows.Contains(CurrentRow) AndAlso
            IsRowEnabled(_currentRowIndex)
    End Function

    ''' <summary>Lipește rânduri dintr-un KBotDataView pe rândul de adăugare selectat.</summary>
    Public Function PasteSelectedRows() As Integer
        If Not CanPasteOnCurrentRow() Then Return 0
        _pastingRows = True
        Try
            Dim payload As String = GetRowClipboardPayload()
            If payload Is Nothing Then Return 0
            Dim source = JsonSerializer.Deserialize(Of List(Of Dictionary(Of String, RowClipboardCell)))(payload)
            If source Is Nothing OrElse source.Count = 0 Then Return 0
            Dim draft As KBotDataRow = CurrentRow
            Dim accepted As New List(Of PendingRowPaste)

            Dim sourceIndex As Integer = 0
            While sourceIndex < source.Count
                If _readOnlyGrid OrElse Not draft.IsDraft OrElse Not _rows.Contains(draft) Then Return 0
                Dim validationError As String = ValidateClipboardRows(draft, source, sourceIndex, accepted)
                If validationError IsNot Nothing AndAlso Not ConfirmContinueRowPaste(sourceIndex + 1, validationError) Then Return 0
                sourceIndex += 1
            End While
            If accepted.Count = 0 Then Return 0
            If IsDisposed OrElse _readOnlyGrid OrElse Not draft.IsDraft OrElse Not _rows.Contains(draft) Then Return 0
            ApplyPastedRows(draft, accepted)
            If ReferenceEquals(CurrentRow, draft) Then EnsureVisible(_currentRowIndex)
            Return accepted.Count
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.PasteSelectedRows", ex)
            ShowRowClipboardError("Lipire rânduri", ex.Message)
            Return 0
        Finally
            _pastingRows = False
        End Try
    End Function

    Private Function ValidateClipboardRows(p_draft As KBotDataRow, p_source As List(Of Dictionary(Of String, RowClipboardCell)),
                                           ByRef p_sourceIndex As Integer, p_accepted As List(Of PendingRowPaste)) As String
        Dim firstIndex As Integer = _rows.IndexOf(p_draft)
        ' Validators see candidates through Rows and the cell accessors. Rendering still uses the live model.
        _rowsForPasteValidation = New List(Of KBotDataRow)(_rows)
        Try
            _rowsForPasteValidation.InsertRange(firstIndex, p_accepted.Select(Function(p_pending) p_pending.Row))
            While p_sourceIndex < p_source.Count
                Dim rowIndex As Integer = firstIndex + p_accepted.Count
                Dim validationError As String = ValidateClipboardRow(p_draft, p_source(p_sourceIndex), rowIndex, p_accepted)
                If validationError IsNot Nothing Then Return validationError
                p_sourceIndex += 1
            End While
            Return Nothing
        Finally
            _rowsForPasteValidation = Nothing
        End Try
    End Function

    Private Function ValidateClipboardRow(p_draft As KBotDataRow, p_cells As Dictionary(Of String, RowClipboardCell),
                                          p_rowIndex As Integer,
                                          p_accepted As List(Of PendingRowPaste)) As String
        If p_cells Is Nothing Then Return "Rândul din clipboard nu conține date."
        Dim candidate As New KBotDataRow()
        For Each key As String In p_draft.StoredKeys()
            candidate(key) = p_draft(key)
        Next
        candidate.CaptureBaseline()
        Dim pending As New PendingRowPaste(candidate)
        Dim validatingColumn As KBotDataColumn = Nothing
        Dim matchedColumn As Boolean = False

        _rowsForPasteValidation.Insert(p_rowIndex, candidate)
        Try
            For Each col As KBotDataColumn In _columns
                If Not IsClipboardColumn(col) OrElse col.ReadOnly Then Continue For
                Dim cell As RowClipboardCell = Nothing
                Dim fromClipboard As Boolean = p_cells.TryGetValue(col.Key, cell)
                validatingColumn = col
                If Not IsCellEnabled(col.Key, p_rowIndex) OrElse IsCellReadOnly(col.Key, p_rowIndex) Then Continue For
                If fromClipboard AndAlso (cell Is Nothing OrElse cell.ColumnType <> col.ColumnType OrElse cell.ValueType <> col.ValueType) Then
                    Return ClipboardColumnError(col, "Tipul coloanei diferă de cel din clipboard.")
                End If
                matchedColumn = matchedColumn OrElse fromClipboard
                Dim hasSourceValue As Boolean = fromClipboard AndAlso cell.HasValue
                Dim oldValue As Object = candidate(col.Key)
                Dim proposed As Object = If(hasSourceValue, DecodeClipboardValue(col, p_rowIndex, cell), oldValue)
                Dim args As New KBotCellValidatingEventArgs(col.Key, p_rowIndex, proposed, True)
                RaiseEvent CellValidating(Me, args)
                If args.Cancel Then
                    Return ClipboardColumnError(col, If(String.IsNullOrWhiteSpace(args.ErrorMessage),
                        "Valoarea a fost respinsă de validarea celulei.", args.ErrorMessage))
                End If
                If Not hasSourceValue AndAlso Object.Equals(oldValue, args.ProposedValue) Then Continue For
                candidate(col.Key) = args.ProposedValue
                If col.ColumnType = KBotColumnType.OptionButton AndAlso ToBool(args.ProposedValue) Then ClearOptionSiblings(candidate, col)
                pending.Changes.Add(New KBotCellValueEventArgs(col.Key, p_rowIndex, oldValue, args.ProposedValue))
            Next
            validatingColumn = Nothing
            If Not matchedColumn Then Return "Grila nu are coloane editabile compatibile cu acest rând."
            Dim rowArgs As New KBotRowValidatingEventArgs(p_rowIndex, candidate)
            RaiseEvent RowValidating(Me, rowArgs)
            If rowArgs.Cancel Then
                Return If(String.IsNullOrWhiteSpace(rowArgs.ErrorMessage), "Rândul a fost respins de validare.", rowArgs.ErrorMessage)
            End If
        Catch ex As Exception
            GlobalErrorLog.Write("KBotDataView.ValidateClipboardRow", ex)
            Return If(validatingColumn Is Nothing, ex.Message, ClipboardColumnError(validatingColumn, ex.Message))
        End Try
        p_accepted.Add(pending)
        Return Nothing
    End Function

    Private Function DecodeClipboardValue(p_col As KBotDataColumn, p_rowIndex As Integer, p_cell As RowClipboardCell) As Object
        If p_cell.ScalarType = TypeCode.Empty Then Return Nothing
        Dim value As Object
        Select Case p_cell.ScalarType
            Case TypeCode.Object
                Select Case p_cell.ObjectKind
                    Case "Guid"
                        value = Guid.ParseExact(p_cell.Text, "D")
                    Case "DateTimeOffset"
                        value = DateTimeOffset.ParseExact(p_cell.Text, "O", CultureInfo.InvariantCulture)
                    Case "TimeSpan"
                        value = TimeSpan.ParseExact(p_cell.Text, "c", CultureInfo.InvariantCulture)
                    Case "DateOnly"
                        value = DateOnly.ParseExact(p_cell.Text, "O", CultureInfo.InvariantCulture)
                    Case "TimeOnly"
                        value = TimeOnly.ParseExact(p_cell.Text, "O", CultureInfo.InvariantCulture)
                    Case Else
                        value = p_cell.Text
                End Select
            Case TypeCode.DBNull
                Return DBNull.Value
            Case TypeCode.String
                value = p_cell.Text
            Case TypeCode.DateTime
                value = DateTime.ParseExact(p_cell.Text, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
            Case TypeCode.Boolean, TypeCode.Char, TypeCode.SByte, TypeCode.Byte,
                 TypeCode.Int16, TypeCode.UInt16, TypeCode.Int32, TypeCode.UInt32,
                 TypeCode.Int64, TypeCode.UInt64, TypeCode.Single, TypeCode.Double, TypeCode.Decimal
                value = Convert.ChangeType(p_cell.Text, p_cell.ScalarType, CultureInfo.InvariantCulture)
            Case Else
                Throw New FormatException("Tipul valorii din clipboard nu este acceptat.")
        End Select
        If p_col.ColumnType <> KBotColumnType.Combo Then Return value
        Dim args As New KBotComboItemsEventArgs(p_col.Key, p_rowIndex, p_col.ComboItems)
        RaiseEvent ComboItemsRequested(Me, args)
        ' Slice CC00-01: a classification column takes the text as the full code, the face text or the cell's own text of one classification of the list.
        Dim k_tree As ClasificatiiComboSettings = p_col.ClasificatiiSettings
        If k_tree IsNot Nothing Then
            Dim k_offered As IEnumerable(Of ClasificatiiComboItem) = If(args.Items IsNot Nothing AndAlso args.Items.Count > 0,
                args.Items.OfType(Of ClasificatiiComboItem)(), If(k_tree.Items, Enumerable.Empty(Of ClasificatiiComboItem)()))
            Dim k_hits As ClasificatiiComboItem() = k_offered.Where(
                Function(p_item) String.Equals(p_item.Clsf, p_cell.Text, StringComparison.OrdinalIgnoreCase) OrElse
                                 String.Equals(k_tree.FaceOf(p_item), p_cell.Text, StringComparison.CurrentCultureIgnoreCase) OrElse
                                 (k_tree.CellValue IsNot Nothing AndAlso String.Equals(Convert.ToString(k_tree.CellValue(p_item), CultureInfo.InvariantCulture),
                                                                                       p_cell.Text, StringComparison.OrdinalIgnoreCase))).Take(2).ToArray()
            If k_hits.Length = 1 Then Return If(k_tree.CellValue Is Nothing, CObj(k_hits(0)), k_tree.CellValue(k_hits(0)))
            If k_hits.Length > 1 Then Throw New FormatException("Valoarea corespunde mai multor opțiuni din listă.")
            If p_col.ComboSelectOnly OrElse p_col.ComboRequireExplicitSelection Then Throw New FormatException("Valoarea nu se află în lista de opțiuni.")
            Return value
        End If
        If args.Items IsNot Nothing Then
            For Each item As Object In args.Items
                If Object.Equals(item, value) Then Return item
            Next
            If TypeOf value Is String Then
                Dim matches = args.Items.Where(Function(p_item) String.Equals(DefaultCellText(p_item, p_col),
                    p_cell.Text, StringComparison.CurrentCultureIgnoreCase)).Take(2).ToArray()
                If matches.Length = 1 Then Return matches(0)
                If matches.Length > 1 Then Throw New FormatException("Valoarea corespunde mai multor opțiuni din listă.")
            End If
        End If
        If p_col.ComboSelectOnly OrElse p_col.ComboRequireExplicitSelection Then
            Throw New FormatException("Valoarea nu se află în lista de opțiuni.")
        End If
        Return value
    End Function

    Private Shared Function RowClipboardCaption(p_col As KBotDataColumn) As String
        Return If(String.IsNullOrWhiteSpace(p_col.HeaderText), p_col.Key, p_col.HeaderText)
    End Function

    Private Shared Function ClipboardColumnError(p_col As KBotDataColumn, p_message As String) As String
        Return $"Coloana «{RowClipboardCaption(p_col)}». {p_message}"
    End Function

    Private Sub ApplyPastedRows(p_draft As KBotDataRow, p_accepted As List(Of PendingRowPaste))
        Dim firstIndex As Integer = _rows.IndexOf(p_draft)
        Dim current As KBotDataRow = CurrentRow
        BeginUpdate()
        Try
            For Each pending As PendingRowPaste In p_accepted
                pending.Row.IsDirty = True
            Next
            _rows.InsertRange(firstIndex, p_accepted.Select(Function(p_pending) p_pending.Row))
            _currentRowIndex = If(current Is Nothing, -1, _rows.IndexOf(current))
            InvalidateView()
            For position As Integer = 0 To p_accepted.Count - 1
                Dim pending As PendingRowPaste = p_accepted(position)
                Dim index As Integer = firstIndex + position
                For Each change As KBotCellValueEventArgs In pending.Changes
                    If index >= _rows.Count OrElse Not ReferenceEquals(_rows(index), pending.Row) Then index = _rows.IndexOf(pending.Row)
                    If index < 0 Then Exit For
                    Try
                        RaiseEvent CellValueChanged(Me, New KBotCellValueEventArgs(change.ColumnKey, index,
                            change.OldValue, pending.Row(change.ColumnKey)))
                    Catch ex As Exception
                        GlobalErrorLog.Write("KBotDataView.ApplyPastedRows.CellValueChanged", ex)
                    End Try
                Next
            Next
        Finally
            EndUpdate()
        End Try
    End Sub

    Private Function ConfirmContinueRowPaste(p_position As Integer, p_message As String) As Boolean
        Dim answer As KBotMessageResult = KBotMessageBox.Show(Me, New KBotMessageSpec With {
            .Caption = "Lipire rânduri",
            .Text = $"Rândul {p_position} din clipboard. {p_message}" & vbCrLf & vbCrLf &
                    "Continui cu celelalte rânduri? Alege «Nu» pentru a anula întreaga lipire.",
            .Kind = KBotMsgKind.Warning, .Buttons = KBotMsgButtons.YesNo, .DefaultButton = 2})
        Return answer.Result = DialogResult.Yes
    End Function

    Private Sub ShowRowClipboardError(p_caption As String, p_message As String)
        KBotMessageBox.Show(Me, New KBotMessageSpec With {
            .Caption = p_caption, .Text = p_message, .Kind = KBotMsgKind.Error})
    End Sub
End Class
