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
    public partial class Analytics : Form
    {
        public Analytics()
        {
            InitializeComponent();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            seller_dashboard seller_Dashboard = new seller_dashboard();
            seller_Dashboard.Show();
            this.Hide();

        }

        private void accountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountManagment_Seller accountManagment_Seller = new AccountManagment_Seller();
            accountManagment_Seller.Show();
            this.Hide();
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageProducts manageProducts = new ManageProducts();
            manageProducts.Show();
            this.Hide();

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Orders_seller orders_Seller = new Orders_seller();
            orders_Seller.Show();
            this.Hide();
        }
    }
}
