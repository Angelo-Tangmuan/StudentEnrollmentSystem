namespace EnrollmentBusinessLogic
{
    // The two kinds of login.
    public static class Roles
    {
        public const string Faculty = "Faculty";
        public const string Student = "Student";
    }

    // Who is logged in.
    public class UserAccount
    {
        public string Username { get; }
        public string Role { get; }

        public bool IsFaculty => Role == Roles.Faculty;

        public UserAccount(string username, string role)
        {
            Username = username;
            Role = role;
        }
    }
}
