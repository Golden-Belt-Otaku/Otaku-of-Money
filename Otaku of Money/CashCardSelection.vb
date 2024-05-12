Public Class CashCardSelection
    Friend targetamount As Integer
    Dim CashMachinePattern As Integer
    Dim Box1, Box2, Box3 As Integer

    Private Sub CashCardSelection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim CashCards As New Random

        CashMachinePattern = CashCards.Next(1, 7)

        Select Case CashMachinePattern
            Case 1
                Box1 = 1
                Box2 = 2
                Box3 = 3
            Case 2
                Box1 = 2
                Box2 = 3
                Box3 = 1
            Case 3
                Box1 = 3
                Box2 = 1
                Box3 = 2
            Case 4
                Box1 = 1
                Box2 = 3
                Box3 = 2
            Case 5
                Box1 = 2
                Box2 = 1
                Box3 = 3
            Case 6
                Box1 = 3
                Box2 = 2
                Box3 = 1
        End Select
    End Sub

    Private Sub Card1_Click(sender As Object, e As EventArgs) Handles Card1.Click
        'perform random of money amount
        Select Case Box1
            Case 1
                Targetamountneeded1()
            Case 2
                Targetamountneeded2()
            Case 3
                Targetamountneeded3()
        End Select

        'hide card buttons
        Card1.Visible = False
        Card2.Visible = False
        Card3.Visible = False

        'hide select on viewing
        GameViewingScreen.Choice1.Visible = False
        GameViewingScreen.Choice2.Visible = False
        GameViewingScreen.Choice3.Visible = False

        'show cash machine button
        NextScreenButton.Visible = True
    End Sub

    Private Sub Card2_Click(sender As Object, e As EventArgs) Handles Card2.Click
        'perform random of money amount
        Select Case Box2
            Case 1
                Targetamountneeded1()
            Case 2
                Targetamountneeded2()
            Case 3
                Targetamountneeded3()
        End Select

        'hide card buttons
        Card1.Visible = False
        Card2.Visible = False
        Card3.Visible = False

        'hide select on viewing
        GameViewingScreen.Choice1.Visible = False
        GameViewingScreen.Choice2.Visible = False
        GameViewingScreen.Choice3.Visible = False

        'show cash machine button
        NextScreenButton.Visible = True
    End Sub

    Private Sub Card3_Click(sender As Object, e As EventArgs) Handles Card3.Click
        'perform random of money amount
        Select Case Box3
            Case 1
                Targetamountneeded1()
            Case 2
                Targetamountneeded2()
            Case 3
                Targetamountneeded3()
        End Select

        'hide card buttons
        Card1.Visible = False
        Card2.Visible = False
        Card3.Visible = False

        'hide select on viewing
        GameViewingScreen.Choice1.Visible = False
        GameViewingScreen.Choice2.Visible = False
        GameViewingScreen.Choice3.Visible = False

        'show cash machine button
        NextScreenButton.Visible = True
    End Sub

    Sub Targetamountneeded1()
        Dim number As New Random

        targetamount = number.Next(50, 64)

        'set target on screen to display
        Target.Text = CStr(targetamount) + ",000"
        GameViewingScreen.Target.Text = Target.Text
        GameViewingScreen.TargetYen.Visible = True
        GameViewingScreen.Target.Visible = True
    End Sub

    Sub Targetamountneeded2()
        Dim number As New Random

        targetamount = number.Next(50, 76)

        'set target on screen to display
        Target.Text = CStr(targetamount) + ",000"
        GameViewingScreen.Target.Text = Target.Text
        GameViewingScreen.TargetYen.Visible = True
        GameViewingScreen.Target.Visible = True
    End Sub

    Sub Targetamountneeded3()
        Dim number As New Random

        targetamount = number.Next(64, 76)

        'set target on screen to display
        Target.Text = CStr(targetamount) + ",000"
        GameViewingScreen.Target.Text = Target.Text
        GameViewingScreen.TargetYen.Visible = True
        GameViewingScreen.Target.Visible = True
    End Sub

    Private Sub NextScreenButton_Click(sender As Object, e As EventArgs) Handles NextScreenButton.Click
        'launch cash machine
        MoneyScore.Show()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        End
    End Sub
End Class