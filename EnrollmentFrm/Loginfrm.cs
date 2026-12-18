using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class Loginfrm : Form
    {
        private readonly AuthService auth = new AuthService();

        // The role picked on the first screen.
        private string selectedRole = Roles.Student;

        // Set when the login succeeds.
        public UserAccount? User { get; private set; }

        public Loginfrm()
        {
            InitializeComponent();
        }

        private void Studentbtn_Click(object sender, EventArgs e)
        {
            ShowLogin(Roles.Student);
        }

        private void Facultybtn_Click(object sender, EventArgs e)
        {
            ShowLogin(Roles.Faculty);
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            ShowRoleSelection();
        }

        // Screen 1: choose Student or Faculty.
        private void ShowRoleSelection()
        {
            Subtitlelbl.Text = "Please select your role.";
            Loginpnl.Visible = false;
            Rolepnl.Visible = true;
            AcceptButton = null;
        }

        // Screen 2: the login form for the chosen role.
        private void ShowLogin(string role)
        {
            selectedRole = role;

            Subtitlelbl.Text = $"{role} Login";
            Usernamelbl.Text = role == Roles.Student ? "Student number:" : "Username:";

            Usernametxt.Clear();
            Passwordtxt.Clear();

            Rolepnl.Visible = false;
            Loginpnl.Visible = true;
            AcceptButton = Loginbtn;
            Usernametxt.Focus();
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            try
            {
                User = auth.Login(Usernametxt.Text, Passwordtxt.Text, selectedRole);
                DialogResult = DialogResult.OK;   // closes this window
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Login failed");
                Passwordtxt.Clear();
                Passwordtxt.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database error");
            }
        }
    }
}
