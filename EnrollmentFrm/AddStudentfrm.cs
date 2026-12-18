using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class AddStudentfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        public AddStudentfrm()
        {
            InitializeComponent();

            // The business layer owns the lists, so the rules and the screen always agree.
            foreach ((string code, string name) in EnrollmentService.Programs)
                Programcmb.Items.Add(new ProgramItem(code, name));

            Sectioncmb.Items.AddRange(EnrollmentService.Sections);
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            try
            {
                // The drop-down shows the full program name, but the short code is what is saved.
                string programCode = Programcmb.SelectedItem is ProgramItem program ? program.Code : "";

                (string studentNumber, string temporaryPassword) = service.AddStudent(
                    FirstNametxt.Text, MiddleNametxt.Text, LastNametxt.Text,
                    programCode, Yearcmb.Text, Sectioncmb.Text);

                // The password is only known right now, so show it for the faculty to hand over.
                StudentNumberResulttxt.Text = studentNumber;
                PasswordResulttxt.Text = temporaryPassword;
                Resultpnl.Visible = true;
                MessageBox.Show("Student added. The student number and temporary password are shown below the button.");

                // Clear everything, ready for the next student.
                FirstNametxt.Clear();
                MiddleNametxt.Clear();
                LastNametxt.Clear();
                Programcmb.SelectedIndex = -1;
                Yearcmb.SelectedIndex = -1;
                Sectioncmb.SelectedIndex = -1;
                FirstNametxt.Focus();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Check your input");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database error");
            }
        }
    }
}
