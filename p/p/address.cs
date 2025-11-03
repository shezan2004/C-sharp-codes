using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace p
{
    public partial class address : Form
    {
        private string userName;
        private DateTime selectedDate;
        private int ServiceId;
        public address(string name, DateTime date, int serviceId)
        {
            InitializeComponent();
            userName = name.Trim();
            selectedDate = date;
            ServiceId = serviceId;
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void address_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PlumbingServiceDashboard f1 = new PlumbingServiceDashboard();
            f1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=SHEZAN\\SQLEXPRESS; database=payment2; integrated security=SSPI";
            string address = richTextBox1.Text;
            string mobileNo = textBox1.Text;

            if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(mobileNo))
            {
                MessageBox.Show("Please enter both address and mobile No.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE payment2 SET  serviceId =@serviceId, address = @address , mobileNo = @mobileNo,date=@date WHERE name = @name  ";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", userName);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@mobileNo", mobileNo);
                    command.Parameters.AddWithValue("@serviceId", 1);
                    command.Parameters.AddWithValue("@date", selectedDate);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        this.Hide();
                        payment p1 = new payment();
                        p1.Show();
                    }


                }
            }
        }
            


        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
