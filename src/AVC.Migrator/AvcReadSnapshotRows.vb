Imports System.IO
Imports System.Text
Imports System.Text.Json.Serialization.Metadata

''' <summary>Stores the Access rows once per instance and keeps the references used by the steps and findings.</summary>
Friend NotInheritable Class AvcReadSnapshotRows

    Private Const BinaryValue As Byte = 32
    Private Const GuidValue As Byte = 33
    Private Const TimeSpanValue As Byte = 34

    Private ReadOnly _tables As New List(Of AvcSourceTable)()
    Private ReadOnly _tableIds As New Dictionary(Of AvcSourceTable, Integer)()
    Private ReadOnly _rows As New List(Of AvcSourceRow)()
    Private ReadOnly _rowIds As New Dictionary(Of AvcSourceRow, Integer)()

    Public Function TableId(p_table As AvcSourceTable) As Integer
        Dim id As Integer
        If Not _tableIds.TryGetValue(p_table, id) Then
            id = _tables.Count
            _tables.Add(p_table)
            _tableIds.Add(p_table, id)
        End If
        Return id
    End Function

    Public Function TableAt(p_id As Integer) As AvcSourceTable
        If p_id < 0 OrElse p_id >= _tables.Count Then Throw New InvalidDataException("Un tabel Access din fișier nu poate fi identificat.")
        Return _tables(p_id)
    End Function

    Public Sub ConfigureRowContract(p_info As JsonTypeInfo)
        p_info.Properties.Clear()
        Dim reference = p_info.CreateJsonPropertyInfo(GetType(Integer), "r")
        reference.IsRequired = True
        reference.[Get] = Function(p_row) RowId(DirectCast(p_row, AvcSourceRow))
        reference.[Set] = Sub(p_row, p_id) DirectCast(p_row, AvcSourceRow).RestoreReference(RowAt(DirectCast(p_id, Integer)))
        p_info.Properties.Add(reference)
    End Sub

    Private Function RowId(p_row As AvcSourceRow) As Integer
        Dim original = p_row.Original
        Dim id As Integer
        If Not _rowIds.TryGetValue(original, id) Then
            id = _rows.Count
            _rows.Add(original)
            _rowIds.Add(original, id)
            TableId(original.Table)
        End If
        Return id
    End Function

    Private Function RowAt(p_id As Integer) As AvcSourceRow
        If p_id < 0 OrElse p_id >= _rows.Count Then Throw New InvalidDataException("Un rând Access din fișier nu poate fi identificat.")
        Return _rows(p_id)
    End Function

    Public Sub Save(p_stream As Stream)
        Using writer As New BinaryWriter(p_stream, New UTF8Encoding(False, True))
            writer.Write(_tables.Count)
            For Each table In _tables
                writer.Write(table.IdUnitate)
                writer.Write(table.Name)
                writer.Write(table.Columns.Count)
                For Each column In table.Columns
                    writer.Write(column)
                Next
            Next
            writer.Write(_rows.Count)
            For Each row In _rows
                writer.Write(_tableIds(row.Table))
                For index = 0 To row.Table.Columns.Count - 1
                    WriteValue(writer, row.ValueAt(index))
                Next
            Next
        End Using
    End Sub

    Public Sub Load(p_stream As Stream)
        Using reader As New BinaryReader(p_stream, New UTF8Encoding(False, True))
            Dim tableCount = ReadCount(reader)
            For tableIndex = 0 To tableCount - 1
                Dim unitId = reader.ReadInt32()
                Dim tableName = reader.ReadString()
                Dim columnCount = ReadCount(reader)
                If columnCount < 1 OrElse columnCount > 255 Then Throw New InvalidDataException("Număr de coloane Access nevalid.")
                Dim columns(columnCount - 1) As String
                For columnIndex = 0 To columns.Length - 1
                    columns(columnIndex) = reader.ReadString()
                Next
                _tables.Add(New AvcSourceTable(unitId, tableName, columns))
            Next
            Dim rowCount = ReadCount(reader)
            For rowIndex = 0 To rowCount - 1
                Dim table = TableAt(reader.ReadInt32())
                Dim values(table.Columns.Count - 1) As Object
                For columnIndex = 0 To values.Length - 1
                    values(columnIndex) = ReadValue(reader)
                Next
                _rows.Add(New AvcSourceRow(table, values))
            Next
            If reader.BaseStream.ReadByte() <> -1 Then Throw New InvalidDataException("Secțiunea cu rânduri Access conține date suplimentare.")
        End Using
    End Sub

    Private Shared Function ReadCount(p_reader As BinaryReader) As Integer
        Dim count = p_reader.ReadInt32()
        If count < 0 Then Throw New InvalidDataException("Secțiunea cu rânduri Access conține un număr nevalid.")
        Return count
    End Function

    Private Shared Sub WriteValue(p_writer As BinaryWriter, p_value As Object)
        If p_value Is Nothing Then
            p_writer.Write(CByte(TypeCode.Empty))
            Return
        End If
        If TypeOf p_value Is Byte() Then
            Dim bytes = DirectCast(p_value, Byte())
            p_writer.Write(BinaryValue)
            p_writer.Write(bytes.Length)
            p_writer.Write(bytes)
            Return
        End If
        If TypeOf p_value Is Guid Then
            p_writer.Write(GuidValue)
            p_writer.Write(DirectCast(p_value, Guid).ToByteArray())
            Return
        End If
        If TypeOf p_value Is TimeSpan Then
            p_writer.Write(TimeSpanValue)
            p_writer.Write(DirectCast(p_value, TimeSpan).Ticks)
            Return
        End If

        Dim code = Type.GetTypeCode(p_value.GetType())
        p_writer.Write(CByte(code))
        Select Case code
            Case TypeCode.DBNull
                Return
            Case TypeCode.Boolean
                p_writer.Write(DirectCast(p_value, Boolean))
            Case TypeCode.Char
                p_writer.Write(CUShort(AscW(DirectCast(p_value, Char)) And &HFFFF))
            Case TypeCode.Byte
                p_writer.Write(DirectCast(p_value, Byte))
            Case TypeCode.SByte
                p_writer.Write(DirectCast(p_value, SByte))
            Case TypeCode.Int16
                p_writer.Write(DirectCast(p_value, Short))
            Case TypeCode.UInt16
                p_writer.Write(DirectCast(p_value, UShort))
            Case TypeCode.Int32
                p_writer.Write(DirectCast(p_value, Integer))
            Case TypeCode.UInt32
                p_writer.Write(DirectCast(p_value, UInteger))
            Case TypeCode.Int64
                p_writer.Write(DirectCast(p_value, Long))
            Case TypeCode.UInt64
                p_writer.Write(DirectCast(p_value, ULong))
            Case TypeCode.Single
                p_writer.Write(DirectCast(p_value, Single))
            Case TypeCode.Double
                p_writer.Write(DirectCast(p_value, Double))
            Case TypeCode.Decimal
                p_writer.Write(DirectCast(p_value, Decimal))
            Case TypeCode.DateTime
                p_writer.Write(DirectCast(p_value, DateTime).ToBinary())
            Case TypeCode.String
                p_writer.Write(DirectCast(p_value, String))
            Case Else
                Throw New InvalidDataException($"Tip de valoare Access nesuportat: {p_value.GetType().Name}.")
        End Select
    End Sub

    Private Shared Function ReadValue(p_reader As BinaryReader) As Object
        Select Case CInt(p_reader.ReadByte())
            Case CInt(TypeCode.Empty)
                Return Nothing
            Case CInt(TypeCode.DBNull)
                Return DBNull.Value
            Case CInt(TypeCode.Boolean)
                Return p_reader.ReadBoolean()
            Case CInt(TypeCode.Char)
                Return ChrW(p_reader.ReadUInt16())
            Case CInt(TypeCode.Byte)
                Return p_reader.ReadByte()
            Case CInt(TypeCode.SByte)
                Return p_reader.ReadSByte()
            Case CInt(TypeCode.Int16)
                Return p_reader.ReadInt16()
            Case CInt(TypeCode.UInt16)
                Return p_reader.ReadUInt16()
            Case CInt(TypeCode.Int32)
                Return p_reader.ReadInt32()
            Case CInt(TypeCode.UInt32)
                Return p_reader.ReadUInt32()
            Case CInt(TypeCode.Int64)
                Return p_reader.ReadInt64()
            Case CInt(TypeCode.UInt64)
                Return p_reader.ReadUInt64()
            Case CInt(TypeCode.Single)
                Return p_reader.ReadSingle()
            Case CInt(TypeCode.Double)
                Return p_reader.ReadDouble()
            Case CInt(TypeCode.Decimal)
                Return p_reader.ReadDecimal()
            Case CInt(TypeCode.DateTime)
                Return DateTime.FromBinary(p_reader.ReadInt64())
            Case CInt(TypeCode.String)
                Return p_reader.ReadString()
            Case BinaryValue
                Dim length = ReadCount(p_reader)
                Dim bytes = p_reader.ReadBytes(length)
                If bytes.Length <> length Then Throw New EndOfStreamException()
                Return bytes
            Case GuidValue
                Return New Guid(p_reader.ReadBytes(16))
            Case TimeSpanValue
                Return TimeSpan.FromTicks(p_reader.ReadInt64())
            Case Else
                Throw New InvalidDataException("Tip necunoscut în secțiunea cu rânduri Access.")
        End Select
    End Function
End Class
