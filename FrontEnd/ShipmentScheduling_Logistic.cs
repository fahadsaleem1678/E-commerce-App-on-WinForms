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
    public partial class ShipmentScheduling_Logistic : Form
    {
        public ShipmentScheduling_Logistic()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Logistics logistics = new Logistics();
            logistics.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            OrderTracking_Logistics ordertracking = new OrderTracking_Logistics();
            ordertracking.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Notification_Logistics notification = new Notification_Logistics();
            notification.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Orders_seller orders = new Orders_seller();
            orders.Show();
            this.Hide();

        }
    }
}
