using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DB_project
{
    public partial class Report_n_Analytics_Admin : Form
    {
        public Report_n_Analytics_Admin()
        {
            InitializeComponent();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void Report_n_Analytics_Admin_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ManageUsers_admin manageUsers_admin = new ManageUsers_admin();
            manageUsers_admin.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            OrdersOversight_Admin ordersOversight = new OrdersOversight_Admin();
            ordersOversight.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }
    }
}
