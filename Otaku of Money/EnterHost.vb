Public Class EnterHost
    Private Sub EnterHost_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'close welcome
        Welcome.Close()

        'show Audience Screen
        GameViewingScreen.Show()
    End Sub

    Private Sub GameStart_Click(sender As Object, e As EventArgs) Handles GameStart.Click
        'open cash card selection
        CashCardSelection.Show()

        'hide logo
        GameViewingScreen.ShowLogo.Visible = False

        'hide the screen
        Hide()
    End Sub

    Private Sub EndShow_Click(sender As Object, e As EventArgs) Handles EndShow.Click
        'end the show
        End
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        'end the show
        End
    End Sub
End Class