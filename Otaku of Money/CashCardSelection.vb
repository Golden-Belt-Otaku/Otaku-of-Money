Public Class CashCardSelection
    Friend targetamount As Integer

    Private Sub Card1_Click(sender As Object, e As EventArgs) Handles Card1.Click
        'perform random of money amount
        Targetamountneeded()

        'hide card buttons
        Card1.Visible = False
        Card2.Visible = False
        Card3.Visible = False

        'hide select on viewing
        GameViewingScreen.Choice1.Visible = False
        GameViewingScreen.Choice2.Visible = False
        GameViewingScreen.Choice3.Visible = False

        'show the cash amount player
        CashAmountPlayer.Show()
        CashAmount.Show()

        'show cash machine button
        NextScreenButton.Visible = True
    End Sub

    Private Sub Card2_Click(sender As Object, e As EventArgs) Handles Card2.Click
        'perform random of money amount
        Targetamountneeded()

        'hide card buttons
        Card1.Visible = False
        Card2.Visible = False
        Card3.Visible = False

        'hide select on viewing
        GameViewingScreen.Choice1.Visible = False
        GameViewingScreen.Choice2.Visible = False
        GameViewingScreen.Choice3.Visible = False

        'show the cash amount player
        CashAmountPlayer.Show()
        CashAmount.Show()

        'show cash machine button
        NextScreenButton.Visible = True
    End Sub

    Private Sub Card3_Click(sender As Object, e As EventArgs) Handles Card3.Click
        'perform random of money amount
        Targetamountneeded()

        'hide card buttons
        Card1.Visible = False
        Card2.Visible = False
        Card3.Visible = False

        'hide select on viewing
        GameViewingScreen.Choice1.Visible = False
        GameViewingScreen.Choice2.Visible = False
        GameViewingScreen.Choice3.Visible = False

        'show the cash amount player
        CashAmountPlayer.Show()
        CashAmount.Show()

        'show cash machine button
        NextScreenButton.Visible = True
    End Sub

    Sub Targetamountneeded()
        Dim number As New Random

        targetamount = number.Next(50, 80)

        'set target on screen to display
        Target.Text = CStr(targetamount) + ",000"
        GameViewingScreen.Target.Text = Target.Text
    End Sub

    Private Sub NextScreenButton_Click(sender As Object, e As EventArgs) Handles NextScreenButton.Click
        'launch cash machine
        MoneyScore.Show()
    End Sub
End Class