using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class Nurse : Form
    {
        public Nurse()
        {
            InitializeComponent();
        }

        // ---------------------------
        // FORM LOAD
        // ---------------------------
        private void Nurse_Load(object sender, EventArgs e)
        {
            LoadNurseData();
        }

        // ---------------------------
        // LOAD DATA INTO DATAGRID
        // ---------------------------
        private void LoadNurseData()
        {
            string query = "SELECT * FROM nurses";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        // ---------------------------
        // INSERT BUTTON
        // ---------------------------
        private void btnInsert_Click(object sender, EventArgs e)
        {
            int Nurseid = int.Parse(textBox1.Text);
            string Nursename = textBox2.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "INSERT INTO nurses(nurseid, nursename, phone, department) " +
                           "VALUES(@nurseid, @nursename, @phone, @department)";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nurseid", Nurseid);
                    cmd.Parameters.AddWithValue("@nursename", Nursename);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@department", department);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Inserted Successfully");
            ClearForm();
            LoadNurseData();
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

        // ---------------------------
        // UPDATE BUTTON
        // ---------------------------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int Nurseid = int.Parse(textBox1.Text);
            string Nursename = textBox2.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "UPDATE nurses SET nursename=@nursename, phone=@phone, department=@department " +
                           "WHERE nurseid=@nurseid";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nurseid", Nurseid);
                    cmd.Parameters.AddWithValue("@nursename", Nursename);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@department", department);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Updated Successfully");
            ClearForm();
            LoadNurseData();
        }

        // ---------------------------
        // DELETE BUTTON
        // ---------------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please enter NurseID to delete.");
                return;
            }

            int Nurseid = int.Parse(textBox1.Text);

            string query = "DELETE FROM nurses WHERE nurseid=@nurseid";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nurseid", Nurseid);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Deleted Successfully");
            ClearForm();
            LoadNurseData();
        }

        // ---------------------------
        // SELECT ROW TO FILL TEXTBOXES
        // ---------------------------
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["nurseid"].Value.ToString();
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["nursename"].Value.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["phone"].Value.ToString();
                textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells["department"].Value.ToString();
            }
        }
    }
}
