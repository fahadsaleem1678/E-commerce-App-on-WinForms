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
    public partial class Reviews_Admin : Form
    {
        public Reviews_Admin()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Report_n_Analytics_Admin report_n_Analytics = new Report_n_Analytics_Admin();
            report_n_Analytics.Show();
            this.Hide();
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
            Product_Managment product_Managment = new Product_Managment();
            product_Managment.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            OrdersOversight_Admin ordersOversight = new OrdersOversight_Admin();
            ordersOversight.Show();
            this.Hide();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Review has been Deleted");
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Review has been Deleted");
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Review Approved");
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Review Approved");
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Review has been Flagged");
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Review has been Flagged");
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
