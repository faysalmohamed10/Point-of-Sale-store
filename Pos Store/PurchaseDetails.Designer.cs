namespace Pos_Store
{
    partial class PurchaseDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.clodebtn = new System.Windows.Forms.Button();
            this.dgvPurchaseDetails = new System.Windows.Forms.DataGridView();
            this.cmbPurchaseID = new System.Windows.Forms.ComboBox();
            this.blackbtn = new System.Windows.Forms.Button();
            this.loadbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkOrchid;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1046, 89);
            this.panel2.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(536, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(338, 46);
            this.label5.TabIndex = 13;
            this.label5.Text = "Purchase Details";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.clodebtn);
            this.panel1.Controls.Add(this.dgvPurchaseDetails);
            this.panel1.Controls.Add(this.cmbPurchaseID);
            this.panel1.Controls.Add(this.blackbtn);
            this.panel1.Controls.Add(this.loadbtn);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 110);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1290, 586);
            this.panel1.TabIndex = 7;
            // 
            // clodebtn
            // 
            this.clodebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.clodebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clodebtn.Location = new System.Drawing.Point(408, 469);
            this.clodebtn.Name = "clodebtn";
            this.clodebtn.Size = new System.Drawing.Size(182, 83);
            this.clodebtn.TabIndex = 16;
            this.clodebtn.Text = "close";
            this.clodebtn.UseVisualStyleBackColor = false;
            this.clodebtn.Click += new System.EventHandler(this.clodebtn_Click);
            // 
            // dgvPurchaseDetails
            // 
            this.dgvPurchaseDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseDetails.Location = new System.Drawing.Point(41, 116);
            this.dgvPurchaseDetails.Name = "dgvPurchaseDetails";
            this.dgvPurchaseDetails.RowHeadersWidth = 62;
            this.dgvPurchaseDetails.RowTemplate.Height = 28;
            this.dgvPurchaseDetails.Size = new System.Drawing.Size(916, 298);
            this.dgvPurchaseDetails.TabIndex = 15;
            // 
            // cmbPurchaseID
            // 
            this.cmbPurchaseID.FormattingEnabled = true;
            this.cmbPurchaseID.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9"});
            this.cmbPurchaseID.Location = new System.Drawing.Point(227, 40);
            this.cmbPurchaseID.Name = "cmbPurchaseID";
            this.cmbPurchaseID.Size = new System.Drawing.Size(259, 28);
            this.cmbPurchaseID.TabIndex = 14;
            // 
            // blackbtn
            // 
            this.blackbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.blackbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.blackbtn.Location = new System.Drawing.Point(662, 469);
            this.blackbtn.Name = "blackbtn";
            this.blackbtn.Size = new System.Drawing.Size(182, 83);
            this.blackbtn.TabIndex = 12;
            this.blackbtn.Text = "Back";
            this.blackbtn.UseVisualStyleBackColor = false;
            // 
            // loadbtn
            // 
            this.loadbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.loadbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadbtn.Location = new System.Drawing.Point(173, 469);
            this.loadbtn.Name = "loadbtn";
            this.loadbtn.Size = new System.Drawing.Size(182, 83);
            this.loadbtn.TabIndex = 2;
            this.loadbtn.Text = "Load";
            this.loadbtn.UseVisualStyleBackColor = false;
            this.loadbtn.Click += new System.EventHandler(this.loadbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(93, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Purchase";
            // 
            // PurchaseDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1046, 708);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "PurchaseDetails";
            this.Text = "PurchaseDetails";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbPurchaseID;
        private System.Windows.Forms.Button blackbtn;
        private System.Windows.Forms.Button loadbtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvPurchaseDetails;
        private System.Windows.Forms.Button clodebtn;
    }
}