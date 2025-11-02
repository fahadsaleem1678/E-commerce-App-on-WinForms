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
    public partial class Order_Tracking : Form
    {
        public Order_Tracking()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Customer_Main customer_Main = new Customer_Main();
            customer_Main.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Wishlist wishlist = new Wishlist();
            wishlist.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Cart cart = new Cart();
            cart.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }
    }
}
