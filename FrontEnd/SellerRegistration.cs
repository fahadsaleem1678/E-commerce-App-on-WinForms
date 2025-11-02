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
    public partial class SellerRegistration : Form
    {
        public SellerRegistration()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Registration Succesfull");
            Seller_login seller_Login = new Seller_login();
            seller_Login.Show();
            this.Hide();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Seller_login seller_Login = new Seller_login();
            seller_Login.Show();
            this.Hide();
        }
    }
}
