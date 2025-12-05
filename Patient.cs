using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();

            // Attach KeyPress events for validation
              // Patient ID is  either  number or mix
            textBox3.KeyPress += OnlyNumbers;  // Age
            textBox2.KeyPress += OnlyLetters;  // Patient Name
            textBox4.KeyPress += OnlyLetters;  // Gender
        }

        private void OnlyNumbers(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void OnlyLetters(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // =======================
        // Your existing code below
        // =======================
        private void Patient_Load(object sender, EventArgs e)
        {
            PatientData(); // load data on form open
        }

        private void PatientData()
        {
            string query = "SELECT * FROM Patients";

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

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int patientid))
            {
                MessageBox.Show("Enter valid Patient ID.");
                return;
            }

            if (!int.TryParse(textBox3.Text, out int age))
            {
                MessageBox.Show("Enter valid Age.");
                return;
            }

            string patientname = textBox2.Text;
            string gender = textBox4.Text;
            string address = textBox5.Text;

            string query = "INSERT INTO Patients(patientid, patientname, age, gender, address) " +
                           "VALUES(@patientid, @patientname, @age, @gender, @address)";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@patientid", patientid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@address", address);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Inserted Successfully!");
            ClearForm();
            PatientData();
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
            if (!int.TryParse(textBox1.Text, out int patientid) ||
                !int.TryParse(textBox3.Text, out int age))
            {
                MessageBox.Show("Enter valid Patient ID and Age.");
                return;
            }

            string patientname = textBox2.Text;
            string gender = textBox4.Text;
            string address = textBox5.Text;

            string query = "UPDATE Patients SET patientname=@patientname, age=@age, gender=@gender, address=@address " +
                           "WHERE patientid=@patientid";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@patientid", patientid);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record Updated Successfully");
                        ClearForm();
                        PatientData();
                    }
                    else
                    {
                        MessageBox.Show("No record found to update.");
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int patientid))
            {
                MessageBox.Show("Enter a valid Patient ID.");
                return;
            }

            string query = "DELETE FROM Patients WHERE patientid=@patientid";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@patientid", patientid);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record Deleted Successfully");
                        ClearForm();
                        PatientData();
                    }
                    else
                    {
                        MessageBox.Show("No record found to delete.");
                    }
                }
            }
        }

        // Your existing empty event handlers...
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
    }
}
