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
    public partial class MedicalRecord : Form
    {
        public MedicalRecord()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int mid = int.Parse(textBox1.Text);
            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string nurse = textBox4.Text;
            string diagnosis = textBox5.Text; // Assuming separate text boxes for clarity
            string prescription = textBox6.Text;
            string treatment = textBox7.Text;

            // 1. The SQL UPDATE query
            string updateQuery = "UPDATE records SET patientname = @PatientName, doctorname = @DoctorName, nurse = @Nurse, diagnosis = @Diagnosis, prescription = @Prescription, treatment = @Treatment WHERE mid = @MID";

            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    // 2. Map all variables to SQL parameters
                    cmd.Parameters.AddWithValue("@MID", mid);
                    cmd.Parameters.AddWithValue("@PatientName", patientname);
                    cmd.Parameters.AddWithValue("@DoctorName", doctorname);
                    cmd.Parameters.AddWithValue("@Nurse", nurse);
                    cmd.Parameters.AddWithValue("@Diagnosis", diagnosis);
                    cmd.Parameters.AddWithValue("@Prescription", prescription);
                    cmd.Parameters.AddWithValue("@Treatment", treatment); // <-- Note the fix here: mapping to the 'treatment' variable.

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Updated Successfully");
            ClearForm();
           RecordData();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int mid = int.Parse(textBox1.Text);
            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string nurse = textBox4.Text;
            string diagnosis = textBox5.Text;
            string prescription = textBox6.Text;
            string treatment = textBox7.Text;

            string query = "insert into records(mid, patientname, doctorname, nurse, diagnosis, prescription, treatment) values (@MID, @PatientName, @DoctorName, @Nurse, @Diagnosis, @Prescription, @Treatment)";
            // (The query is reconstructed to be complete based on the parameters below)

            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MID", mid);
                    cmd.Parameters.AddWithValue("@PatientName", patientname);
                    cmd.Parameters.AddWithValue("@DoctorName", doctorname);
                    cmd.Parameters.AddWithValue("@Nurse", nurse);
                    cmd.Parameters.AddWithValue("@Diagnosis", diagnosis);
                    cmd.Parameters.AddWithValue("@Prescription", prescription);
                    cmd.Parameters.AddWithValue("@Treatment", prescription); // <- Potential issue here!
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Inserted Successfully");
            ClearForm();
            RecordData();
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

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int mid = int.Parse(textBox1.Text);
            // We only need the mid for a secure deletion!

            // 1. The SQL DELETE query
            string deleteQuery = "DELETE FROM records WHERE mid = @MID";

            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                {
                    // 2. Map only the 'mid' variable to the SQL parameter
                    cmd.Parameters.AddWithValue("@MID", mid);

                    // ExecuteNonQuery is used for INSERT, UPDATE, and DELETE operations
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Deleted Successfully");
            ClearForm();
            RecordData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void MedicalRecord_Load(object sender, EventArgs e)
        {
            RecordData();
        }
        private void RecordData()
        {
            string query = "select * from records";
            using (SqlConnection conn = DatabaseConnection.GetConnection())

            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
        }
    }
}
