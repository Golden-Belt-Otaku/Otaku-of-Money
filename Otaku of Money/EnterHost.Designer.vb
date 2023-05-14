<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EnterHost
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
        Me.TopMenu = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GameStart = New System.Windows.Forms.Button()
        Me.EndShow = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Opening = New System.Windows.Forms.Button()
        Me.TopMenu.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TopMenu
        '
        Me.TopMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.TopMenu.Location = New System.Drawing.Point(0, 0)
        Me.TopMenu.Name = "TopMenu"
        Me.TopMenu.Size = New System.Drawing.Size(1264, 24)
        Me.TopMenu.TabIndex = 1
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
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(93, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'GameStart
        '
        Me.GameStart.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GameStart.Location = New System.Drawing.Point(870, 189)
        Me.GameStart.Name = "GameStart"
        Me.GameStart.Size = New System.Drawing.Size(337, 134)
        Me.GameStart.TabIndex = 2
        Me.GameStart.Text = "Game Start"
        Me.GameStart.UseVisualStyleBackColor = True
        '
        'EndShow
        '
        Me.EndShow.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EndShow.Location = New System.Drawing.Point(870, 379)
        Me.EndShow.Name = "EndShow"
        Me.EndShow.Size = New System.Drawing.Size(337, 275)
        Me.EndShow.TabIndex = 4
        Me.EndShow.Text = "End Show"
        Me.EndShow.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Otaku_of_Money.My.Resources.Resources.Otaku_of_Money
        Me.PictureBox1.Location = New System.Drawing.Point(30, 81)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(713, 529)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 5
        Me.PictureBox1.TabStop = False
        '
        'Opening
        '
        Me.Opening.Location = New System.Drawing.Point(870, 81)
        Me.Opening.Name = "Opening"
        Me.Opening.Size = New System.Drawing.Size(337, 91)
        Me.Opening.TabIndex = 6
        Me.Opening.Text = "Opening Theme"
        Me.Opening.UseVisualStyleBackColor = True
        '
        'EnterHost
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.Opening)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.EndShow)
        Me.Controls.Add(Me.GameStart)
        Me.Controls.Add(Me.TopMenu)
        Me.Name = "EnterHost"
        Me.Text = "Enter Host"
        Me.TopMenu.ResumeLayout(False)
        Me.TopMenu.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TopMenu As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GameStart As Button
    Friend WithEvents EndShow As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Opening As Button
End Class
