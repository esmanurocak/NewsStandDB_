using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class CustomersForm : Form
    {
        int selectedID = 0;

        public CustomersForm()
        {
            InitializeComponent();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            btnAdd.Enabled = Db.CanInsert;
            btnImport.Enabled = Db.CanInsert;
            btnUpdate.Enabled = Db.CanUpdate;
            btnDelete.Enabled = Db.CanDelete;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            dgvCustomers.DataSource = Db.GetTable(new SqlCommand("SELECT * FROM Customers"));
            selectedID = 0;
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            selectedID = (int)row.Cells["CustomerID"].Value;
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text == "" || txtLastName.Text == "" || txtPhone.Text == "" || txtAddress.Text == "")
            {
                MessageBox.Show("Only email can be empty.");
                return;
            }

            SqlCommand cmd = new SqlCommand("INSERT INTO Customers (FirstName, LastName, Phone, Email, Address) " +
                                            "VALUES (@FirstName, @LastName, @Phone, @Email, @Address)");
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
            Db.Execute(cmd);
            LoadCustomers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text == "" || txtLastName.Text == "" || txtPhone.Text == "" || txtAddress.Text == "")
            {
                MessageBox.Show("Only email can be empty.");
                return;
            }

            SqlCommand cmd = new SqlCommand("UPDATE Customers SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, " +
                                            "Email = @Email, Address = @Address WHERE CustomerID = @CustomerID");
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@CustomerID", selectedID);
            Db.Execute(cmd);
            LoadCustomers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("usp_DeleteCustomer");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerID", selectedID);
            Db.Execute(cmd);
            LoadCustomers();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv";
            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            int added = 0;
            string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
            SqlConnection con = Db.Connect();
            con.Open();
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    string[] p = lines[i].Split(';');
                    SqlCommand cmd = new SqlCommand("INSERT INTO Customers (FirstName, LastName, Phone, Email, Address) " +
                                                    "VALUES (@FirstName, @LastName, @Phone, @Email, @Address)", con);
                    cmd.Parameters.AddWithValue("@FirstName", p[0]);
                    cmd.Parameters.AddWithValue("@LastName", p[1]);
                    cmd.Parameters.AddWithValue("@Phone", p[2]);
                    cmd.Parameters.AddWithValue("@Email", p[3]);
                    cmd.Parameters.AddWithValue("@Address", p[4]);
                    cmd.ExecuteNonQuery();
                    added++;
                }
                catch
                {
                }
            }
            con.Close();

            MessageBox.Show(added + " customers imported.");
            LoadCustomers();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            DataTable dt = Db.GetTable(new SqlCommand("SELECT * FROM Customers"));
            string text = "FirstName;LastName;Phone;Email;Address\r\n";
            foreach (DataRow row in dt.Rows)
            {
                text += row["FirstName"] + ";" + row["LastName"] + ";" + row["Phone"] + ";" + row["Email"] + ";" + row["Address"] + "\r\n";
            }
            File.WriteAllText(sfd.FileName, text, Encoding.UTF8);
            MessageBox.Show("Customers exported.");
        }
    }
}
