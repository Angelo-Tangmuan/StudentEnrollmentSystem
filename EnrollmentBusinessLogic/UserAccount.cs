namespace EnrollmentBusinessLogic
{
    // Who is logged in.
    public class UserAccount
    {
        public string Username { get; }
        public string Role { get; }

        public bool IsFaculty => Role == "Faculty";

        public UserAccount(string username, string role)
        {
            Username = username;
            Role = role;
        }
    }
}
