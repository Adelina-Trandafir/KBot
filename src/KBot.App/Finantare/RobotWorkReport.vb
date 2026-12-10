Option Strict On
Imports KBot.Forexe

''' <summary>
''' Slice AV25-02: how a long job that is NOT run by the FOREXE controller (the Finantare.Org robot has its own runner and browser) shows
''' what it is doing in the robot's progress bar. The shell decides where: the footer of the K-BOT shell (status text + progress bar) while the shell
''' is on screen, else the loading bar above the ribbon. <see cref="Show"/> may be called from any thread.
''' </summary>
Public NotInheritable Class RobotWorkReport

    ''' <summary>The text to show and the percent (0..100) of the bar; a negative percent keeps the bar where it is.</summary>
    Public ReadOnly Property Show As Action(Of String, Integer)

    ''' <summary>The work is over: the bar goes back to what it showed before.</summary>
    Public ReadOnly Property Finish As Action

    ''' <summary>
    ''' The journal of the FOREXE robot (the console of the shell and <c>Logs\Log_*.txt</c>): the Finantare.Org robot writes its steps there too, so
    ''' they are not lost in a hidden box. Nothing = no shell journal (the robot then keeps its own file).
    ''' </summary>
    Public ReadOnly Property Logger As RichTextBoxLogger

    Public Sub New(k_show As Action(Of String, Integer), k_finish As Action, Optional k_logger As RichTextBoxLogger = Nothing)
        ArgumentNullException.ThrowIfNull(k_show)
        ArgumentNullException.ThrowIfNull(k_finish)
        Show = k_show
        Finish = k_finish
        Logger = k_logger
    End Sub

End Class
