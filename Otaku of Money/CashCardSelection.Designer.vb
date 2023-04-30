<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CashCardSelection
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
        Me.Card1 = New System.Windows.Forms.Button()
        Me.Card2 = New System.Windows.Forms.Button()
        Me.Card3 = New System.Windows.Forms.Button()
        Me.TopMenu = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TargetYen = New System.Windows.Forms.Label()
        Me.Target = New System.Windows.Forms.Label()
        Me.NextScreenButton = New System.Windows.Forms.Button()
        Me.TopMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'Card1
        '
        Me.Card1.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Card1.Location = New System.Drawing.Point(77, 340)
        Me.Card1.Name = "Card1"
        Me.Card1.Size = New System.Drawing.Size(309, 142)
        Me.Card1.TabIndex = 0
        Me.Card1.Text = "Card 1"
        Me.Card1.UseVisualStyleBackColor = True
        '
        'Card2
        '
        Me.Card2.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Card2.Location = New System.Drawing.Point(467, 340)
        Me.Card2.Name = "Card2"
        Me.Card2.Size = New System.Drawing.Size(309, 142)
        Me.Card2.TabIndex = 1
        Me.Card2.Text = "Card 2"
        Me.Card2.UseVisualStyleBackColor = True
        '
        'Card3
        '
        Me.Card3.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Card3.Location = New System.Drawing.Point(865, 340)
        Me.Card3.Name = "Card3"
        Me.Card3.Size = New System.Drawing.Size(309, 142)
        Me.Card3.TabIndex = 2
        Me.Card3.Text = "Card 3"
        Me.Card3.UseVisualStyleBackColor = True
        '
        'TopMenu
        '
        Me.TopMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.TopMenu.Location = New System.Drawing.Point(0, 0)
        Me.TopMenu.Name = "TopMenu"
        Me.TopMenu.Size = New System.Drawing.Size(1264, 24)
        Me.TopMenu.TabIndex = 3
        Me.TopMenu.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'TargetYen
        '
        Me.TargetYen.AutoSize = True
        Me.TargetYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TargetYen.Location = New System.Drawing.Point(305, 89)
        Me.TargetYen.Name = "TargetYen"
        Me.TargetYen.Size = New System.Drawing.Size(83, 91)
        Me.TargetYen.TabIndex = 4
        Me.TargetYen.Text = "¥"
        '
        'Target
        '
        Me.Target.AutoSize = True
        Me.Target.Font = New System.Drawing.Font("Microsoft Sans Serif", 60.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Target.Location = New System.Drawing.Point(394, 89)
        Me.Target.Name = "Target"
        Me.Target.Size = New System.Drawing.Size(83, 91)
        Me.Target.TabIndex = 5
        Me.Target.Text = "0"
        '
        'NextScreenButton
        '
        Me.NextScreenButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NextScreenButton.Location = New System.Drawing.Point(467, 521)
        Me.NextScreenButton.Name = "NextScreenButton"
        Me.NextScreenButton.Size = New System.Drawing.Size(309, 138)
        Me.NextScreenButton.TabIndex = 6
        Me.NextScreenButton.Text = "Reval Cash Machines"
        Me.NextScreenButton.UseVisualStyleBackColor = True
        '
        'CashCardSelection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.NextScreenButton)
        Me.Controls.Add(Me.Target)
        Me.Controls.Add(Me.TargetYen)
        Me.Controls.Add(Me.TopMenu)
        Me.Controls.Add(Me.Card3)
        Me.Controls.Add(Me.Card2)
        Me.Controls.Add(Me.Card1)
        Me.Name = "CashCardSelection"
        Me.Text = "Cash Card Selection"
        Me.TopMenu.ResumeLayout(False)
        Me.TopMenu.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Card1 As Button
    Friend WithEvents Card2 As Button
    Friend WithEvents Card3 As Button
    Friend WithEvents TopMenu As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TargetYen As Label
    Friend WithEvents Target As Label
    Friend WithEvents NextScreenButton As Button
End Class
