using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public static class DatabaseConnection
    {
        // This method returns a working SQL Server connection
        public static SqlConnection GetConnection()
        {
            // ✔ Use your actual SQL Server connection string
            string connectionString = "Server=localhost\\SQLEXPRESS01;Database=HospitalDDBB;Integrated Security=True;";

            // ✔ Correct: use connStr (not SqlconnectionString)
            SqlConnection conn = new SqlConnection(connectionString);

            return conn;
        }
    }
}
