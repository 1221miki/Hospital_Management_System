using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }

        // Single, canonical method to load data into the DataGridView
        private void AppointmentData()
        {
            string query = "SELECT * FROM Appointment"; // fixed table name

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = dt;
                    dataGridView1.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid))
            {
                MessageBox.Show("Please enter a valid numeric AID.");
                return;
            }

            string patientname = textBox2.Text.Trim();
            string doctorname = textBox3.Text.Trim();
            string date_created = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string status = textBox4.Text.Trim(); // make sure textBox4 exists

            string query = "INSERT INTO Appointment(aid, patientname, doctorname, date_created, Status) " +
                           "VALUES(@aid, @patientname, @doctorname, @date_created, @status)";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@aid", aid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@date_created", date_created);
                    cmd.Parameters.AddWithValue("@status", status);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record Inserted Successfully");
                ClearForm();
                AppointmentData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert failed: " + ex.Message);
            }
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
            if (!int.TryParse(textBox1.Text, out int aid))
            {
                MessageBox.Show("Please enter a valid numeric AID.");
                return;
            }

            string patientname = textBox2.Text.Trim();
            string doctorname = textBox3.Text.Trim();
            string date_created = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string status = textBox4.Text.Trim(); // make sure textBox4 exists

            string query = "UPDATE Appointment SET " +
                           "patientname = @patientname, " +
                           "doctorname = @doctorname, " +
                           "date_created = @date_created, " +
                           "Status = @status " +
                           "WHERE aid = @aid";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@aid", aid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@date_created", date_created);
                    cmd.Parameters.AddWithValue("@status", status);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Record Updated Successfully");
                        ClearForm();
                        AppointmentData();
                    }
                    else
                    {
                        MessageBox.Show("AID not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid))
            {
                MessageBox.Show("Please enter a valid numeric AID.");
                return;
            }

            string query = "DELETE FROM Appointment WHERE aid = @aid";

            var confirm = MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@aid", aid);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Record Deleted Successfully");
                    else
                        MessageBox.Show("AID not found.");
                }
                ClearForm();
                AppointmentData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }

        // Form Load
        private void Appointment_Load(object sender, EventArgs e)
        {
            AppointmentData();
        }
    }
}
