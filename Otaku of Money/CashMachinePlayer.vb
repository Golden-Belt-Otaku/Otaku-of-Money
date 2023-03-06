Public Class CashMachinePlayer
    Friend cashmachinename(20) As String

    Private Sub CashMachinePlayer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'load the names into the labels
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
End Class