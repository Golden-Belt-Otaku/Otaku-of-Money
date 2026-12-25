namespace OtakuOfMoney
{
    partial class WelcomeForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.TopMenu = new System.Windows.Forms.MenuStrip();
            this.FileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LoadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RegularGameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AudienceGameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.OpeningScreen = new System.Windows.Forms.Button();
            this.Audience = new System.Windows.Forms.Button();
            this.ExitButton = new System.Windows.Forms.Button();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.TopMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // TopMenu
            // 
            this.TopMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileToolStripMenuItem,
            this.AboutToolStripMenuItem});
            this.TopMenu.Location = new System.Drawing.Point(0, 0);
            this.TopMenu.Name = "TopMenu";
            this.TopMenu.Size = new System.Drawing.Size(1264, 24);
            this.TopMenu.TabIndex = 0;
            this.TopMenu.Text = "MenuStrip1";
            // 
            // FileToolStripMenuItem
            // 
            this.FileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LoadToolStripMenuItem,
            this.ExitToolStripMenuItem});
            this.FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            this.FileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.FileToolStripMenuItem.Text = "File";
            // 
            // LoadToolStripMenuItem
            // 
            this.LoadToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.RegularGameToolStripMenuItem,
            this.AudienceGameToolStripMenuItem});
            this.LoadToolStripMenuItem.Name = "LoadToolStripMenuItem";
            this.LoadToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.LoadToolStripMenuItem.Text = "Load";
            // 
            // RegularGameToolStripMenuItem
            // 
            this.RegularGameToolStripMenuItem.Name = "RegularGameToolStripMenuItem";
            this.RegularGameToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.RegularGameToolStripMenuItem.Text = "Regular Game";
            this.RegularGameToolStripMenuItem.Click += new System.EventHandler(this.RegularGameToolStripMenuItem_Click);
            // 
            // AudienceGameToolStripMenuItem
            // 
            this.AudienceGameToolStripMenuItem.Name = "AudienceGameToolStripMenuItem";
            this.AudienceGameToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.AudienceGameToolStripMenuItem.Text = "Audience Game";
            this.AudienceGameToolStripMenuItem.Click += new System.EventHandler(this.AudienceGameToolStripMenuItem_Click);
            // 
            // ExitToolStripMenuItem
            // 
            this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            this.ExitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.ExitToolStripMenuItem.Text = "Exit";
            this.ExitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // AboutToolStripMenuItem
            // 
            this.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem";
            this.AboutToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            this.AboutToolStripMenuItem.Text = "About";
            this.AboutToolStripMenuItem.Click += new System.EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // OpeningScreen
            // 
            this.OpeningScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpeningScreen.Location = new System.Drawing.Point(818, 46);
            this.OpeningScreen.Name = "OpeningScreen";
            this.OpeningScreen.Size = new System.Drawing.Size(390, 152);
            this.OpeningScreen.TabIndex = 1;
            this.OpeningScreen.Text = "Load Data and Opening Screen";
            this.OpeningScreen.UseVisualStyleBackColor = true;
            this.OpeningScreen.Click += new System.EventHandler(this.OpeningScreen_Click);
            // 
            // Audience
            // 
            this.Audience.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Audience.Location = new System.Drawing.Point(818, 221);
            this.Audience.Name = "Audience";
            this.Audience.Size = new System.Drawing.Size(390, 162);
            this.Audience.TabIndex = 2;
            this.Audience.Text = "Audience Game";
            this.Audience.UseVisualStyleBackColor = true;
            this.Audience.Click += new System.EventHandler(this.Audience_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.Location = new System.Drawing.Point(818, 413);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(390, 162);
            this.ExitButton.TabIndex = 3;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // PictureBox1
            // 
            this.PictureBox1.Location = new System.Drawing.Point(31, 46);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(713, 529);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBox1.TabIndex = 4;
            this.PictureBox1.TabStop = false;
            // 
            // WelcomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.PictureBox1);
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.Audience);
            this.Controls.Add(this.OpeningScreen);
            this.Controls.Add(this.TopMenu);
            this.MainMenuStrip = this.TopMenu;
            this.Name = "WelcomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Welcome";
            this.TopMenu.ResumeLayout(false);
            this.TopMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip TopMenu;
        private System.Windows.Forms.ToolStripMenuItem FileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem LoadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem RegularGameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AudienceGameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AboutToolStripMenuItem;
        private System.Windows.Forms.Button OpeningScreen;
        private System.Windows.Forms.Button Audience;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.PictureBox PictureBox1;
    }
}
