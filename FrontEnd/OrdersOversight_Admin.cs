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
    public partial class OrdersOversight_Admin : Form
    {
        public OrdersOversight_Admin()
        {
            InitializeComponent();
        }

        private void OrdersOversight_Admin_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Reviews_Admin reviews_Admin = new Reviews_Admin();
            reviews_Admin.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Product_Managment product_Managment = new Product_Managment();
            product_Managment.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Report_n_Analytics_Admin report_n_Analytics = new Report_n_Analytics_Admin();
            report_n_Analytics.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ManageUsers_admin manageUsers_admin = new ManageUsers_admin();
            manageUsers_admin.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Investigation Launched");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Investigation Launched");
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
