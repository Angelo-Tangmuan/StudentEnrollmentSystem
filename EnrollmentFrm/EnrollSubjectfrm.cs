using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class EnrollSubjectfrm : Form, IRefreshable
    {
        private readonly EnrollmentService service = new EnrollmentService();
        private readonly UserAccount user;

        public EnrollSubjectfrm(UserAccount user)
        {
            InitializeComponent();
            this.user = user;
        }

        // A student's username is their student number.
        // Called every time this tab is opened, and after enrolling.
        public void RefreshData()
        {
            try
            {
                string studentNumber = user.Username;

                Studentlbl.Text = service.GetStudentDetails(studentNumber);
                Unitslbl.Text = $"Units enrolled: {service.GetEnrolledUnits(studentNumber)} of {EnrollmentService.MaxUnits}";

                // The business layer decides which subjects are still available.
                Subjectsclb.Items.Clear();
                foreach (Subject subject in service.GetAvailableSubjects(studentNumber))
                    Subjectsclb.Items.Add(ToItem(subject));

                Enrolledlst.Items.Clear();
                foreach (Subject subject in service.GetEnrolledSubjects(studentNumber))
                    Enrolledlst.Items.Add(ToItem(subject));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private static SubjectItem ToItem(Subject subject)
        {
            return new SubjectItem(subject.Code, $"{subject.Title} ({subject.Units} units)");
        }

        private void Enrollbtn_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> subjectCodes = Subjectsclb.CheckedItems
                    .Cast<SubjectItem>()
                    .Select(item => item.Code)
                    .ToList();

                service.EnrollSubjects(user.Username, subjectCodes);
                MessageBox.Show("Enrolled successfully.");

                // The enrolled subjects move to the green list.
                RefreshData();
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
