namespace OtakuOfMoney
{
    partial class CashMachineForm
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
            this.components = new System.ComponentModel.Container();
            this.MachineName = new System.Windows.Forms.Label();
            this.CashMachine = new System.Windows.Forms.Label();
            this.BankedYen = new System.Windows.Forms.Label();
            this.Banked = new System.Windows.Forms.Label();
            this.Status = new System.Windows.Forms.Label();
            this.MasterButton = new System.Windows.Forms.Button();
            this.WrongMachineButton = new System.Windows.Forms.Button();
            this.MoneyClock = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // MachineName
            // 
            this.MachineName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MachineName.Location = new System.Drawing.Point(12, 9);
            this.MachineName.Name = "MachineName";
            this.MachineName.Size = new System.Drawing.Size(600, 40);
            this.MachineName.TabIndex = 0;
            this.MachineName.Text = "1. Cash Machine";
            this.MachineName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CashMachine
            // 
            this.CashMachine.Font = new System.Drawing.Font("Microsoft Sans Serif", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashMachine.Location = new System.Drawing.Point(12, 55);
            this.CashMachine.Name = "CashMachine";
            this.CashMachine.Size = new System.Drawing.Size(600, 100);
            this.CashMachine.TabIndex = 1;
            this.CashMachine.Text = "¥0";
            this.CashMachine.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BankedYen
            // 
            this.BankedYen.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BankedYen.Location = new System.Drawing.Point(12, 165);
            this.BankedYen.Name = "BankedYen";
            this.BankedYen.Size = new System.Drawing.Size(295, 45);
            this.BankedYen.TabIndex = 2;
            this.BankedYen.Text = "Banked:";
            this.BankedYen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BankedYen.Visible = false;
            // 
            // Banked
            // 
            this.Banked.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Banked.Location = new System.Drawing.Point(313, 165);
            this.Banked.Name = "Banked";
            this.Banked.Size = new System.Drawing.Size(299, 45);
            this.Banked.TabIndex = 3;
            this.Banked.Text = "¥0";
            this.Banked.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Banked.Visible = false;
            // 
            // Status
            // 
            this.Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Status.Location = new System.Drawing.Point(12, 218);
            this.Status.Name = "Status";
            this.Status.Size = new System.Drawing.Size(600, 46);
            this.Status.TabIndex = 4;
            this.Status.Text = "Status";
            this.Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MasterButton
            // 
            this.MasterButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MasterButton.Location = new System.Drawing.Point(62, 274);
            this.MasterButton.Name = "MasterButton";
            this.MasterButton.Size = new System.Drawing.Size(500, 110);
            this.MasterButton.TabIndex = 5;
            this.MasterButton.Text = "Start";
            this.MasterButton.UseVisualStyleBackColor = true;
            this.MasterButton.Click += new System.EventHandler(this.MasterButton_Click);
            // 
            // WrongMachineButton
            // 
            this.WrongMachineButton.Location = new System.Drawing.Point(197, 396);
            this.WrongMachineButton.Name = "WrongMachineButton";
            this.WrongMachineButton.Size = new System.Drawing.Size(230, 30);
            this.WrongMachineButton.TabIndex = 6;
            this.WrongMachineButton.Text = "Wrong machine - go back";
            this.WrongMachineButton.UseVisualStyleBackColor = true;
            this.WrongMachineButton.Click += new System.EventHandler(this.WrongMachineButton_Click);
            // 
            // MoneyClock
            // 
            this.MoneyClock.Interval = 1000;
            this.MoneyClock.Tick += new System.EventHandler(this.MoneyClock_Tick);
            // 
            // CashMachineForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 438);
            this.ControlBox = false;
            this.Controls.Add(this.WrongMachineButton);
            this.Controls.Add(this.MasterButton);
            this.Controls.Add(this.Status);
            this.Controls.Add(this.Banked);
            this.Controls.Add(this.BankedYen);
            this.Controls.Add(this.CashMachine);
            this.Controls.Add(this.MachineName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "CashMachineForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Cash Machine";
            this.Load += new System.EventHandler(this.CashMachineForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label MachineName;
        private System.Windows.Forms.Label CashMachine;
        private System.Windows.Forms.Label BankedYen;
        private System.Windows.Forms.Label Banked;
        private System.Windows.Forms.Label Status;
        private System.Windows.Forms.Button WrongMachineButton;
        private System.Windows.Forms.Button MasterButton;
        private System.Windows.Forms.Timer MoneyClock;
    }
}
