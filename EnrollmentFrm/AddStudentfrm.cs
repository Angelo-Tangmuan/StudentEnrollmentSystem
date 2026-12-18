using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class AddStudentfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        public AddStudentfrm()
        {
            InitializeComponent();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            try
            {
                (string studentNumber, string temporaryPassword) = service.AddStudent(
                    FirstNametxt.Text, MiddleNametxt.Text, LastNametxt.Text,
                    Programcmb.Text, Yearcmb.Text, Sectioncmb.Text);

                // The password is only known right now, so show it for the faculty to hand over.
                StudentNumberResulttxt.Text = studentNumber;
                PasswordResulttxt.Text = temporaryPassword;
                Resultpnl.Visible = true;
                MessageBox.Show("Student added. The student number and temporary password are shown on the right.");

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
