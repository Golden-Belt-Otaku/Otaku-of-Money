Public Class CashMachines
    Friend cashmachinename(20) As String
    Friend cashmachineamounts(20) As String

    Private Sub CashMachines_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'load the names into the buttons
        CashMachine1.Text = cashmachinename(0)
        CashMachine2.Text = cashmachinename(1)
        CashMachine3.Text = cashmachinename(2)
        CashMachine4.Text = cashmachinename(3)
        CashMachine5.Text = cashmachinename(4)
        CashMachine6.Text = cashmachinename(5)
        CashMachine7.Text = cashmachinename(6)
        CashMachine8.Text = cashmachinename(7)
        CashMachine9.Text = cashmachinename(8)
        CashMachine10.Text = cashmachinename(9)
        CashMachine11.Text = cashmachinename(10)
        CashMachine12.Text = cashmachinename(11)
        CashMachine13.Text = cashmachinename(12)
        CashMachine14.Text = cashmachinename(13)
        CashMachine15.Text = cashmachinename(14)
        CashMachine16.Text = cashmachinename(15)
        CashMachine17.Text = cashmachinename(16)
        CashMachine18.Text = cashmachinename(17)
        CashMachine19.Text = cashmachinename(18)
        CashMachine20.Text = cashmachinename(19)
    End Sub

    Private Sub CashMachine1_Click(sender As Object, e As EventArgs) Handles CashMachine1.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(0)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 1
        CashMachine1.Visible = False
        CashMachinePlayer.CashMachine1.Visible = False
    End Sub

    Private Sub CashMachine2_Click(sender As Object, e As EventArgs) Handles CashMachine2.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(1)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 2
        CashMachine2.Visible = False
        CashMachinePlayer.CashMachine2.Visible = False
    End Sub

    Private Sub CashMachine3_Click(sender As Object, e As EventArgs) Handles CashMachine3.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(2)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 3
        CashMachine3.Visible = False
        CashMachinePlayer.CashMachine3.Visible = False
    End Sub

    Private Sub CashMachine4_Click(sender As Object, e As EventArgs) Handles CashMachine4.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(3)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 4
        CashMachine4.Visible = False
        CashMachinePlayer.CashMachine4.Visible = False
    End Sub

    Private Sub CashMachine5_Click(sender As Object, e As EventArgs) Handles CashMachine5.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(4)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 5
        CashMachine5.Visible = False
        CashMachinePlayer.CashMachine5.Visible = False
    End Sub

    Private Sub CashMachine6_Click(sender As Object, e As EventArgs) Handles CashMachine6.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(5)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 6
        CashMachine6.Visible = False
        CashMachinePlayer.CashMachine6.Visible = False
    End Sub

    Private Sub CashMachine7_Click(sender As Object, e As EventArgs) Handles CashMachine7.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(6)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 7
        CashMachine7.Visible = False
        CashMachinePlayer.CashMachine7.Visible = False
    End Sub

    Private Sub CashMachine8_Click(sender As Object, e As EventArgs) Handles CashMachine8.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(7)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 8
        CashMachine8.Visible = False
        CashMachinePlayer.CashMachine8.Visible = False
    End Sub

    Private Sub CashMachine9_Click(sender As Object, e As EventArgs) Handles CashMachine9.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(8)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 9
        CashMachine9.Visible = False
        CashMachinePlayer.CashMachine9.Visible = False
    End Sub

    Private Sub CashMachine10_Click(sender As Object, e As EventArgs) Handles CashMachine10.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(9)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 10
        CashMachine10.Visible = False
        CashMachinePlayer.CashMachine10.Visible = False
    End Sub

    Private Sub CashMachine11_Click(sender As Object, e As EventArgs) Handles CashMachine11.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(10)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 11
        CashMachine11.Visible = False
        CashMachinePlayer.CashMachine11.Visible = False
    End Sub

    Private Sub CashMachine12_Click(sender As Object, e As EventArgs) Handles CashMachine12.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(11)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 12
        CashMachine12.Visible = False
        CashMachinePlayer.CashMachine12.Visible = False
    End Sub

    Private Sub CashMachine13_Click(sender As Object, e As EventArgs) Handles CashMachine13.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(12)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 13
        CashMachine13.Visible = False
        CashMachinePlayer.CashMachine13.Visible = False
    End Sub

    Private Sub CashMachine14_Click(sender As Object, e As EventArgs) Handles CashMachine14.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(13)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 14
        CashMachine14.Visible = False
        CashMachinePlayer.CashMachine14.Visible = False
    End Sub

    Private Sub CashMachine15_Click(sender As Object, e As EventArgs) Handles CashMachine15.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(14)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 15
        CashMachine15.Visible = False
        CashMachinePlayer.CashMachine15.Visible = False
    End Sub

    Private Sub CashMachine16_Click(sender As Object, e As EventArgs) Handles CashMachine16.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(15)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 16
        CashMachine16.Visible = False
        CashMachinePlayer.CashMachine16.Visible = False
    End Sub

    Private Sub CashMachine17_Click(sender As Object, e As EventArgs) Handles CashMachine17.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(16)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 17
        CashMachine17.Visible = False
        CashMachinePlayer.CashMachine17.Visible = False
    End Sub

    Private Sub CashMachine18_Click(sender As Object, e As EventArgs) Handles CashMachine18.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(17)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 18
        CashMachine18.Visible = False
        CashMachinePlayer.CashMachine18.Visible = False
    End Sub

    Private Sub CashMachine19_Click(sender As Object, e As EventArgs) Handles CashMachine19.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(18)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 19
        CashMachine19.Visible = False
        CashMachinePlayer.CashMachine19.Visible = False
    End Sub

    Private Sub CashMachine20_Click(sender As Object, e As EventArgs) Handles CashMachine20.Click
        'check to see which cash amount should show up
        Select Case cashmachineamounts(19)
            Case "1"
                'open one thousand
                OneThousand.Show()
            Case "2"
                'open two thousand
                TwoThousand.Show()
            Case "3"
                'open three thousand
                ThreeThousand.Show()
            Case "4"
                'open four thousand
                FourThousand.Show()
            Case "5"
                'open five thousand
                FiveThousand.Show()
            Case "6"
                'open six thousand
                SixThousand.Show()
            Case "7"
                'open seven thousand
                SevenThousand.Show()
            Case "8"
                'open eight thousand
                EightThousand.Show()
            Case "9"
                'open nine thousand
                NineThousand.Show()
            Case "10"
                'open ten thousand
                TenThousand.Show()
            Case "11"
                'open eleven thousand
                ElevenThousand.Show()
            Case "12"
                'open twelve thousand
                TwelveThousand.Show()
            Case "13"
                'open thirteen thousand
                ThirteenThousand.Show()
            Case "14"
                'open fourteen thousand
                FourteenThousand.Show()
            Case "15"
                'open fifteen thousand
                FifteenThousand.Show()
            Case "16"
                'open sixteen thousand
                SixteenThousand.Show()
            Case "17"
                'open seventeen thousand
                SeventeenThousand.Show()
            Case "18"
                'open eighteen thousand
                EighteenThousand.Show()
            Case "19"
                'open nineteen thousand
                NineteenThousand.Show()
            Case "20"
                'open twenty thousand
                TwentyThousand.Show()
        End Select

        'hide Cash Machine 20
        CashMachine20.Visible = False
        CashMachinePlayer.CashMachine20.Visible = False
    End Sub
End Class