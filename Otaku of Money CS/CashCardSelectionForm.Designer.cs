namespace OtakuOfMoney
{
    partial class CashCardSelectionForm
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
            this.Card1 = new System.Windows.Forms.Button();
            this.Card2 = new System.Windows.Forms.Button();
            this.Card3 = new System.Windows.Forms.Button();
            this.TargetYen = new System.Windows.Forms.Label();
            this.Target = new System.Windows.Forms.Label();
            this.NextScreenButton = new System.Windows.Forms.Button();
            this.TopMenu.SuspendLayout();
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
            // Card1
            // 
            this.Card1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Card1.Location = new System.Drawing.Point(77, 340);
            this.Card1.Name = "Card1";
            this.Card1.Size = new System.Drawing.Size(309, 142);
            this.Card1.TabIndex = 1;
            this.Card1.Text = "Card 1";
            this.Card1.UseVisualStyleBackColor = true;
            this.Card1.Click += new System.EventHandler(this.Card1_Click);
            // 
            // Card2
            // 
            this.Card2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Card2.Location = new System.Drawing.Point(467, 340);
            this.Card2.Name = "Card2";
            this.Card2.Size = new System.Drawing.Size(309, 142);
            this.Card2.TabIndex = 2;
            this.Card2.Text = "Card 2";
            this.Card2.UseVisualStyleBackColor = true;
            this.Card2.Click += new System.EventHandler(this.Card2_Click);
            // 
            // Card3
            // 
            this.Card3.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Card3.Location = new System.Drawing.Point(865, 340);
            this.Card3.Name = "Card3";
            this.Card3.Size = new System.Drawing.Size(309, 142);
            this.Card3.TabIndex = 3;
            this.Card3.Text = "Card 3";
            this.Card3.UseVisualStyleBackColor = true;
            this.Card3.Click += new System.EventHandler(this.Card3_Click);
            // 
            // TargetYen
            // 
            this.TargetYen.AutoSize = true;
            this.TargetYen.Font = new System.Drawing.Font("Microsoft Sans Serif", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TargetYen.Location = new System.Drawing.Point(305, 89);
            this.TargetYen.Name = "TargetYen";
            this.TargetYen.Size = new System.Drawing.Size(280, 91);
            this.TargetYen.TabIndex = 4;
            this.TargetYen.Text = "Target:";
            this.TargetYen.Visible = false;
            // 
            // Target
            // 
            this.Target.AutoSize = true;
            this.Target.Font = new System.Drawing.Font("Microsoft Sans Serif", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Target.Location = new System.Drawing.Point(610, 89);
            this.Target.Name = "Target";
            this.Target.Size = new System.Drawing.Size(125, 91);
            this.Target.TabIndex = 5;
            this.Target.Text = "¥0";
            this.Target.Visible = false;
            // 
            // NextScreenButton
            // 
            this.NextScreenButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NextScreenButton.Location = new System.Drawing.Point(467, 521);
            this.NextScreenButton.Name = "NextScreenButton";
            this.NextScreenButton.Size = new System.Drawing.Size(309, 138);
            this.NextScreenButton.TabIndex = 6;
            this.NextScreenButton.Text = "Reveal Cash Machines";
            this.NextScreenButton.UseVisualStyleBackColor = true;
            this.NextScreenButton.Visible = false;
            this.NextScreenButton.Click += new System.EventHandler(this.NextScreenButton_Click);
            // 
            // CashCardSelectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.NextScreenButton);
            this.Controls.Add(this.Target);
            this.Controls.Add(this.TargetYen);
            this.Controls.Add(this.Card3);
            this.Controls.Add(this.Card2);
            this.Controls.Add(this.Card1);
            this.Controls.Add(this.TopMenu);
            this.MainMenuStrip = this.TopMenu;
            this.Name = "CashCardSelectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cash Card Selection";
            this.Load += new System.EventHandler(this.CashCardSelectionForm_Load);
            this.TopMenu.ResumeLayout(false);
            this.TopMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip TopMenu;
        private System.Windows.Forms.ToolStripMenuItem FileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitToolStripMenuItem;
        private System.Windows.Forms.Button Card1;
        private System.Windows.Forms.Button Card2;
        private System.Windows.Forms.Button Card3;
        private System.Windows.Forms.Label TargetYen;
        private System.Windows.Forms.Label Target;
        private System.Windows.Forms.Button NextScreenButton;
    }
}
