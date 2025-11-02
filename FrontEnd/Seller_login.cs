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
    public partial class Seller_login : Form
    {
        public Seller_login()
        {
            InitializeComponent();
        }

        private void Seller_login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            seller_dashboard seller_Dashboard = new seller_dashboard();
            seller_Dashboard.Show();
            this.Close();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SellerRegistration sellerRegistration = new SellerRegistration();
            sellerRegistration.Show();
            this.Hide();

        }
    }
}
