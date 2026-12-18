using System.Data;
using Microsoft.Data.SqlClient;

namespace EnrollmentDataLayer
{
    // SQL for the Accounts table.
    public class AccountData
    {
        // Returns zero rows if the username does not exist.
        public DataTable GetAccount(string username)
        {
            using SqlConnection connection = Database.Open();
            using SqlCommand command = new SqlCommand(
                "SELECT Username, PasswordHash, Role FROM Accounts WHERE Username = @Username", connection);
            command.Parameters.AddWithValue("@Username", username);

            DataTable table = new DataTable();
            using SqlDataReader reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }
    }
}
