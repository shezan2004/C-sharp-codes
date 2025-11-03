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
    public partial class PlumbingServiceDashboard : Form
    {
        public PlumbingServiceDashboard()
        {
            InitializeComponent();
        }
        int hours;

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;

        }

        private void applianceButton_Click(object sender, EventArgs e)
        {
           

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=SHEZAN\\SQLEXPRESS; database=payment2; integrated security=SSPI";
            DateTime dateFromPicker = dateTimePicker1.Value;

            this.Hide();
            address f2 = new address("alif",dateFromPicker,1 );
            
            f2.Show();
        }

        private void amountLabel_Click(object sender, EventArgs e)
        {

        }

       
        
        private void hourComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            hours = (hourComboBox.SelectedIndex) + 1;
            amountLabel.Text = "৳ " + (hours * 300).ToString();
        }

        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
    }
