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
    public partial class ManageUsers_admin : Form
    {
        public ManageUsers_admin()
        {
            InitializeComponent();
        }

        private void ManageUsers_Load(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();

        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Product_Managment product_Managment = new Product_Managment();
            product_Managment.Show();
            this.Hide();
        }

        private void ordersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrdersOversight_Admin ordersOversight = new OrdersOversight_Admin();
            ordersOversight.Show();
            this.Hide();
        }

        private void analyticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Report_n_Analytics_Admin report_n_Analytics = new Report_n_Analytics_Admin();
            report_n_Analytics.Show();
            this.Hide();
        }

        private void reviewsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reviews_Admin reviews_Admin = new Reviews_Admin();
            reviews_Admin.Show();
            this.Hide();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Customer Deleted Succesfully");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Customer Deleted Succesfully");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seller Deleted Succesfully");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seller Deleted Succesfully");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seller Approved");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seller Approved");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Investigation Launched");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Investigation Launched");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Investigation Launched");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }
    }
}
