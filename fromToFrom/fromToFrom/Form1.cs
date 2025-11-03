using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fromToFrom
{
    public partial class Form1 : Form
    {
         public static Form1 instance;
        public TextBox tb1;
        public Form1()
        {
            InitializeComponent();
            instance = this;
            tb1 = textBox1;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2  from = new Form2();
            from.Show();
        }
    }
}
