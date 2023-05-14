Public Class SeventeenThousand
    Friend BankedAmount As Integer
    Dim MoneyAmount As Integer
    Const TopMoneyAmount As Integer = 17
    Dim clock As Integer
    Dim count As Integer = 1

    Private Sub SeventeenThousand_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'add one to cash machine count
        MoneyScore.CashMachineCount += 1

        'hide Money score info on player view
        GameViewingScreen.Money1.Visible = False
        GameViewingScreen.Money2.Visible = False
        GameViewingScreen.Money3.Visible = False
        GameViewingScreen.Money4.Visible = False
        GameViewingScreen.Money5.Visible = False
        GameViewingScreen.Money6.Visible = False
        GameViewingScreen.Money7.Visible = False
        GameViewingScreen.Money8.Visible = False
        GameViewingScreen.Money9.Visible = False
        GameViewingScreen.Money10.Visible = False
        GameViewingScreen.TargetYen.Visible = False
        GameViewingScreen.Target.Visible = False
        GameViewingScreen.BankedCurrentcy.Visible = False
        GameViewingScreen.Banked.Visible = False
        GameViewingScreen.NeededYen.Visible = False
        GameViewingScreen.Needed.Visible = False
        GameViewingScreen.AverageYen.Visible = False
        GameViewingScreen.Avgerage.Visible = False

        'show the Cash Machine
        GameViewingScreen.CashMachineYen.Visible = True
        GameViewingScreen.CashMachine.Visible = True
        GameViewingScreen.CashMachine.Text = "0"
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        Select Case count
            Case 1
                'start the MoneyClock
                MoneyClock.Start()

                'switch MasterButton to stop
                MasterButton.Text = "STOP!!!!"
            Case 2
                'stop the MoneyClock
                MoneyClock.Stop()

                'transfer money amount to Banked Amount
                BankedAmount = MoneyAmount

                Banked.Text = CashMachine.Text
                GameViewingScreen.CashMachineBanked.Text = Banked.Text

                'show banked amount
                BankedYen.Visible = True
                Banked.Visible = True
                GameViewingScreen.BankedYen.Visible = True
                GameViewingScreen.CashMachineBanked.Visible = True

                'transfer Banked Amount to Game Board
                Select Case MoneyScore.CashMachineCount
                    Case 1
                        MoneyScore.CashMachinesAmounts(0) = BankedAmount

                        MoneyScore.Money1.Text = Banked.Text
                        GameViewingScreen.Money1.Text = Banked.Text
                    Case 2
                        MoneyScore.CashMachinesAmounts(1) = BankedAmount

                        MoneyScore.Money2.Text = Banked.Text
                        GameViewingScreen.Money2.Text = Banked.Text
                    Case 3
                        MoneyScore.CashMachinesAmounts(2) = BankedAmount

                        MoneyScore.Money3.Text = Banked.Text
                        GameViewingScreen.Money3.Text = Banked.Text
                    Case 4
                        MoneyScore.CashMachinesAmounts(3) = BankedAmount

                        MoneyScore.Money4.Text = Banked.Text
                        GameViewingScreen.Money4.Text = Banked.Text
                    Case 5
                        MoneyScore.CashMachinesAmounts(4) = BankedAmount

                        MoneyScore.Money5.Text = Banked.Text
                        GameViewingScreen.Money5.Text = Banked.Text
                    Case 6
                        MoneyScore.CashMachinesAmounts(5) = BankedAmount

                        MoneyScore.Money6.Text = Banked.Text
                        GameViewingScreen.Money6.Text = Banked.Text
                    Case 7
                        MoneyScore.CashMachinesAmounts(6) = BankedAmount

                        MoneyScore.Money7.Text = Banked.Text
                        GameViewingScreen.Money7.Text = Banked.Text
                    Case 8
                        MoneyScore.CashMachinesAmounts(7) = BankedAmount

                        MoneyScore.Money8.Text = Banked.Text
                        GameViewingScreen.Money8.Text = Banked.Text
                    Case 9
                        MoneyScore.CashMachinesAmounts(8) = BankedAmount

                        MoneyScore.Money9.Text = Banked.Text
                        GameViewingScreen.Money9.Text = Banked.Text
                    Case 10
                        MoneyScore.CashMachinesAmounts(9) = BankedAmount

                        MoneyScore.Money10.Text = Banked.Text
                        GameViewingScreen.Money10.Text = Banked.Text

                        'perform end game
                        MoneyScore.GameEnd()
                End Select

                'change text to what's in the machine
                MasterButton.Text = "What's in the Machine?"
            Case 3
                'start the MoneyClock
                MoneyClock.Start()
        End Select

        'add one to count
        count += 1
    End Sub

    Private Sub MoneyClock_Tick(sender As Object, e As EventArgs) Handles MoneyClock.Tick
        If clock = TopMoneyAmount Then
            'stop the clock
            MoneyClock.Stop()

            If BankedAmount = 0 Then
                'transfer Banked Amount to Game Board
                Select Case MoneyScore.CashMachineCount
                    Case 1
                        MoneyScore.CashMachinesAmounts(0) = BankedAmount

                        MoneyScore.Money1.Text = Banked.Text
                        GameViewingScreen.Money1.Text = Banked.Text
                    Case 2
                        MoneyScore.CashMachinesAmounts(1) = BankedAmount

                        MoneyScore.Money2.Text = Banked.Text
                        GameViewingScreen.Money2.Text = Banked.Text
                    Case 3
                        MoneyScore.CashMachinesAmounts(2) = BankedAmount

                        MoneyScore.Money3.Text = Banked.Text
                        GameViewingScreen.Money3.Text = Banked.Text
                    Case 4
                        MoneyScore.CashMachinesAmounts(3) = BankedAmount

                        MoneyScore.Money4.Text = Banked.Text
                        GameViewingScreen.Money4.Text = Banked.Text
                    Case 5
                        MoneyScore.CashMachinesAmounts(4) = BankedAmount

                        MoneyScore.Money5.Text = Banked.Text
                        GameViewingScreen.Money5.Text = Banked.Text
                    Case 6
                        MoneyScore.CashMachinesAmounts(5) = BankedAmount

                        MoneyScore.Money6.Text = Banked.Text
                        GameViewingScreen.Money6.Text = Banked.Text
                    Case 7
                        MoneyScore.CashMachinesAmounts(6) = BankedAmount

                        MoneyScore.Money7.Text = Banked.Text
                        GameViewingScreen.Money7.Text = Banked.Text
                    Case 8
                        MoneyScore.CashMachinesAmounts(7) = BankedAmount

                        MoneyScore.Money8.Text = Banked.Text
                        GameViewingScreen.Money8.Text = Banked.Text
                    Case 9
                        MoneyScore.CashMachinesAmounts(8) = BankedAmount

                        MoneyScore.Money9.Text = Banked.Text
                        GameViewingScreen.Money9.Text = Banked.Text
                    Case 10
                        MoneyScore.CashMachinesAmounts(9) = BankedAmount

                        MoneyScore.Money10.Text = Banked.Text
                        GameViewingScreen.Money10.Text = Banked.Text

                        'perform end game
                        MoneyScore.GameEnd()
                End Select
            End If

            MoneyScore.SelectionEnd()

            'close the window
            Close()
        Else
            'add one thousand
            MoneyAmount += 1

            CashMachine.Text = CStr(MoneyAmount) + ",000"
            GameViewingScreen.CashMachine.Text = CashMachine.Text
        End If

        'add one to clock
        clock += 1
    End Sub
End Class