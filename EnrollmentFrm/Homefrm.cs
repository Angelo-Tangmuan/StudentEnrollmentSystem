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
                steps = new[]
                {
                    "1.  Add Student - register a student." + Environment.NewLine +
                    "     A student number and a temporary password are created.",
                    "2.  Drop Subject - remove a subject from a student's enrollment."
                };
            }
            else
            {
                steps = new[]
                {
                    "1.  Enroll in Subject - enroll the subjects you want to take.",
                    "2.  View Enrolled Subjects - see the subjects you are enrolled in."
                };
            }

            Stepslbl.Text = string.Join(Environment.NewLine + Environment.NewLine, steps);
        }
    }
}
