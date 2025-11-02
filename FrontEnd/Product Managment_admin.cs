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
    public partial class Product_Managment : Form
    {
        public Product_Managment()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ManageUsers_admin manageUsers_Admin = new ManageUsers_admin();  
            manageUsers_Admin.Show();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {
            OrdersOversight_Admin ordersOversight = new OrdersOversight_Admin();
            ordersOversight.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Reviews_Admin reviews_Admin = new Reviews_Admin();
            reviews_Admin.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Report_n_Analytics_Admin report_n_Analytics = new Report_n_Analytics_Admin();
            report_n_Analytics.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Category Deleted Succesfully", "Information");
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Category Deleted Succesfully", "Information");
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Category Deleted Succesfully", "Information");
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product has bee flagged ", "Information");
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product has been Rejected", "Information");
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product has been Approved", "Information");
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product has been Removed", "Information");
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Investigation Launched", "Information");
            this.Hide();
        }
    }
}
