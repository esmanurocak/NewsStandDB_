using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class UsersForm : Form
    {
        int selectedID = 0;

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = Db.GetTable(new SqlCommand("SELECT * FROM Users"));
            selectedID = 0;
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            selectedID = (int)row.Cells["UserID"].Value;
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = row.Cells["Password"].Value.ToString();
            chkRead.Checked = (bool)row.Cells["CanRead"].Value;
            chkInsert.Checked = (bool)row.Cells["CanInsert"].Value;
            chkUpdate.Checked = (bool)row.Cells["CanUpdate"].Value;
            chkDelete.Checked = (bool)row.Cells["CanDelete"].Value;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Enter a username and a password.");
                return;
            }

            SqlCommand cmd = new SqlCommand("INSERT INTO Users (Username, Password, CanRead, CanInsert, CanUpdate, CanDelete) " +
                                            "VALUES (@Username, @Password, @CanRead, @CanInsert, @CanUpdate, @CanDelete)");
            cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
            cmd.Parameters.AddWithValue("@CanRead", chkRead.Checked);
            cmd.Parameters.AddWithValue("@CanInsert", chkInsert.Checked);
            cmd.Parameters.AddWithValue("@CanUpdate", chkUpdate.Checked);
            cmd.Parameters.AddWithValue("@CanDelete", chkDelete.Checked);
            Db.Execute(cmd);
            LoadUsers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "")
            {
                MessageBox.Show("Enter a password.");
                return;
            }

            SqlCommand cmd = new SqlCommand("UPDATE Users SET Password = @Password, CanRead = @CanRead, CanInsert = @CanInsert, " +
                                            "CanUpdate = @CanUpdate, CanDelete = @CanDelete WHERE UserID = @UserID");
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
            cmd.Parameters.AddWithValue("@CanRead", chkRead.Checked);
            cmd.Parameters.AddWithValue("@CanInsert", chkInsert.Checked);
            cmd.Parameters.AddWithValue("@CanUpdate", chkUpdate.Checked);
            cmd.Parameters.AddWithValue("@CanDelete", chkDelete.Checked);
            cmd.Parameters.AddWithValue("@UserID", selectedID);
            Db.Execute(cmd);
            LoadUsers();
        }
    }
}
