using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            btnCustomers.Enabled = Db.CanRead;
            btnSubscriptions.Enabled = Db.CanRead;
            btnReports.Enabled = Db.CanRead;
            btnUsers.Enabled = Db.IsAdmin;
            btnBackup.Enabled = Db.IsAdmin;
            btnRestore.Enabled = Db.IsAdmin;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new CustomersForm().ShowDialog();
        }

        private void btnSubscriptions_Click(object sender, EventArgs e)
        {
            new SubscriptionsForm().ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            new UsersForm().ShowDialog();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("BACKUP DATABASE NewsstandDB TO DISK = 'NewsstandDB.bak' WITH INIT");
            Db.Execute(cmd);
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("USE master; " +
                                            "ALTER DATABASE NewsstandDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
                                            "RESTORE DATABASE NewsstandDB FROM DISK = 'NewsstandDB.bak' WITH REPLACE; " +
                                            "ALTER DATABASE NewsstandDB SET MULTI_USER;");
            Db.Execute(cmd);
            SqlConnection.ClearAllPools();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
