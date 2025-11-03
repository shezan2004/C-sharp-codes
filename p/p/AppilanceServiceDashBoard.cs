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
    public partial class AppilanceServiceDashBoard : Form
    {
        public AppilanceServiceDashBoard()
        {
            InitializeComponent();
        }
        int hours;
        private void HouseShiftingDashBoard_Load(object sender, EventArgs e)
        {

            dateTimePicker4.Value = DateTime.Now;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void hourComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            hours = (hourComboBox.SelectedIndex) + 1;
            amountLabel.Text = "৳ " + (hours * 900).ToString();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=SHEZAN\\SQLEXPRESS; database=payment2; integrated security=SSPI";
            DateTime dateFromPicker = dateTimePicker4.Value;

            this.Hide();
            address f2 = new address("alif", dateFromPicker, 4);

            f2.Show();
        }

        private void amountLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
