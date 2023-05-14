<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Welcome
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TopMenu = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LoadToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegularGameToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AudienceGameToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpeningScreen = New System.Windows.Forms.Button()
        Me.ExitButton = New System.Windows.Forms.Button()
        Me.CashMachine = New System.Windows.Forms.OpenFileDialog()
        Me.Money = New System.Windows.Forms.OpenFileDialog()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Audience = New System.Windows.Forms.Button()
        Me.TopMenu.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TopMenu
        '
        Me.TopMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.AboutToolStripMenuItem})
        Me.TopMenu.Location = New System.Drawing.Point(0, 0)
        Me.TopMenu.Name = "TopMenu"
        Me.TopMenu.Size = New System.Drawing.Size(1264, 24)
        Me.TopMenu.TabIndex = 0
        Me.TopMenu.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LoadToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'LoadToolStripMenuItem
        '
        Me.LoadToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegularGameToolStripMenuItem, Me.AudienceGameToolStripMenuItem})
        Me.LoadToolStripMenuItem.Name = "LoadToolStripMenuItem"
        Me.LoadToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.LoadToolStripMenuItem.Text = "Load"
        '
        'RegularGameToolStripMenuItem
        '
        Me.RegularGameToolStripMenuItem.Name = "RegularGameToolStripMenuItem"
        Me.RegularGameToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.RegularGameToolStripMenuItem.Text = "Regular Game"
        '
        'AudienceGameToolStripMenuItem
        '
        Me.AudienceGameToolStripMenuItem.Name = "AudienceGameToolStripMenuItem"
        Me.AudienceGameToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.AudienceGameToolStripMenuItem.Text = "Audience Game"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(52, 20)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'OpeningScreen
        '
        Me.OpeningScreen.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OpeningScreen.Location = New System.Drawing.Point(818, 46)
        Me.OpeningScreen.Name = "OpeningScreen"
        Me.OpeningScreen.Size = New System.Drawing.Size(390, 152)
        Me.OpeningScreen.TabIndex = 1
        Me.OpeningScreen.Text = "Load Data and Opening Screen"
        Me.OpeningScreen.UseVisualStyleBackColor = True
        '
        'ExitButton
        '
        Me.ExitButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExitButton.Location = New System.Drawing.Point(818, 413)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(390, 162)
        Me.ExitButton.TabIndex = 2
        Me.ExitButton.Text = "Exit"
        Me.ExitButton.UseVisualStyleBackColor = True
        '
        'CashMachine
        '
        Me.CashMachine.FileName = "Cash Machines"
        Me.CashMachine.Title = "Cash Machine Names"
        '
        'Money
        '
        Me.Money.FileName = "Cash Machines 1"
        Me.Money.Title = "Cash Machine Amounts"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Otaku_of_Money.My.Resources.Resources.Otaku_of_Money
        Me.PictureBox1.Location = New System.Drawing.Point(31, 46)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(713, 529)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'Audience
        '
        Me.Audience.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Audience.Location = New System.Drawing.Point(818, 221)
        Me.Audience.Name = "Audience"
        Me.Audience.Size = New System.Drawing.Size(390, 162)
        Me.Audience.TabIndex = 4
        Me.Audience.Text = "Audience Game"
        Me.Audience.UseVisualStyleBackColor = True
        '
        'Welcome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 681)
        Me.Controls.Add(Me.Audience)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.ExitButton)
        Me.Controls.Add(Me.OpeningScreen)
        Me.Controls.Add(Me.TopMenu)
        Me.MainMenuStrip = Me.TopMenu
        Me.Name = "Welcome"
        Me.Text = "Welcome"
        Me.TopMenu.ResumeLayout(False)
        Me.TopMenu.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TopMenu As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpeningScreen As Button
    Friend WithEvents ExitButton As Button
    Friend WithEvents LoadToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CashMachine As OpenFileDialog
    Friend WithEvents Money As OpenFileDialog
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RegularGameToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AudienceGameToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Audience As Button
End Class
