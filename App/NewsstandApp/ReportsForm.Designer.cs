namespace NewsstandApp
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.btnReport1 = new System.Windows.Forms.Button();
            this.btnReport2 = new System.Windows.Forms.Button();
            this.btnReport3 = new System.Windows.Forms.Button();
            this.btnReport4 = new System.Windows.Forms.Button();
            this.btnReport5 = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            //
            // lblFirstName
            //
            this.lblFirstName.Location = new System.Drawing.Point(20, 24);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(70, 15);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "First name";
            //
            // txtFirstName
            //
            this.txtFirstName.Location = new System.Drawing.Point(95, 20);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(160, 20);
            this.txtFirstName.TabIndex = 1;
            //
            // lblLastName
            //
            this.lblLastName.Location = new System.Drawing.Point(280, 24);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(70, 15);
            this.lblLastName.TabIndex = 2;
            this.lblLastName.Text = "Last name";
            //
            // txtLastName
            //
            this.txtLastName.Location = new System.Drawing.Point(355, 20);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(160, 20);
            this.txtLastName.TabIndex = 3;
            //
            // btnReport1
            //
            this.btnReport1.Location = new System.Drawing.Point(20, 55);
            this.btnReport1.Name = "btnReport1";
            this.btnReport1.Size = new System.Drawing.Size(144, 30);
            this.btnReport1.TabIndex = 4;
            this.btnReport1.Text = "Customer Search";
            this.btnReport1.UseVisualStyleBackColor = true;
            this.btnReport1.Click += new System.EventHandler(this.btnReport1_Click);
            //
            // btnReport2
            //
            this.btnReport2.Location = new System.Drawing.Point(174, 55);
            this.btnReport2.Name = "btnReport2";
            this.btnReport2.Size = new System.Drawing.Size(144, 30);
            this.btnReport2.TabIndex = 5;
            this.btnReport2.Text = "Customer Subscriptions";
            this.btnReport2.UseVisualStyleBackColor = true;
            this.btnReport2.Click += new System.EventHandler(this.btnReport2_Click);
            //
            // btnReport3
            //
            this.btnReport3.Location = new System.Drawing.Point(328, 55);
            this.btnReport3.Name = "btnReport3";
            this.btnReport3.Size = new System.Drawing.Size(144, 30);
            this.btnReport3.TabIndex = 6;
            this.btnReport3.Text = "Active Subscriptions";
            this.btnReport3.UseVisualStyleBackColor = true;
            this.btnReport3.Click += new System.EventHandler(this.btnReport3_Click);
            //
            // btnReport4
            //
            this.btnReport4.Location = new System.Drawing.Point(482, 55);
            this.btnReport4.Name = "btnReport4";
            this.btnReport4.Size = new System.Drawing.Size(144, 30);
            this.btnReport4.TabIndex = 7;
            this.btnReport4.Text = "Revenue";
            this.btnReport4.UseVisualStyleBackColor = true;
            this.btnReport4.Click += new System.EventHandler(this.btnReport4_Click);
            //
            // btnReport5
            //
            this.btnReport5.Location = new System.Drawing.Point(636, 55);
            this.btnReport5.Name = "btnReport5";
            this.btnReport5.Size = new System.Drawing.Size(144, 30);
            this.btnReport5.TabIndex = 8;
            this.btnReport5.Text = "Unpaid";
            this.btnReport5.UseVisualStyleBackColor = true;
            this.btnReport5.Click += new System.EventHandler(this.btnReport5_Click);
            //
            // dgvReport
            //
            this.dgvReport.Location = new System.Drawing.Point(20, 100);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(760, 300);
            this.dgvReport.TabIndex = 9;
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(640, 415);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 30);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save as Excel";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // ReportsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.btnReport1);
            this.Controls.Add(this.btnReport2);
            this.Controls.Add(this.btnReport3);
            this.Controls.Add(this.btnReport4);
            this.Controls.Add(this.btnReport5);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.btnSave);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Button btnReport1;
        private System.Windows.Forms.Button btnReport2;
        private System.Windows.Forms.Button btnReport3;
        private System.Windows.Forms.Button btnReport4;
        private System.Windows.Forms.Button btnReport5;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnSave;
    }
}
