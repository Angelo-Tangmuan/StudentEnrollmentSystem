using System.Data;
using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class ViewEnrolledfrm : Form, IRefreshable
    {
        private readonly EnrollmentService service = new EnrollmentService();
        private readonly UserAccount user;

        public ViewEnrolledfrm(UserAccount user)
        {
            InitializeComponent();
            this.user = user;
        }

        // A student's username is their student number.
        // Called every time this tab is opened, so new enrollments show up.
        public void RefreshData()
        {
            try
            {
                Studentlbl.Text = service.GetStudentDetails(user.Username);

                DataTable subjects = service.GetEnrolledSubjects(user.Username);
                Subjectsdgv.AutoGenerateColumns = false;
                Subjectsdgv.DataSource = subjects;

                if (subjects.Rows.Count == 0)
                    Unitslbl.Text = "You are not enrolled in any subjects yet.";
                else
                    Unitslbl.Text = $"Total units: {service.GetEnrolledUnits(user.Username)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}
