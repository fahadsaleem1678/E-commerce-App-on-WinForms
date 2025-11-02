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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManageUsers_admin manageUsers_Admin = new ManageUsers_admin();
            manageUsers_Admin.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Product_Managment product_Managment = new Product_Managment();
            product_Managment.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OrdersOversight_Admin ordersOversight = new OrdersOversight_Admin();
            ordersOversight.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Report_n_Analytics_Admin report_n_Analytics = new Report_n_Analytics_Admin();
            report_n_Analytics.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Reviews_Admin reviews_Admin = new Reviews_Admin();
            reviews_Admin.Show();
            this.Hide();
        }
    }
}
