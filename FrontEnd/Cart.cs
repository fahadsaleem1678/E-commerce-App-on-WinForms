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
    public partial class Cart : Form
    {
        public Cart()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Wishlist wishlist = new Wishlist();
            wishlist.Show();
            this.Hide();
        }

        private void Cart_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order Completed", "Information");
            Customer_Main customer_Main = new Customer_Main();
            customer_Main.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product Removed Succesfully", "Information");
            Customer_Main customer_Main = new Customer_Main();
            customer_Main.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product Removed Succesfully", "Information");
            Customer_Main customer_Main = new Customer_Main();
            customer_Main.Show();
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Order_Tracking order_Tracking = new Order_Tracking();
            order_Tracking.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Customer_Main customer_Main = new Customer_Main();
            customer_Main.Show();
            this.Close();
        }
    }
}
