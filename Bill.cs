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

namespace Hospital_Management_System
{
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int bid = int.Parse(textBox1.Text);
            string patientname = textBox2.Text;
            string amount = textBox3.Text;
            string status = textBox4.Text;

            string query = "insert into bills(bid, patientname, amount, status) values(@BID, @PatientName, @Amount, @Status)";
            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BID", bid);
                    cmd.Parameters.AddWithValue("@PatientName", patientname);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Inserted Successfully");
            ClearForm();
            BillData();
        }
        private void ClearForm()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    control.Text = "";
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int bid = int.Parse(textBox1.Text);
            string patientname = textBox2.Text;
            string amount = textBox3.Text;
            string status = textBox4.Text;

            // The SQL UPDATE query
            string updateQuery = "UPDATE bills SET patientname = @PatientName, amount = @Amount, status = @Status WHERE bid = @BID";

            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    // All four fields and parameters are needed for the update
                    cmd.Parameters.AddWithValue("@BID", bid);
                    cmd.Parameters.AddWithValue("@PatientName", patientname);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Status", status);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Updated Successfully");
            ClearForm();
            BillData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int bid = int.Parse(textBox1.Text);
            // Only bid is strictly necessary for deletion

            // The SQL DELETE query
            string deleteQuery = "DELETE FROM bills WHERE bid = @BID";

            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    // Only the @BID parameter is needed
                    cmd.Parameters.AddWithValue("@BID", bid);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Deleted Successfully");
            ClearForm();
            BillData();
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            BillData();

        }
        private void BillData()
        {
            string query = "SELECT * FROM bills";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridView1.AutoGenerateColumns = true;
                        dataGridView1.DataSource = dt;
                        dataGridView1.Refresh();
                    }
                }
            }

        }
    }
}
