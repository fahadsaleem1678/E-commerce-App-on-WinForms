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
    public partial class Wishlist : Form
    {
        public Wishlist()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Order_Tracking order_Tracking = new Order_Tracking();
            order_Tracking.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Customer_Main customer_Main = new Customer_Main();
            customer_Main.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product moved to cart successfully!");

        }

        private void Wishlist_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Cart cart = new Cart(); 
            cart.Show();
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Product moved to cart successfully!");
        }
    }
}
