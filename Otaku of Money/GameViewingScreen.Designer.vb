<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GameViewingScreen
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.AverageYen = New System.Windows.Forms.Label()
        Me.NeededYen = New System.Windows.Forms.Label()
        Me.BankedCurrentcy = New System.Windows.Forms.Label()
        Me.TargetYen = New System.Windows.Forms.Label()
        Me.Avgerage = New System.Windows.Forms.Label()
        Me.Needed = New System.Windows.Forms.Label()
        Me.Banked = New System.Windows.Forms.Label()
        Me.Target = New System.Windows.Forms.Label()
        Me.Money10 = New System.Windows.Forms.Label()
        Me.Money9 = New System.Windows.Forms.Label()
        Me.Money8 = New System.Windows.Forms.Label()
        Me.Money7 = New System.Windows.Forms.Label()
        Me.Money6 = New System.Windows.Forms.Label()
        Me.Money2 = New System.Windows.Forms.Label()
        Me.Money3 = New System.Windows.Forms.Label()
        Me.Money4 = New System.Windows.Forms.Label()
        Me.Money5 = New System.Windows.Forms.Label()
        Me.Money1 = New System.Windows.Forms.Label()
        Me.Choice1 = New System.Windows.Forms.Label()
        Me.Choice2 = New System.Windows.Forms.Label()
        Me.Choice3 = New System.Windows.Forms.Label()
        Me.CashMachineBanked = New System.Windows.Forms.Label()
        Me.BankedYen = New System.Windows.Forms.Label()
        Me.CashMachine = New System.Windows.Forms.Label()
        Me.CashMachineYen = New System.Windows.Forms.Label()
        Me.PrizeDollar = New System.Windows.Forms.Label()
        Me.Prize = New System.Windows.Forms.Label()
        Me.ShowLogo = New System.Windows.Forms.PictureBox()
        Me.PercentHolder = New System.Windows.Forms.Label()
        Me.PercentValue = New System.Windows.Forms.Label()
        CType(Me.ShowLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AverageYen
        '
        Me.AverageYen.AutoSize = True
        Me.AverageYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AverageYen.Location = New System.Drawing.Point(448, 453)
        Me.AverageYen.Name = "AverageYen"
        Me.AverageYen.Size = New System.Drawing.Size(42, 46)
        Me.AverageYen.TabIndex = 42
        Me.AverageYen.Text = "¥"
        Me.AverageYen.Visible = False
        '
        'NeededYen
        '
        Me.NeededYen.AutoSize = True
        Me.NeededYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NeededYen.Location = New System.Drawing.Point(448, 341)
        Me.NeededYen.Name = "NeededYen"
        Me.NeededYen.Size = New System.Drawing.Size(42, 46)
        Me.NeededYen.TabIndex = 41
        Me.NeededYen.Text = "¥"
        Me.NeededYen.Visible = False
        '
        'BankedCurrentcy
        '
        Me.BankedCurrentcy.AutoSize = True
        Me.BankedCurrentcy.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BankedCurrentcy.Location = New System.Drawing.Point(448, 240)
        Me.BankedCurrentcy.Name = "BankedCurrentcy"
        Me.BankedCurrentcy.Size = New System.Drawing.Size(42, 46)
        Me.BankedCurrentcy.TabIndex = 40
        Me.BankedCurrentcy.Text = "¥"
        Me.BankedCurrentcy.Visible = False
        '
        'TargetYen
        '
        Me.TargetYen.AutoSize = True
        Me.TargetYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TargetYen.Location = New System.Drawing.Point(448, 146)
        Me.TargetYen.Name = "TargetYen"
        Me.TargetYen.Size = New System.Drawing.Size(42, 46)
        Me.TargetYen.TabIndex = 39
        Me.TargetYen.Text = "¥"
        Me.TargetYen.Visible = False
        '
        'Avgerage
        '
        Me.Avgerage.AutoSize = True
        Me.Avgerage.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Avgerage.Location = New System.Drawing.Point(537, 453)
        Me.Avgerage.Name = "Avgerage"
        Me.Avgerage.Size = New System.Drawing.Size(42, 46)
        Me.Avgerage.TabIndex = 38
        Me.Avgerage.Text = "0"
        Me.Avgerage.Visible = False
        '
        'Needed
        '
        Me.Needed.AutoSize = True
        Me.Needed.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Needed.Location = New System.Drawing.Point(537, 341)
        Me.Needed.Name = "Needed"
        Me.Needed.Size = New System.Drawing.Size(42, 46)
        Me.Needed.TabIndex = 37
        Me.Needed.Text = "0"
        Me.Needed.Visible = False
        '
        'Banked
        '
        Me.Banked.AutoSize = True
        Me.Banked.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Banked.Location = New System.Drawing.Point(537, 240)
        Me.Banked.Name = "Banked"
        Me.Banked.Size = New System.Drawing.Size(42, 46)
        Me.Banked.TabIndex = 36
        Me.Banked.Text = "0"
        Me.Banked.Visible = False
        '
        'Target
        '
        Me.Target.AutoSize = True
        Me.Target.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Target.Location = New System.Drawing.Point(537, 146)
        Me.Target.Name = "Target"
        Me.Target.Size = New System.Drawing.Size(42, 46)
        Me.Target.TabIndex = 35
        Me.Target.Text = "0"
        Me.Target.Visible = False
        '
        'Money10
        '
        Me.Money10.AutoSize = True
        Me.Money10.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money10.Location = New System.Drawing.Point(884, 467)
        Me.Money10.Name = "Money10"
        Me.Money10.Size = New System.Drawing.Size(42, 46)
        Me.Money10.TabIndex = 34
        Me.Money10.Text = "0"
        Me.Money10.Visible = False
        '
        'Money9
        '
        Me.Money9.AutoSize = True
        Me.Money9.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money9.Location = New System.Drawing.Point(884, 341)
        Me.Money9.Name = "Money9"
        Me.Money9.Size = New System.Drawing.Size(42, 46)
        Me.Money9.TabIndex = 33
        Me.Money9.Text = "0"
        Me.Money9.Visible = False
        '
        'Money8
        '
        Me.Money8.AutoSize = True
        Me.Money8.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money8.Location = New System.Drawing.Point(884, 220)
        Me.Money8.Name = "Money8"
        Me.Money8.Size = New System.Drawing.Size(42, 46)
        Me.Money8.TabIndex = 32
        Me.Money8.Text = "0"
        Me.Money8.Visible = False
        '
        'Money7
        '
        Me.Money7.AutoSize = True
        Me.Money7.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money7.Location = New System.Drawing.Point(884, 129)
        Me.Money7.Name = "Money7"
        Me.Money7.Size = New System.Drawing.Size(42, 46)
        Me.Money7.TabIndex = 31
        Me.Money7.Text = "0"
        Me.Money7.Visible = False
        '
        'Money6
        '
        Me.Money6.AutoSize = True
        Me.Money6.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money6.Location = New System.Drawing.Point(884, 33)
        Me.Money6.Name = "Money6"
        Me.Money6.Size = New System.Drawing.Size(42, 46)
        Me.Money6.TabIndex = 30
        Me.Money6.Text = "0"
        Me.Money6.Visible = False
        '
        'Money2
        '
        Me.Money2.AutoSize = True
        Me.Money2.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money2.Location = New System.Drawing.Point(112, 129)
        Me.Money2.Name = "Money2"
        Me.Money2.Size = New System.Drawing.Size(42, 46)
        Me.Money2.TabIndex = 29
        Me.Money2.Text = "0"
        Me.Money2.Visible = False
        '
        'Money3
        '
        Me.Money3.AutoSize = True
        Me.Money3.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money3.Location = New System.Drawing.Point(112, 240)
        Me.Money3.Name = "Money3"
        Me.Money3.Size = New System.Drawing.Size(42, 46)
        Me.Money3.TabIndex = 28
        Me.Money3.Text = "0"
        Me.Money3.Visible = False
        '
        'Money4
        '
        Me.Money4.AutoSize = True
        Me.Money4.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money4.Location = New System.Drawing.Point(112, 341)
        Me.Money4.Name = "Money4"
        Me.Money4.Size = New System.Drawing.Size(42, 46)
        Me.Money4.TabIndex = 27
        Me.Money4.Text = "0"
        Me.Money4.Visible = False
        '
        'Money5
        '
        Me.Money5.AutoSize = True
        Me.Money5.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money5.Location = New System.Drawing.Point(112, 467)
        Me.Money5.Name = "Money5"
        Me.Money5.Size = New System.Drawing.Size(42, 46)
        Me.Money5.TabIndex = 26
        Me.Money5.Text = "0"
        Me.Money5.Visible = False
        '
        'Money1
        '
        Me.Money1.AutoSize = True
        Me.Money1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Money1.Location = New System.Drawing.Point(112, 33)
        Me.Money1.Name = "Money1"
        Me.Money1.Size = New System.Drawing.Size(42, 46)
        Me.Money1.TabIndex = 25
        Me.Money1.Text = "0"
        Me.Money1.Visible = False
        '
        'Choice1
        '
        Me.Choice1.AutoSize = True
        Me.Choice1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice1.Location = New System.Drawing.Point(230, 220)
        Me.Choice1.Name = "Choice1"
        Me.Choice1.Size = New System.Drawing.Size(42, 46)
        Me.Choice1.TabIndex = 43
        Me.Choice1.Text = "1"
        '
        'Choice2
        '
        Me.Choice2.AutoSize = True
        Me.Choice2.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice2.Location = New System.Drawing.Point(605, 220)
        Me.Choice2.Name = "Choice2"
        Me.Choice2.Size = New System.Drawing.Size(42, 46)
        Me.Choice2.TabIndex = 44
        Me.Choice2.Text = "2"
        '
        'Choice3
        '
        Me.Choice3.AutoSize = True
        Me.Choice3.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Choice3.Location = New System.Drawing.Point(836, 220)
        Me.Choice3.Name = "Choice3"
        Me.Choice3.Size = New System.Drawing.Size(42, 46)
        Me.Choice3.TabIndex = 45
        Me.Choice3.Text = "3"
        '
        'CashMachineBanked
        '
        Me.CashMachineBanked.AutoSize = True
        Me.CashMachineBanked.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachineBanked.Location = New System.Drawing.Point(323, 129)
        Me.CashMachineBanked.Name = "CashMachineBanked"
        Me.CashMachineBanked.Size = New System.Drawing.Size(42, 46)
        Me.CashMachineBanked.TabIndex = 49
        Me.CashMachineBanked.Text = "0"
        Me.CashMachineBanked.Visible = False
        '
        'BankedYen
        '
        Me.BankedYen.AutoSize = True
        Me.BankedYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BankedYen.Location = New System.Drawing.Point(215, 129)
        Me.BankedYen.Name = "BankedYen"
        Me.BankedYen.Size = New System.Drawing.Size(42, 46)
        Me.BankedYen.TabIndex = 48
        Me.BankedYen.Text = "¥"
        Me.BankedYen.Visible = False
        '
        'CashMachine
        '
        Me.CashMachine.AutoSize = True
        Me.CashMachine.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachine.Location = New System.Drawing.Point(323, 220)
        Me.CashMachine.Name = "CashMachine"
        Me.CashMachine.Size = New System.Drawing.Size(42, 46)
        Me.CashMachine.TabIndex = 47
        Me.CashMachine.Text = "0"
        Me.CashMachine.Visible = False
        '
        'CashMachineYen
        '
        Me.CashMachineYen.AutoSize = True
        Me.CashMachineYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachineYen.Location = New System.Drawing.Point(215, 220)
        Me.CashMachineYen.Name = "CashMachineYen"
        Me.CashMachineYen.Size = New System.Drawing.Size(42, 46)
        Me.CashMachineYen.TabIndex = 46
        Me.CashMachineYen.Text = "¥"
        Me.CashMachineYen.Visible = False
        '
        'PrizeDollar
        '
        Me.PrizeDollar.AutoSize = True
        Me.PrizeDollar.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PrizeDollar.Location = New System.Drawing.Point(448, 33)
        Me.PrizeDollar.Name = "PrizeDollar"
        Me.PrizeDollar.Size = New System.Drawing.Size(42, 46)
        Me.PrizeDollar.TabIndex = 51
        Me.PrizeDollar.Text = "$"
        '
        'Prize
        '
        Me.Prize.AutoSize = True
        Me.Prize.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Prize.Location = New System.Drawing.Point(537, 33)
        Me.Prize.Name = "Prize"
        Me.Prize.Size = New System.Drawing.Size(42, 46)
        Me.Prize.TabIndex = 50
        Me.Prize.Text = "0"
        '
        'ShowLogo
        '
        Me.ShowLogo.Image = Global.Otaku_of_Money.My.Resources.Resources.Otaku_of_Money
        Me.ShowLogo.Location = New System.Drawing.Point(120, 12)
        Me.ShowLogo.Name = "ShowLogo"
        Me.ShowLogo.Size = New System.Drawing.Size(789, 453)
        Me.ShowLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ShowLogo.TabIndex = 52
        Me.ShowLogo.TabStop = False
        '
        'PercentHolder
        '
        Me.PercentHolder.AutoSize = True
        Me.PercentHolder.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PercentHolder.Location = New System.Drawing.Point(540, 99)
        Me.PercentHolder.Name = "PercentHolder"
        Me.PercentHolder.Size = New System.Drawing.Size(51, 42)
        Me.PercentHolder.TabIndex = 54
        Me.PercentHolder.Text = "%"
        '
        'PercentValue
        '
        Me.PercentValue.AutoSize = True
        Me.PercentValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PercentValue.Location = New System.Drawing.Point(449, 99)
        Me.PercentValue.Name = "PercentValue"
        Me.PercentValue.Size = New System.Drawing.Size(81, 42)
        Me.PercentValue.TabIndex = 53
        Me.PercentValue.Text = "100"
        '
        'GameViewingScreen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 537)
        Me.ControlBox = False
        Me.Controls.Add(Me.ShowLogo)
        Me.Controls.Add(Me.PercentHolder)
        Me.Controls.Add(Me.PercentValue)
        Me.Controls.Add(Me.PrizeDollar)
        Me.Controls.Add(Me.Prize)
        Me.Controls.Add(Me.CashMachineBanked)
        Me.Controls.Add(Me.BankedYen)
        Me.Controls.Add(Me.CashMachine)
        Me.Controls.Add(Me.Choice3)
        Me.Controls.Add(Me.Choice2)
        Me.Controls.Add(Me.Choice1)
        Me.Controls.Add(Me.AverageYen)
        Me.Controls.Add(Me.NeededYen)
        Me.Controls.Add(Me.BankedCurrentcy)
        Me.Controls.Add(Me.TargetYen)
        Me.Controls.Add(Me.Avgerage)
        Me.Controls.Add(Me.Needed)
        Me.Controls.Add(Me.Banked)
        Me.Controls.Add(Me.Target)
        Me.Controls.Add(Me.Money10)
        Me.Controls.Add(Me.Money9)
        Me.Controls.Add(Me.Money8)
        Me.Controls.Add(Me.Money7)
        Me.Controls.Add(Me.Money6)
        Me.Controls.Add(Me.Money2)
        Me.Controls.Add(Me.Money3)
        Me.Controls.Add(Me.Money4)
        Me.Controls.Add(Me.Money5)
        Me.Controls.Add(Me.Money1)
        Me.Controls.Add(Me.CashMachineYen)
        Me.MaximizeBox = False
        Me.Name = "GameViewingScreen"
        Me.Text = "Game Viewing Screen"
        CType(Me.ShowLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AverageYen As Label
    Friend WithEvents NeededYen As Label
    Friend WithEvents BankedCurrentcy As Label
    Friend WithEvents TargetYen As Label
    Friend WithEvents Avgerage As Label
    Friend WithEvents Needed As Label
    Friend WithEvents Banked As Label
    Friend WithEvents Target As Label
    Friend WithEvents Money10 As Label
    Friend WithEvents Money9 As Label
    Friend WithEvents Money8 As Label
    Friend WithEvents Money7 As Label
    Friend WithEvents Money6 As Label
    Friend WithEvents Money2 As Label
    Friend WithEvents Money3 As Label
    Friend WithEvents Money4 As Label
    Friend WithEvents Money5 As Label
    Friend WithEvents Money1 As Label
    Friend WithEvents Choice1 As Label
    Friend WithEvents Choice2 As Label
    Friend WithEvents Choice3 As Label
    Friend WithEvents CashMachineBanked As Label
    Friend WithEvents BankedYen As Label
    Friend WithEvents CashMachine As Label
    Friend WithEvents CashMachineYen As Label
    Friend WithEvents PrizeDollar As Label
    Friend WithEvents Prize As Label
    Friend WithEvents ShowLogo As PictureBox
    Friend WithEvents PercentHolder As Label
    Friend WithEvents PercentValue As Label
End Class
