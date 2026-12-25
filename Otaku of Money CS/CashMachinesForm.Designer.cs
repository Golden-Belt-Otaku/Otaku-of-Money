namespace OtakuOfMoney
{
    partial class CashMachinesForm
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
            this.QuestionLabel = new System.Windows.Forms.Label();
            this.MachineGrid = new System.Windows.Forms.TableLayoutPanel();
            this.SuspendLayout();
            // 
            // QuestionLabel
            // 
            this.QuestionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.QuestionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionLabel.Location = new System.Drawing.Point(0, 0);
            this.QuestionLabel.Name = "QuestionLabel";
            this.QuestionLabel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.QuestionLabel.Size = new System.Drawing.Size(844, 112);
            this.QuestionLabel.TabIndex = 0;
            this.QuestionLabel.Text = "Turn";
            this.QuestionLabel.UseMnemonic = false;
            // 
            // MachineGrid
            // 
            this.MachineGrid.ColumnCount = 4;
            this.MachineGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.MachineGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.MachineGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.MachineGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.MachineGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MachineGrid.Location = new System.Drawing.Point(0, 112);
            this.MachineGrid.Name = "MachineGrid";
            this.MachineGrid.Padding = new System.Windows.Forms.Padding(4);
            this.MachineGrid.RowCount = 5;
            this.MachineGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.MachineGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.MachineGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.MachineGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.MachineGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.MachineGrid.Size = new System.Drawing.Size(844, 449);
            this.MachineGrid.TabIndex = 1;
            // 
            // CashMachinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 561);
            this.ControlBox = false;
            this.Controls.Add(this.MachineGrid);
            this.Controls.Add(this.QuestionLabel);
            this.Name = "CashMachinesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Cash Machines";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label QuestionLabel;
        private System.Windows.Forms.TableLayoutPanel MachineGrid;
    }
}
