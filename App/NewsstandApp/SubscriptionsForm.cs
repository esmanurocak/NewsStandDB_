using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class SubscriptionsForm : Form
    {
        int selectedID = 0;

        public SubscriptionsForm()
        {
            InitializeComponent();
        }

        private void SubscriptionsForm_Load(object sender, EventArgs e)
        {
            btnAdd.Enabled = Db.CanInsert;
            btnPaid.Enabled = Db.CanUpdate;
            btnCancel.Enabled = Db.CanUpdate;
            btnDelete.Enabled = Db.CanDelete;

            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "CustomerID";
            cmbCustomer.DataSource = Db.GetTable(new SqlCommand("SELECT CustomerID, FirstName + ' ' + LastName AS FullName FROM Customers"));

            cmbPublication.DisplayMember = "Title";
            cmbPublication.ValueMember = "PublicationID";
            cmbPublication.DataSource = Db.GetTable(new SqlCommand("SELECT PublicationID, Title FROM Publications"));

            cmbDuration.SelectedIndex = 0;
            LoadSubscriptions();
        }

        private void LoadSubscriptions()
        {
            dgvSubscriptions.DataSource = Db.GetTable(new SqlCommand("SELECT s.SubscriptionID, c.FirstName, c.LastName, p.Title, " +
                "s.StartDate, s.EndDate, s.TotalPrice, s.Status, s.PaymentStatus " +
                "FROM Subscriptions s " +
                "JOIN Customers c ON c.CustomerID = s.CustomerID " +
                "JOIN Publications p ON p.PublicationID = s.PublicationID"));
            selectedID = 0;
        }

        private void dgvSubscriptions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedID = (int)dgvSubscriptions.Rows[e.RowIndex].Cells["SubscriptionID"].Value;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) " +
                                            "VALUES (@CustomerID, @PublicationID, @StartDate, @DurationMonths)");
            cmd.Parameters.AddWithValue("@CustomerID", cmbCustomer.SelectedValue);
            cmd.Parameters.AddWithValue("@PublicationID", cmbPublication.SelectedValue);
            cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);
            cmd.Parameters.AddWithValue("@DurationMonths", cmbDuration.Text);
            Db.Execute(cmd);
            LoadSubscriptions();
        }

        private void btnPaid_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Subscriptions SET PaymentStatus = 'Paid' WHERE SubscriptionID = @SubscriptionID");
            cmd.Parameters.AddWithValue("@SubscriptionID", selectedID);
            Db.Execute(cmd);
            LoadSubscriptions();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Subscriptions SET Status = 'Cancelled' WHERE SubscriptionID = @SubscriptionID");
            cmd.Parameters.AddWithValue("@SubscriptionID", selectedID);
            Db.Execute(cmd);
            LoadSubscriptions();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("usp_DeleteSubscription");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SubscriptionID", selectedID);
            Db.Execute(cmd);
            LoadSubscriptions();
        }
    }
}
