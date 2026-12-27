namespace NewsstandApp
{
    partial class SubscriptionsForm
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
            this.dgvSubscriptions = new System.Windows.Forms.DataGridView();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblPublication = new System.Windows.Forms.Label();
            this.cmbPublication = new System.Windows.Forms.ComboBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cmbDuration = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnPaid = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubscriptions)).BeginInit();
            this.SuspendLayout();
            //
            // dgvSubscriptions
            //
            this.dgvSubscriptions.Location = new System.Drawing.Point(20, 20);
            this.dgvSubscriptions.Name = "dgvSubscriptions";
            this.dgvSubscriptions.Size = new System.Drawing.Size(760, 260);
            this.dgvSubscriptions.TabIndex = 0;
            this.dgvSubscriptions.AllowUserToAddRows = false;
            this.dgvSubscriptions.AllowUserToDeleteRows = false;
            this.dgvSubscriptions.ReadOnly = true;
            this.dgvSubscriptions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSubscriptions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubscriptions.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSubscriptions_CellClick);
            //
            // lblCustomer
            //
            this.lblCustomer.Location = new System.Drawing.Point(20, 304);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(90, 15);
            this.lblCustomer.TabIndex = 1;
            this.lblCustomer.Text = "Customer";
            //
            // cmbCustomer
            //
            this.cmbCustomer.Location = new System.Drawing.Point(120, 300);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(220, 21);
            this.cmbCustomer.TabIndex = 2;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // lblPublication
            //
            this.lblPublication.Location = new System.Drawing.Point(20, 334);
            this.lblPublication.Name = "lblPublication";
            this.lblPublication.Size = new System.Drawing.Size(90, 15);
            this.lblPublication.TabIndex = 3;
            this.lblPublication.Text = "Publication";
            //
            // cmbPublication
            //
            this.cmbPublication.Location = new System.Drawing.Point(120, 330);
            this.cmbPublication.Name = "cmbPublication";
            this.cmbPublication.Size = new System.Drawing.Size(220, 21);
            this.cmbPublication.TabIndex = 4;
            this.cmbPublication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // lblStartDate
            //
            this.lblStartDate.Location = new System.Drawing.Point(20, 364);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(90, 15);
            this.lblStartDate.TabIndex = 5;
            this.lblStartDate.Text = "Start date";
            //
            // dtpStartDate
            //
            this.dtpStartDate.Location = new System.Drawing.Point(120, 360);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(220, 20);
            this.dtpStartDate.TabIndex = 6;
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            //
            // lblDuration
            //
            this.lblDuration.Location = new System.Drawing.Point(20, 394);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(90, 15);
            this.lblDuration.TabIndex = 7;
            this.lblDuration.Text = "Months";
            //
            // cmbDuration
            //
            this.cmbDuration.Location = new System.Drawing.Point(120, 390);
            this.cmbDuration.Name = "cmbDuration";
            this.cmbDuration.Size = new System.Drawing.Size(220, 21);
            this.cmbDuration.TabIndex = 8;
            this.cmbDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDuration.Items.AddRange(new object[] { "1", "3", "6", "12" });
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(460, 300);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(140, 30);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnPaid
            //
            this.btnPaid.Location = new System.Drawing.Point(460, 340);
            this.btnPaid.Name = "btnPaid";
            this.btnPaid.Size = new System.Drawing.Size(140, 30);
            this.btnPaid.TabIndex = 10;
            this.btnPaid.Text = "Mark as Paid";
            this.btnPaid.UseVisualStyleBackColor = true;
            this.btnPaid.Click += new System.EventHandler(this.btnPaid_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(620, 300);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(140, 30);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(620, 340);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(140, 30);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // SubscriptionsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 430);
            this.Controls.Add(this.dgvSubscriptions);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.cmbCustomer);
            this.Controls.Add(this.lblPublication);
            this.Controls.Add(this.cmbPublication);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.cmbDuration);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnPaid);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDelete);
            this.Name = "SubscriptionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Subscriptions";
            this.Load += new System.EventHandler(this.SubscriptionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubscriptions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSubscriptions;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblPublication;
        private System.Windows.Forms.ComboBox cmbPublication;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.ComboBox cmbDuration;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnPaid;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDelete;
    }
}
