<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SeventeenThousand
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
        Me.components = New System.ComponentModel.Container()
        Me.Banked = New System.Windows.Forms.Label()
        Me.BankedYen = New System.Windows.Forms.Label()
        Me.MasterButton = New System.Windows.Forms.Button()
        Me.CashMachine = New System.Windows.Forms.Label()
        Me.CashMachineYen = New System.Windows.Forms.Label()
        Me.MoneyClock = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'Banked
        '
        Me.Banked.AutoSize = True
        Me.Banked.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Banked.Location = New System.Drawing.Point(280, 88)
        Me.Banked.Name = "Banked"
        Me.Banked.Size = New System.Drawing.Size(83, 91)
        Me.Banked.TabIndex = 9
        Me.Banked.Text = "0"
        Me.Banked.Visible = False
        '
        'BankedYen
        '
        Me.BankedYen.AutoSize = True
        Me.BankedYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BankedYen.Location = New System.Drawing.Point(172, 88)
        Me.BankedYen.Name = "BankedYen"
        Me.BankedYen.Size = New System.Drawing.Size(83, 91)
        Me.BankedYen.TabIndex = 8
        Me.BankedYen.Text = "¥"
        Me.BankedYen.Visible = False
        '
        'MasterButton
        '
        Me.MasterButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MasterButton.Location = New System.Drawing.Point(188, 414)
        Me.MasterButton.Name = "MasterButton"
        Me.MasterButton.Size = New System.Drawing.Size(905, 178)
        Me.MasterButton.TabIndex = 7
        Me.MasterButton.Text = "Start the Machine"
        Me.MasterButton.UseVisualStyleBackColor = True
        '
        'CashMachine
        '
        Me.CashMachine.AutoSize = True
        Me.CashMachine.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachine.Location = New System.Drawing.Point(280, 212)
        Me.CashMachine.Name = "CashMachine"
        Me.CashMachine.Size = New System.Drawing.Size(83, 91)
        Me.CashMachine.TabIndex = 6
        Me.CashMachine.Text = "0"
        '
        'CashMachineYen
        '
        Me.CashMachineYen.AutoSize = True
        Me.CashMachineYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachineYen.Location = New System.Drawing.Point(172, 212)
        Me.CashMachineYen.Name = "CashMachineYen"
        Me.CashMachineYen.Size = New System.Drawing.Size(83, 91)
        Me.CashMachineYen.TabIndex = 5
        Me.CashMachineYen.Text = "¥"
        '
        'MoneyClock
        '
        Me.MoneyClock.Interval = 1000
        '
        'SeventeenThousand
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.Banked)
        Me.Controls.Add(Me.BankedYen)
        Me.Controls.Add(Me.MasterButton)
        Me.Controls.Add(Me.CashMachine)
        Me.Controls.Add(Me.CashMachineYen)
        Me.Name = "SeventeenThousand"
        Me.Text = "Otaku of Money"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Banked As Label
    Friend WithEvents BankedYen As Label
    Friend WithEvents MasterButton As Button
    Friend WithEvents CashMachine As Label
    Friend WithEvents CashMachineYen As Label
    Friend WithEvents MoneyClock As Timer
End Class
