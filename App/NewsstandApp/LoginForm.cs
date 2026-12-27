using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @Username AND Password = @Password");
            cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
            DataTable dt = Db.GetTable(cmd);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Wrong username or password.");
                return;
            }

            DataRow user = dt.Rows[0];
            Db.IsAdmin = user["Username"].ToString() == "Admin";
            Db.CanRead = Db.IsAdmin || (bool)user["CanRead"];
            Db.CanInsert = Db.IsAdmin || (bool)user["CanInsert"];
            Db.CanUpdate = Db.IsAdmin || (bool)user["CanUpdate"];
            Db.CanDelete = Db.IsAdmin || (bool)user["CanDelete"];

            Hide();
            MainForm main = new MainForm();
            main.ShowDialog();
            txtPassword.Text = "";
            Show();
        }
    }
}
