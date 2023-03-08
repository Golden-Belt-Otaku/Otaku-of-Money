Public Class SeventeenThousand
    Friend BankedAmount As Integer
    Dim MoneyAmount As Integer
    Const TopMoneyAmount As Integer = 17
    Dim clock As Integer
    Dim count As Integer = 1

    Private Sub SeventeenThousand_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'add one to cash machine count
        MoneyScore.CashMachineCount += 1
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        Select Case count
            Case 1
                'start the MoneyClock
                MoneyClock.Start()

                'switch MasterButton to stop
                MasterButton.Text = "STOP!!!!"
            Case 2
                If MoneyAmount = TopMoneyAmount And BankedAmount = 0 Then
                    'transfer Banked Amount to Game Board
                    Select Case MoneyScore.CashMachineCount
                        Case 1
                            MoneyScore.CashMachinesAmounts(0) = 0

                            MoneyScore.Money1.Text = CStr(MoneyScore.CashMachinesAmounts(0))
                        Case 2
                            MoneyScore.CashMachinesAmounts(1) = 0

                            MoneyScore.Money2.Text = CStr(MoneyScore.CashMachinesAmounts(1))
                        Case 3
                            MoneyScore.CashMachinesAmounts(2) = 0

                            MoneyScore.Money3.Text = CStr(MoneyScore.CashMachinesAmounts(2))
                        Case 4
                            MoneyScore.CashMachinesAmounts(3) = 0

                            MoneyScore.Money4.Text = CStr(MoneyScore.CashMachinesAmounts(3))
                        Case 5
                            MoneyScore.CashMachinesAmounts(4) = 0

                            MoneyScore.Money5.Text = CStr(MoneyScore.CashMachinesAmounts(4))
                        Case 6
                            MoneyScore.CashMachinesAmounts(5) = 0

                            MoneyScore.Money6.Text = CStr(MoneyScore.CashMachinesAmounts(5))
                        Case 7
                            MoneyScore.CashMachinesAmounts(6) = 0

                            MoneyScore.Money7.Text = CStr(MoneyScore.CashMachinesAmounts(6))
                        Case 8
                            MoneyScore.CashMachinesAmounts(7) = 0

                            MoneyScore.Money8.Text = CStr(MoneyScore.CashMachinesAmounts(7))
                        Case 9
                            MoneyScore.CashMachinesAmounts(8) = 0

                            MoneyScore.Money9.Text = CStr(MoneyScore.CashMachinesAmounts(8))
                        Case 10
                            MoneyScore.CashMachinesAmounts(9) = 0

                            MoneyScore.Money10.Text = CStr(MoneyScore.CashMachinesAmounts(9))

                            'perform end game
                            MoneyScore.GameEnd()
                    End Select

                    'close the window
                    Close()
                Else
                    'stop the MoneyClock
                    MoneyClock.Stop()

                    'transfer money amount to Banked Amount
                    BankedAmount = MoneyAmount

                    'show banked amount
                    BankedYen.Visible = True
                    Banked.Visible = True

                    'transfer Banked Amount to Game Board
                    Select Case MoneyScore.CashMachineCount
                        Case 1

                        Case 2

                        Case 3

                        Case 4

                        Case 5

                        Case 6

                        Case 7

                        Case 8

                        Case 9

                        Case 10

                    End Select

                    'change text to what's in the machine
                    MasterButton.Text = "What's in the Machine?"
                End If
            Case 3
                'start the MoneyClock
                MoneyClock.Start()

                'change text to end cash Machine
                MasterButton.Text = "End Cash Machine"
            Case 4
                'close the window
                Close()
        End Select

        'add one to count
        count += 1
    End Sub

    Private Sub MoneyClock_Tick(sender As Object, e As EventArgs) Handles MoneyClock.Tick
        If clock > TopMoneyAmount Then
            'stop the clock
            MoneyClock.Stop()

            'change text to end cash Machine
            MasterButton.Text = "End Cash Machine"
        Else
            'add one thousand
            MoneyAmount += 1

            CashMachine.Text = CStr(MoneyAmount) + ",000"
        End If

        'add one to clock
        clock += 1
    End Sub
End Class