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
    public partial class OrderTracking_Logistics : Form
    {
        public OrderTracking_Logistics()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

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

        private void label2_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Agent Assigned Succesfully");
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Agent Assigned Succesfully");
            this.Hide();
        }
    }
}
