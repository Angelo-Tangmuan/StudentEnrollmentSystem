using System.Data;
using EnrollmentDataLayer;

namespace EnrollmentBusinessLogic
{
    // The rules for logging in.
    public class AuthService
    {
        private readonly AccountData accounts = new AccountData();

        // Returns the logged-in user. An ArgumentException means the login failed.
        public UserAccount Login(string username, string password)
        {
            username = username.Trim();

            if (username == "" || password == "")
                throw new ArgumentException("Please enter your username and password.");

            DataTable table = accounts.GetAccount(username);

            // Same message for a wrong username and a wrong password,
            // so nobody can find out which usernames exist.
            if (table.Rows.Count == 0 || !PasswordHasher.Verify(password, (string)table.Rows[0]["PasswordHash"]))
                throw new ArgumentException("Invalid username or password.");

            DataRow row = table.Rows[0];
            return new UserAccount((string)row["Username"], (string)row["Role"]);
        }
    }
}
