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
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();

            // Attach KeyPress events for validation
             // Doctor ID
            textBox2.KeyPress += OnlyLetters;  // Doctor Name
            textBox3.KeyPress += OnlyLetters;  // Speciality
            textBox5.KeyPress += OnlyLetters;  // Department
            textBox4.KeyPress += OnlyNumbers;  // Phone (numbers only)
        }

        private void OnlyNumbers(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Only numbers are allowed in this field.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnlyLetters(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Only letters are allowed in this field.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int doctorid = int.Parse(textBox1.Text);
            string doctorname = textBox2.Text;
            string speciality = textBox3.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "insert into doctors(doctorid, doctorname, speciality, phone, department) " +
                           "values(@doctorid, @doctorname, @speciality, @phone, @department)";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", doctorid);
                    cmd.Parameters.AddWithValue("@DoctorName", doctorname);
                    cmd.Parameters.AddWithValue("@Speciality", speciality);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Department", department);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Inserted Successfully");
            ClearForm();
            DoctorsData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int doctorid = int.Parse(textBox1.Text);
            string doctorname = textBox2.Text;
            string speciality = textBox3.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "update doctors set doctorname=@doctorname, speciality=@speciality, phone=@phone, department=@department where doctorid=@doctorid";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", doctorid);
                    cmd.Parameters.AddWithValue("@DoctorName", doctorname);
                    cmd.Parameters.AddWithValue("@Speciality", speciality);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Department", department);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record Updated Successfully");
            ClearForm();
            DoctorsData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int doctorid = int.Parse(textBox1.Text);

            string query = "delete from doctors where doctorid=@doctorid";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", doctorid);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Deleted Successfully");
            ClearForm();
            DoctorsData();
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

        private void Doctor_Load(object sender, EventArgs e)
        {
            DoctorsData();
        }

        private void DoctorsData()
        {
            string query = "SELECT * FROM Doctors";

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
