Public Class MoneyScore
    Friend CashMachineCount As Integer
    Friend CashMachinesAmounts(10) As Double
    Friend TargetAmount As Double
    Friend Gift As Integer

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

        Dim averageAmount As Double

        averageAmount = remaining / (10 - CashMachineCount)
        Avgerage.Text = CStr(averageAmount)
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
        BankedCurrentcy.Text = "$"
        Banked.Text = "0"
    End Sub

    Sub Victory()
        'turn banked to $100
        BankedCurrentcy.Text = "$"
        Banked.Text = "100"
    End Sub
End Class