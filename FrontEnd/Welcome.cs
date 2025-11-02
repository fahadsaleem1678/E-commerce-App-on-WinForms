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
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            login_Admin loginAdminForm = new login_Admin();
            loginAdminForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loginpagecs loginpagecs = new loginpagecs();
            loginpagecs.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Seller_login login = new Seller_login();
            login.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Logistics logisticsdashboard = new Logistics();
            logisticsdashboard.Show();
            this.Hide();

        }
    }
}
