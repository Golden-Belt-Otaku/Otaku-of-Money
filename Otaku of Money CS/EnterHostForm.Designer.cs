namespace OtakuOfMoney
{
    partial class EnterHostForm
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
            this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Opening = new System.Windows.Forms.Button();
            this.StopTheme = new System.Windows.Forms.Button();
            this.GameStart = new System.Windows.Forms.Button();
            this.LoadData = new System.Windows.Forms.Button();
            this.EndShow = new System.Windows.Forms.Button();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.TopMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // TopMenu
            // 
            this.TopMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileToolStripMenuItem});
            this.TopMenu.Location = new System.Drawing.Point(0, 0);
            this.TopMenu.Name = "TopMenu";
            this.TopMenu.Size = new System.Drawing.Size(1264, 24);
            this.TopMenu.TabIndex = 0;
            this.TopMenu.Text = "MenuStrip1";
            // 
            // FileToolStripMenuItem
            // 
            this.FileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ExitToolStripMenuItem});
            this.FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            this.FileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.FileToolStripMenuItem.Text = "File";
            // 
            // ExitToolStripMenuItem
            // 
            this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            this.ExitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.ExitToolStripMenuItem.Text = "Exit";
            this.ExitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // Opening
            // 
            this.Opening.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Opening.Location = new System.Drawing.Point(870, 46);
            this.Opening.Name = "Opening";
            this.Opening.Size = new System.Drawing.Size(337, 110);
            this.Opening.TabIndex = 1;
            this.Opening.Text = "Opening Theme";
            this.Opening.UseVisualStyleBackColor = true;
            this.Opening.Click += new System.EventHandler(this.Opening_Click);
            // 
            // StopTheme
            // 
            this.StopTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StopTheme.Location = new System.Drawing.Point(870, 162);
            this.StopTheme.Name = "StopTheme";
            this.StopTheme.Size = new System.Drawing.Size(337, 40);
            this.StopTheme.TabIndex = 2;
            this.StopTheme.Text = "Stop Theme";
            this.StopTheme.UseVisualStyleBackColor = true;
            this.StopTheme.Click += new System.EventHandler(this.StopTheme_Click);
            // 
            // GameStart
            // 
            this.GameStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GameStart.Location = new System.Drawing.Point(870, 226);
            this.GameStart.Name = "GameStart";
            this.GameStart.Size = new System.Drawing.Size(337, 134);
            this.GameStart.TabIndex = 3;
            this.GameStart.Text = "Game Start";
            this.GameStart.UseVisualStyleBackColor = true;
            this.GameStart.Click += new System.EventHandler(this.GameStart_Click);
            // 
            // LoadData
            // 
            this.LoadData.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoadData.Location = new System.Drawing.Point(870, 384);
            this.LoadData.Name = "LoadData";
            this.LoadData.Size = new System.Drawing.Size(337, 90);
            this.LoadData.TabIndex = 4;
            this.LoadData.Text = "Load New Machines and Questions";
            this.LoadData.UseVisualStyleBackColor = true;
            this.LoadData.Click += new System.EventHandler(this.LoadData_Click);
            // 
            // EndShow
            // 
            this.EndShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EndShow.Location = new System.Drawing.Point(870, 498);
            this.EndShow.Name = "EndShow";
            this.EndShow.Size = new System.Drawing.Size(337, 134);
            this.EndShow.TabIndex = 5;
            this.EndShow.Text = "End Show";
            this.EndShow.UseVisualStyleBackColor = true;
            this.EndShow.Click += new System.EventHandler(this.EndShow_Click);
            // 
            // PictureBox1
            // 
            this.PictureBox1.Location = new System.Drawing.Point(31, 46);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(790, 586);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBox1.TabIndex = 6;
            this.PictureBox1.TabStop = false;
            // 
            // EnterHostForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.PictureBox1);
            this.Controls.Add(this.EndShow);
            this.Controls.Add(this.LoadData);
            this.Controls.Add(this.GameStart);
            this.Controls.Add(this.StopTheme);
            this.Controls.Add(this.Opening);
            this.Controls.Add(this.TopMenu);
            this.MainMenuStrip = this.TopMenu;
            this.Name = "EnterHostForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Enter Host";
            this.Load += new System.EventHandler(this.EnterHostForm_Load);
            this.TopMenu.ResumeLayout(false);
            this.TopMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip TopMenu;
        private System.Windows.Forms.ToolStripMenuItem FileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitToolStripMenuItem;
        private System.Windows.Forms.Button Opening;
        private System.Windows.Forms.Button StopTheme;
        private System.Windows.Forms.Button GameStart;
        private System.Windows.Forms.Button LoadData;
        private System.Windows.Forms.Button EndShow;
        private System.Windows.Forms.PictureBox PictureBox1;
    }
}
