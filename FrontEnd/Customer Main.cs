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
    public partial class Customer_Main : Form
    {
        public Customer_Main()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void Customer_Main_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Reviews reviews = new Reviews();
            reviews.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cart cart = new Cart();
            cart.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Order_Tracking order_Tracking = new Order_Tracking();
            order_Tracking.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Wishlist wishlist = new Wishlist();
            wishlist.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ProfileManagment profile = new ProfileManagment();
            profile.Show();
            this.Hide();

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Order_Tracking order_Tracking = new Order_Tracking();
            order_Tracking.Show();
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
