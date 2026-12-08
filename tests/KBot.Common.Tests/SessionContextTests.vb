Imports System
Imports Xunit
Imports KBot.Common
Imports KBot.Domain

Public Class SessionContextTests
    <Fact>
    Public Sub IsLoaded_FalsCandCFGol()
        Dim s As New SessionContext()
        Assert.False(s.IsLoaded)
    End Sub

    <Fact>
    Public Sub IsAuthenticated_FalsFaraToken()
        Dim s As New SessionContext()
        Assert.False(s.IsAuthenticated)
    End Sub

    Private Shared Function SampleDto() As SessionContextDto
        Return New SessionContextDto With {
            .DbName = "000_DEMO",
            .CF = "123456",
            .NumeUnitate = "DEMO",
            .Role = "Contabil"
        }
    End Function

    <Fact>
    Public Sub Populate_MapeazaIdentitateaSiMarcheazaAutentificat()
        Dim s As New SessionContext()
        s.Populate("000_DEMO_Contabil", "tok-opaque-123", SampleDto())

        Assert.Equal("000_DEMO_Contabil", s.OperatorName)
        Assert.Equal("tok-opaque-123", s.Token)
        Assert.Equal("000_DEMO", s.DbName)
        Assert.Equal("123456", s.CF)
        Assert.Equal("DEMO", s.NumeUnitate)
        Assert.Equal("Contabil", s.Role)
        ' The year and the subunit do not come from the login: they are runtime values (SelectSubunit).
        Assert.Equal(0, s.An)
        Assert.Equal(String.Empty, s.SectorSursa)
        Assert.Equal(String.Empty, s.CodProgram)
        Assert.True(s.IsAuthenticated)           ' derivat din Token
        Assert.True(s.IsLoaded)                  ' derivat din CF
    End Sub

    Private Shared Function SampleSubunit() As SubunitateInfo
        Return New SubunitateInfo With {.IdSubunitate = 7, .SursaSector = "02A", .CodProgram = "P01"}
    End Function

    <Fact>
    Public Sub SelectSubunit_SetsTheYearAndTakesSourceAndProgramFromTheSubunit()
        Dim s As New SessionContext()
        s.Populate("000_DEMO_Contabil", "tok-opaque-123", SampleDto())

        s.SelectSubunit(2026, SampleSubunit())

        Assert.Equal(2026, s.An)
        Assert.Equal("02A", s.SectorSursa)
        Assert.Equal("P01", s.CodProgram)
        Assert.False(s.ToateSursele)
    End Sub

    <Fact>
    Public Sub SelectSubunit_Nothing_IsAllAndLeavesNoSourceBehind()
        Dim s As New SessionContext()
        s.SelectSubunit(2026, SampleSubunit())

        s.SelectSubunit(2026, Nothing)

        Assert.True(s.ToateSursele)
        Assert.Equal(String.Empty, s.SectorSursa)
        Assert.Equal(String.Empty, s.CodProgram)
        Assert.Equal(SubunitChoice.AllKey, s.SourceFilter)
    End Sub

    <Fact>
    Public Sub Populate_TokenGol_Arunca()
        Dim s As New SessionContext()
        Assert.Throws(Of ArgumentException)(
            Sub() s.Populate("u", String.Empty, SampleDto()))
        Assert.Throws(Of ArgumentException)(
            Sub() s.Populate("u", Nothing, SampleDto()))
    End Sub

    <Fact>
    Public Sub Populate_CtxNothing_Arunca()
        Dim s As New SessionContext()
        Assert.Throws(Of ArgumentNullException)(
            Sub() s.Populate("u", "tok", Nothing))
    End Sub

    <Fact>
    Public Sub Clear_ReseteazaStareaSiCampurile()
        Dim s As New SessionContext()
        s.Populate("000_DEMO_Contabil", "tok-opaque-123", SampleDto())
        s.SelectSubunit(2026, SampleSubunit())

        s.Clear()

        Assert.False(s.IsAuthenticated)
        Assert.Equal(String.Empty, s.Token)
        Assert.Equal(String.Empty, s.Role)
        Assert.Equal(String.Empty, s.DbName)
        Assert.Equal(0, s.An)
        Assert.Equal(String.Empty, s.SectorSursa)
        Assert.Equal(String.Empty, s.CodProgram)
        Assert.Equal(String.Empty, s.CF)
        Assert.False(s.IsLoaded)
    End Sub
End Class
