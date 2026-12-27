using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("usp_Report1_CustomerSearch");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("usp_Report2_CustomerSubscriptions");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT c.FirstName, c.LastName, p.Title, CONVERT(VARCHAR(10), s.EndDate, 104) AS EndDate " +
                                            "FROM Subscriptions s " +
                                            "JOIN Customers c ON c.CustomerID = s.CustomerID " +
                                            "JOIN Publications p ON p.PublicationID = s.PublicationID " +
                                            "WHERE s.Status = 'Active' AND s.EndDate >= CAST(GETDATE() AS DATE)");
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT p.Title, SUM(s.TotalPrice) AS Revenue " +
                                            "FROM Subscriptions s " +
                                            "JOIN Publications p ON p.PublicationID = s.PublicationID " +
                                            "WHERE s.Status = 'Active' " +
                                            "GROUP BY p.Title");
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport5_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT c.FirstName, c.LastName, c.Phone, p.Title, s.TotalPrice " +
                                            "FROM Subscriptions s " +
                                            "JOIN Customers c ON c.CustomerID = s.CustomerID " +
                                            "JOIN Publications p ON p.PublicationID = s.PublicationID " +
                                            "WHERE s.Status = 'Active' AND s.PaymentStatus = 'Unpaid'");
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dgvReport.DataSource;
            if (dt == null)
            {
                MessageBox.Show("Show a report first.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel files (*.xls)|*.xls";
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            string text = "";
            foreach (DataColumn col in dt.Columns)
            {
                text += col.ColumnName + "\t";
            }
            foreach (DataRow row in dt.Rows)
            {
                text += "\r\n" + string.Join("\t", row.ItemArray);
            }
            File.WriteAllText(sfd.FileName, text, Encoding.UTF8);
            MessageBox.Show("Report saved.");
        }
    }
}
