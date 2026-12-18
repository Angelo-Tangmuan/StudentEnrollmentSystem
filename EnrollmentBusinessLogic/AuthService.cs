using System.Data;
using EnrollmentDataLayer;

namespace EnrollmentBusinessLogic
{
    // The rules for logging in.
    public class AuthService
    {
        private readonly AccountData accounts = new AccountData();

        // Returns the logged-in user. An ArgumentException means the login failed.
        // The role is the one picked on the login screen: a student account cannot
        // log in as faculty, and the other way around.
        public UserAccount Login(string username, string password, string role)
        {
            username = username.Trim();

            if (username == "" || password == "")
                throw new ArgumentException("Please enter your username and password.");

            DataTable table = accounts.GetAccount(username);

            // Same message for a wrong username, a wrong password and a wrong role,
            // so nobody can find out which usernames exist.
            if (table.Rows.Count == 0
                || !PasswordHasher.Verify(password, (string)table.Rows[0]["PasswordHash"])
                || (string)table.Rows[0]["Role"] != role)
                throw new ArgumentException("Invalid username or password.");

            DataRow row = table.Rows[0];
            return new UserAccount((string)row["Username"], (string)row["Role"]);
        }
    }
}
