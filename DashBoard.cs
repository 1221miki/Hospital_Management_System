using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Hospital_Management_System
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            Display1();
            Display2();
            Display3();
            Display4();

        }
        private void Display1() 
        {
            string connectionString =
     "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=HospitalDDBB;Integrated Security=True";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM patients";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        lblCount1.Text = "Total Patients: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }
        private void Display2() 
        {
            string connectionString =
         "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=HospitalDDBB;Integrated Security=True";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM Doctors";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        lblCount2.Text = "Total Doctors: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private void Display3() 
        {
            string connectionString =
     "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=HospitalDDBB;Integrated Security=True";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM Nurses" +
                        "";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        lblCount3.Text = "Total Nurses: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private void Display4()
        {
            string connectionString =
    "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=HospitalDDBB;Integrated Security=True";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM Appointment" +
                        "";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        lblCount4.Text = "Total Appointment: " + count.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
