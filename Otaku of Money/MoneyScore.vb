Public Class MoneyScore
    Friend CashMachineCount As Integer
    Friend CashMachinesAmounts(10) As Double
    Friend TargetAmount As Double
    Friend Gift As Integer
    Friend machineNumber As Integer = 1
    Dim correct As Integer

    Private Sub MoneyScore_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'transfer target amount from cash card selection
        TargetAmount = CashCardSelection.targetamount
        Target.Text = CStr(TargetAmount) + ",000"

        PercentValue.Text = "0"
        GameViewingScreen.PercentValue.Text = "0"

        'open up the cash Machines
        CashMachines.Show()

        'show Money score info on player view
        GameViewingScreen.Money1.Visible = True
        GameViewingScreen.Money2.Visible = True
        GameViewingScreen.Money3.Visible = True
        GameViewingScreen.Money4.Visible = True
        GameViewingScreen.Money5.Visible = True
        GameViewingScreen.Money6.Visible = True
        GameViewingScreen.Money7.Visible = True
        GameViewingScreen.Money8.Visible = True
        GameViewingScreen.Money9.Visible = True
        GameViewingScreen.Money10.Visible = True
        GameViewingScreen.TargetYen.Visible = True
        GameViewingScreen.Target.Visible = True
        GameViewingScreen.BankedCurrentcy.Visible = True
        GameViewingScreen.Banked.Visible = True
        GameViewingScreen.NeededYen.Visible = True
        GameViewingScreen.Needed.Visible = True
        GameViewingScreen.AverageYen.Visible = True
        GameViewingScreen.Avgerage.Visible = True

        Dim remaining As Double

        remaining = TargetAmount - CashMachinesAmounts.Sum()
        Needed.Text = CStr(remaining) + ",000"
        GameViewingScreen.Needed.Text = Needed.Text

        Dim averageAmount As Double

        averageAmount = remaining / (10 - CashMachineCount)
        Avgerage.Text = CStr(Math.Round(averageAmount * 1000, 0))
        GameViewingScreen.Avgerage.Text = Avgerage.Text

        'close Cash card selection
        CashCardSelection.Close()
    End Sub

    Friend Sub SelectionEnd()
        'transfer to banked
        Banked.Text = CStr(CashMachinesAmounts.Sum()) + ",000"
        GameViewingScreen.Banked.Text = Banked.Text

        'show Money score info on player view
        GameViewingScreen.Money1.Visible = True
        GameViewingScreen.Money2.Visible = True
        GameViewingScreen.Money3.Visible = True
        GameViewingScreen.Money4.Visible = True
        GameViewingScreen.Money5.Visible = True
        GameViewingScreen.Money6.Visible = True
        GameViewingScreen.Money7.Visible = True
        GameViewingScreen.Money8.Visible = True
        GameViewingScreen.Money9.Visible = True
        GameViewingScreen.Money10.Visible = True
        GameViewingScreen.TargetYen.Visible = True
        GameViewingScreen.Target.Visible = True
        GameViewingScreen.BankedCurrentcy.Visible = True
        GameViewingScreen.Banked.Visible = True
        GameViewingScreen.NeededYen.Visible = True
        GameViewingScreen.Needed.Visible = True
        GameViewingScreen.AverageYen.Visible = True
        GameViewingScreen.Avgerage.Visible = True

        'hide the Cash Machine
        GameViewingScreen.CashMachineYen.Visible = False
        GameViewingScreen.CashMachine.Visible = False

        'hide banked amount
        GameViewingScreen.BankedYen.Visible = False
        GameViewingScreen.CashMachineBanked.Visible = False

        'dim remaining
        Dim remaining As Double

        remaining = TargetAmount - CashMachinesAmounts.Sum()
        Needed.Text = CStr(remaining) + ",000"
        GameViewingScreen.Needed.Text = Needed.Text

        If remaining > 0 Then
            Dim averageAmount As Double

            averageAmount = remaining / (10 - CashMachineCount)
            Avgerage.Text = CStr(Math.Round(averageAmount * 1000, 0))
            GameViewingScreen.Avgerage.Text = Avgerage.Text

            If averageAmount > (remaining / (10 - machineNumber)) Then
                GameEnd()
            End If
        Else
            GameEnd()
        End If

        If machineNumber <> 3 And machineNumber <> 6 And machineNumber <> 9 Then
            machineNumber += 1
        Else
            CashMachines.questionResult(machineNumber)
        End If
    End Sub

    Friend Sub GameEnd()
        If CashMachinesAmounts.Sum() >= TargetAmount Then
            'perform win
            Victory()
        Else
            'game over
            GameOver()
        End If
    End Sub

    Friend Sub GameOver()
        AverageYen.Visible = False
        Avgerage.Visible = False
        GameViewingScreen.AverageYen.Visible = False
        GameViewingScreen.Avgerage.Visible = False

        Const currency As Integer = 1000
        Dim cash As Double

        Select Case PercentValue.Text
            Case "0" Or "10"
                cash = 0
            Case "25"
                cash = Math.Round(((CDbl(Banked.Text) / 10) / currency), 2)
            Case "50"
                cash = Math.Round(((CDbl(Banked.Text) / 4) / currency), 2)
        End Select

        'turn banked to value
        Prize.Text = CStr(cash)
        GameViewingScreen.Prize.Text = Prize.Text
    End Sub

    Sub Victory()
        AverageYen.Visible = False
        Avgerage.Visible = False
        GameViewingScreen.AverageYen.Visible = False
        GameViewingScreen.Avgerage.Visible = False

        Const currency As Integer = 1000
        Dim cash As Double

        cash = Math.Round((CDbl(Banked.Text) / currency), 2)

        'turn banked to 100%
        Prize.Text = CStr(cash)
        GameViewingScreen.Prize.Text = Prize.Text
    End Sub

    Private Sub EnterHostButton_Click(sender As Object, e As EventArgs) Handles EnterHostButton.Click
        'open EnterHost
        EnterHost.Show()

        'close the Money and Machine windows
        CashMachines.Close()
        Close()
    End Sub

    Private Sub Yes_Click(sender As Object, e As EventArgs) Handles Yes.Click
        Select Case correct
            Case 0
                'turn banked to 10%
                PercentValue.Text = "10"
                GameViewingScreen.PercentValue.Text = Prize.Text
            Case 1
                'turn banked to 25%
                PercentValue.Text = "25"
                GameViewingScreen.PercentValue.Text = Prize.Text
            Case 2
                'turn banked to 50%
                PercentValue.Text = "50"
                GameViewingScreen.PercentValue.Text = Prize.Text
        End Select

        'add one to correct
        correct += 1

        Const currency As Integer = 1000
        Dim cash As Double

        Select Case PercentValue.Text
            Case "10"
                cash = Math.Round(((CDbl(Banked.Text) / 10) / currency), 2)
            Case "25"
                cash = Math.Round(((CDbl(Banked.Text) / 4) / currency), 2)
            Case "50"
                cash = Math.Round(((CDbl(Banked.Text) / 2) / currency), 2)
        End Select

        'turn banked to value
        Prize.Text = CStr(cash)
        GameViewingScreen.Prize.Text = Prize.Text

        'show the play on and Walk away
        PlayOn.Visible = True
        WalkAway.Visible = True

        'hide the yes and no
        Yes.Visible = False
        No.Visible = False
    End Sub

    Private Sub No_Click(sender As Object, e As EventArgs) Handles No.Click
        If Prize.Text <> "0" Then
            'show the play on and walk away
            PlayOn.Visible = True
            WalkAway.Visible = True

            'hide the yes and no
            Yes.Visible = False
            No.Visible = False
        Else
            machineNumber += 1
            CashMachines.questionResult(machineNumber)
        End If
    End Sub

    Private Sub PlayOn_Click(sender As Object, e As EventArgs) Handles PlayOn.Click
        'hide the play on and walk away
        PlayOn.Visible = False
        WalkAway.Visible = False

        'show the yes and no
        Yes.Visible = True
        No.Visible = True

        machineNumber += 1
        CashMachines.questionResult(machineNumber)
    End Sub

    Private Sub WalkAway_Click(sender As Object, e As EventArgs) Handles WalkAway.Click
        'hide the play on and walk away
        PlayOn.Visible = False
        WalkAway.Visible = False
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        End
    End Sub
End Class