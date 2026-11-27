namespace EnrollmentFrm
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void AddStudentbtn_Click(object sender, EventArgs e)
        {
            AddStudentfrm nextForm = new AddStudentfrm();
        }

        private void EnrollSubjectbtn_Click(object sender, EventArgs e)
        {
            EnrollSubjectfrm nextForm = new EnrollSubjectfrm();
        }

        private void ViewEnrolledbtn_Click(object sender, EventArgs e)
        {
            ViewEnrolledfrm nextForm = new ViewEnrolledfrm();
        }
    }
}
