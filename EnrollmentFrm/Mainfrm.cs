using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class Main : Form
    {
        // True when the user clicked "Log out" (so the login window comes back).
        public bool LoggedOut { get; private set; }

        public Main(UserAccount user)
        {
            InitializeComponent();

            Userlbl.Text = $"Signed in as {user.Username} ({user.Role})";

            // Each role gets its own tabs.
            AddTab("Home", new Homefrm(user));

            if (user.IsFaculty)
            {
                AddTab("Add Student", new AddStudentfrm());
                AddTab("Drop Subject", new DropSubjectfrm());
            }
            else
            {
                AddTab("Enroll in Subject", new EnrollSubjectfrm(user));
                AddTab("View Enrolled Subjects", new ViewEnrolledfrm(user));
            }
        }

        // Each tab shows one form, so switching tabs never closes anything.
        private void AddTab(string title, Form form)
        {
            TabPage page = new TabPage(title);
            tabControl.TabPages.Add(page);

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            page.Controls.Add(form);
            form.Show();
        }

        // The student tabs reload when opened, so they always show up-to-date subjects.
        private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            TabPage? page = tabControl.SelectedTab;

            if (page != null && page.Controls.Count > 0 && page.Controls[0] is IRefreshable tab)
                tab.RefreshData();
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }
    }
}
