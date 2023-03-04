<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OneThousand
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
        Me.CashMachineYen = New System.Windows.Forms.Label()
        Me.CashMachine = New System.Windows.Forms.Label()
        Me.MasterButton = New System.Windows.Forms.Button()
        Me.Banked = New System.Windows.Forms.Label()
        Me.BankedYen = New System.Windows.Forms.Label()
        Me.MoneyClock = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'CashMachineYen
        '
        Me.CashMachineYen.AutoSize = True
        Me.CashMachineYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachineYen.Location = New System.Drawing.Point(138, 226)
        Me.CashMachineYen.Name = "CashMachineYen"
        Me.CashMachineYen.Size = New System.Drawing.Size(83, 91)
        Me.CashMachineYen.TabIndex = 0
        Me.CashMachineYen.Text = "¥"
        '
        'CashMachine
        '
        Me.CashMachine.AutoSize = True
        Me.CashMachine.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CashMachine.Location = New System.Drawing.Point(246, 226)
        Me.CashMachine.Name = "CashMachine"
        Me.CashMachine.Size = New System.Drawing.Size(83, 91)
        Me.CashMachine.TabIndex = 1
        Me.CashMachine.Text = "0"
        '
        'MasterButton
        '
        Me.MasterButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MasterButton.Location = New System.Drawing.Point(154, 428)
        Me.MasterButton.Name = "MasterButton"
        Me.MasterButton.Size = New System.Drawing.Size(905, 178)
        Me.MasterButton.TabIndex = 2
        Me.MasterButton.Text = "Start the Machine"
        Me.MasterButton.UseVisualStyleBackColor = True
        '
        'Banked
        '
        Me.Banked.AutoSize = True
        Me.Banked.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Banked.Location = New System.Drawing.Point(246, 102)
        Me.Banked.Name = "Banked"
        Me.Banked.Size = New System.Drawing.Size(83, 91)
        Me.Banked.TabIndex = 4
        Me.Banked.Text = "0"
        Me.Banked.Visible = False
        '
        'BankedYen
        '
        Me.BankedYen.AutoSize = True
        Me.BankedYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BankedYen.Location = New System.Drawing.Point(138, 102)
        Me.BankedYen.Name = "BankedYen"
        Me.BankedYen.Size = New System.Drawing.Size(83, 91)
        Me.BankedYen.TabIndex = 3
        Me.BankedYen.Text = "¥"
        Me.BankedYen.Visible = False
        '
        'MoneyClock
        '
        Me.MoneyClock.Interval = 1000
        '
        'OneThousand
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.Banked)
        Me.Controls.Add(Me.BankedYen)
        Me.Controls.Add(Me.MasterButton)
        Me.Controls.Add(Me.CashMachine)
        Me.Controls.Add(Me.CashMachineYen)
        Me.Name = "OneThousand"
        Me.Text = "Otaku of Money"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CashMachineYen As Label
    Friend WithEvents CashMachine As Label
    Friend WithEvents MasterButton As Button
    Friend WithEvents Banked As Label
    Friend WithEvents BankedYen As Label
    Friend WithEvents MoneyClock As Timer
End Class
