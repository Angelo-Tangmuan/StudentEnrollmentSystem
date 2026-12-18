using System.Data;
using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class DropSubjectfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        public DropSubjectfrm()
        {
            InitializeComponent();
        }

        // Step 1: check the student number. The student's subjects only appear if it is valid.
        private void Checkbtn_Click(object sender, EventArgs e)
        {
            try
            {
                Studentlbl.Text = service.GetStudentDetails(StudentNumbertxt.Text);
                ShowSubjects();
            }
            catch (ArgumentException ex)
            {
                HideSubjects();
                MessageBox.Show(ex.Message, "Check your input");
            }
            catch (Exception ex)
            {
                HideSubjects();
                MessageBox.Show(ex.Message, "Database error");
            }
        }

        private void ShowSubjects()
        {
            DataTable enrolled = service.GetEnrolledSubjects(StudentNumbertxt.Text);

            Subjectsclb.Items.Clear();
            foreach (DataRow row in enrolled.Rows)
            {
                Subjectsclb.Items.Add(new SubjectItem(
                    (string)row["SubjectCode"],
                    $"{row["SubjectTitle"]} ({row["Units"]} units)"));
            }

            if (enrolled.Rows.Count == 0)
            {
                Subjectspnl.Visible = false;
                MessageBox.Show("This student has no enrolled subjects to drop.");
            }
            else
            {
                Subjectspnl.Visible = true;
            }
        }

        private void HideSubjects()
        {
            Subjectspnl.Visible = false;
            Studentlbl.Text = "";
        }

        // Changing the number means it has to be checked again.
        private void StudentNumbertxt_TextChanged(object sender, EventArgs e)
        {
            HideSubjects();
        }

        private void StudentNumbertxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Checkbtn.PerformClick();
            }
        }

        // Step 2: drop the checked subjects.
        private void Dropbtn_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> subjectCodes = Subjectsclb.CheckedItems
                    .Cast<SubjectItem>()
                    .Select(item => item.Code)
                    .ToList();

                // Ask before removing anything. With nothing checked, the business layer explains the problem.
                if (subjectCodes.Count > 0)
                {
                    DialogResult answer = MessageBox.Show(
                        $"Drop {subjectCodes.Count} subject(s) for this student?",
                        "Confirm drop",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (answer != DialogResult.Yes)
                        return;
                }

                service.DropSubjects(StudentNumbertxt.Text, subjectCodes);
                MessageBox.Show("Subjects dropped.");

                // Back to the start, ready for the next student.
                StudentNumbertxt.Clear();
                StudentNumbertxt.Focus();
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
