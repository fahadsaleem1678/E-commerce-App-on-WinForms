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
    public partial class seller_dashboard : Form
    {
        public seller_dashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageProducts manageProducts = new ManageProducts();
            manageProducts.Show();
            this.Hide();

        }

        private void orderFulfillmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Orders_seller orders_Seller = new Orders_seller();
            orders_Seller.Show();
            this.Show();

        }

        private void accountManagmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountManagment_Seller account=new AccountManagment_Seller();
            account.Show();
            this.Hide();

        }

        private void reportAnalyticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Analytics analytics = new Analytics();
            analytics.Show();
            this.Hide();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();

        }
    }
}
