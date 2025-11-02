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
    public partial class Notification_Logistics : Form
    {
        public Notification_Logistics()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Logistics logistics = new Logistics();
            logistics.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            OrderTracking_Logistics ordertracking = new OrderTracking_Logistics();  
            ordertracking.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ShipmentScheduling_Logistic shipmentScheduling_Logistic = new ShipmentScheduling_Logistic();
            shipmentScheduling_Logistic.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
