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
    public partial class Logistics : Form
    {
        public Logistics()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Notification_Logistics notification_Logistics = new Notification_Logistics();
            notification_Logistics.Show();
            this.Hide();

        }

        private void label3_Click(object sender, EventArgs e)
        {
            ShipmentScheduling_Logistic shipmentScheduling_Logistic = new ShipmentScheduling_Logistic();
            shipmentScheduling_Logistic.Show();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {
            OrderTracking_Logistics orderTracking_Logistics = new OrderTracking_Logistics();
            orderTracking_Logistics.Show();
            this.Hide();

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();

        }
    }
}
