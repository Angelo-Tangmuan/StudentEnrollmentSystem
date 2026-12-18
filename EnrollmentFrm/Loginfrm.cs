using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class Loginfrm : Form
    {
        private readonly AuthService auth = new AuthService();

        // Set when the login succeeds.
        public UserAccount? User { get; private set; }

        public Loginfrm()
        {
            InitializeComponent();
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            try
            {
                User = auth.Login(Usernametxt.Text, Passwordtxt.Text);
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
