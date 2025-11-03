using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p
{
    public partial class ElectricalServiceDashboard : Form
    {
        public ElectricalServiceDashboard()
        {
            InitializeComponent();
        }
        int hours;
        private void ElectricalServiceDashboard_Load(object sender, EventArgs e)
        {
            
            dateTimePicker2.Value = DateTime.Now;
        }
        private void applianceButton_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void hourComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            hours = (hourComboBox.SelectedIndex) + 1;
            amountLabel.Text = "৳ " + (hours * 500).ToString();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void amountLabel_Click(object sender, EventArgs e)
        {

        }

        
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker2.Value;
            this.Hide();
            address f2 = new address("alif", selectedDate ,2); 
            f2.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
