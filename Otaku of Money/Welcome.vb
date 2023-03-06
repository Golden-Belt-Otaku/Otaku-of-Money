Public Class Welcome
    Private Sub OpeningScreen_Click(sender As Object, e As EventArgs) Handles OpeningScreen.Click
        'show cash machine
        CashMachine.ShowDialog()
    End Sub

    Private Sub LoadToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoadToolStripMenuItem.Click
        'show cash machine
        CashMachine.ShowDialog()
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
        CashMachinePlayer.cashmachinename = IO.File.ReadAllLines(CashMachine.FileName)

        'open the opening screen
        OpeningScreen.Show()

        'close the window
        Close()
    End Sub
End Class
