Public Class MoneyScore
    Friend CashMachineCount As Integer
    Friend CashMachinesAmounts(10) As Double
    Friend TargetAmount As Double
    Friend Gift As Integer
    Dim correct As Integer

    Private Sub MoneyScore_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer target amount from cash card selection
        TargetAmount = CashCardSelection.targetamount
        Target.Text = CStr(TargetAmount) + ",000"

        'open up the cash Machines
        CashMachinePlayer.Show()
        CashMachines.show()

        'close Cash card selection
        CashCardSelection.Close()
    End Sub

    Friend Sub SelectionEnd()
        'transfer to banked
        Banked.Text = CStr(CashMachinesAmounts.Sum()) + ",000"

        'dim remaining
        Dim remaining As Double

        remaining = TargetAmount - CashMachinesAmounts.Sum()
        Needed.Text = CStr(remaining) + ",000"

        If remaining > 0 Then
            Dim averageAmount As Double

            averageAmount = remaining / (10 - CashMachineCount)
            Avgerage.Text = CStr(averageAmount)

            If averageAmount > remaining Then
                GameEnd()
            End If
        Else
            GameEnd()
        End If
    End Sub

    Friend Sub GameEnd()
        If CashMachinesAmounts.Sum() >= TargetAmount Then
            'perform win
            Victory()
        Else
            'game over
            GameOverZero()
        End If
    End Sub

    Friend Sub GameOverZero()
        'turn banked to zero
        Prize.Text = "0"
        GameViewingScreen.Prize.Text = Prize.Text
    End Sub

    Sub Victory()
        'turn banked to $100
        Prize.Text = "100"
        GameViewingScreen.Prize.Text = Prize.Text
    End Sub

    Private Sub EnterHostButton_Click(sender As Object, e As EventArgs) Handles EnterHostButton.Click
        'open EnterHost
        EnterHost.Show()

        'close the Money and Machine windows
        CashMachinePlayer.Close()
        CashMachines.Close()
        Close()
    End Sub

    Private Sub Yes_Click(sender As Object, e As EventArgs) Handles Yes.Click
        Select Case correct
            Case 0
                'turn banked to $10
                Prize.Text = "10"
                GameViewingScreen.Prize.Text = Prize.Text
            Case 1
                'turn banked to $25
                Prize.Text = "25"
                GameViewingScreen.Prize.Text = Prize.Text
            Case 2
                'turn banked to $50
                Prize.Text = "50"
                GameViewingScreen.Prize.Text = Prize.Text
        End Select

        'add one to correct
        correct += 1

        'show the play on and Walk away
        PlayOn.Visible = True
        WalkAway.Visible = True

        'hide the yes and no
        Yes.Visible = False
        No.Visible = False
    End Sub

    Private Sub No_Click(sender As Object, e As EventArgs) Handles No.Click
        'show the play on and walk away
        PlayOn.Visible = True
        WalkAway.Visible = True

        'hide the yes and no
        Yes.Visible = False
        No.Visible = False
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'hide the play on and walk away
        PlayOn.Visible = False
        WalkAway.Visible = False

        'show the yes and no
        Yes.Visible = True
        No.Visible = True
    End Sub

    Private Sub WalkAway_Click(sender As Object, e As EventArgs) Handles WalkAway.Click
        'closed the cash machines
        CashMachinePlayer.Close()
        CashMachines.Close()

        'hide the play on and walk away
        PlayOn.Visible = False
        WalkAway.Visible = False
    End Sub
End Class