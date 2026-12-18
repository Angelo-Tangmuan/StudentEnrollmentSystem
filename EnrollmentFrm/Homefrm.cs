using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class Homefrm : Form
    {
        public Homefrm(UserAccount user)
        {
            InitializeComponent();

            string[] steps;
            if (user.IsFaculty)
            {
                Subtitlelbl.Text = "Faculty - use the tabs at the top to get started.";
                steps = new[]
                {
                    "1.  Add Student - register a student. A student number and a temporary password are created.",
                    "2.  Drop Subject - remove a subject from a student's enrollment."
                };
            }
            else
            {
                Subtitlelbl.Text = "Student - use the tabs at the top to get started.";
                steps = new[]
                {
                    "1.  Enroll in Subject - check the subjects you want to take.",
                    "2.  View Enrolled Subjects - see the subjects you are enrolled in."
                };
            }

            Stepslbl.Text = string.Join(Environment.NewLine + Environment.NewLine, steps);
        }
    }
}
