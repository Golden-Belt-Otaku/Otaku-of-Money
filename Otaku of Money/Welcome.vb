Public Class Welcome
    Private Sub OpeningScreen_Click(sender As Object, e As EventArgs) Handles OpeningScreen.Click
        'show cash machine
        CashMachine.ShowDialog()

        'open the enter host
        EnterHost.Show()

        'show Audience Screen
        GameViewingScreen.Show()
    End Sub

    Private Sub Audience_Click(sender As Object, e As EventArgs) Handles Audience.Click
        'show cash machine
        CashMachine.ShowDialog()

        'open cash card selection
        CashCardSelection.Show()
    End Sub

    Private Sub RegularGameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegularGameToolStripMenuItem.Click
        'show cash machine
        CashMachine.ShowDialog()

        'open the enter host
        EnterHost.Show()
    End Sub

    Private Sub AudienceGameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AudienceGameToolStripMenuItem.Click
        'show cash machine
        CashMachine.ShowDialog()

        'open cash card selection
        CashCardSelection.Show()

        'show Audience Screen
        GameViewingScreen.Show()
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        'end the program
        End
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        'end the program
        End
    End Sub

    Private Sub CashMachine_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles CashMachine.FileOk
        'open the file
        CashMachine.OpenFile()

        'read the Cash Machine File Name
        CashMachines.cashmachinename = IO.File.ReadAllLines(CashMachine.FileName)

        'open cash machine amount 1
        Money.ShowDialog()
    End Sub

    Private Sub Money_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Money.FileOk
        'open the file
        Money.OpenFile()

        'read the amounts of the file name
        CashMachines.cashmachineamounts = IO.File.ReadAllLines(Money.FileName)
    End Sub
End Class
