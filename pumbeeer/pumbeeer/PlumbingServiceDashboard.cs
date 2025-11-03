using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Oop_project
{
    public partial class PlumbingServiceDashboard: Form
    {
        public PlumbingServiceDashboard()
        {
            InitializeComponent();
            
        }
        int hours;
        private void applianceButton_Click(object sender, EventArgs e)
        {

        }

        private void hourComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            hours = (hourComboBox.SelectedIndex)+1;
            amountLabel.Text = "৳ "+ (hours*300).ToString();
        }

        private void amountLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
