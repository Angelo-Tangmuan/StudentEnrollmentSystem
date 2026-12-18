using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class ViewEnrolledfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        public ViewEnrolledfrm()
        {
            InitializeComponent();
        }

        private void Viewbtn_Click(object sender, EventArgs e)
        {
            try
            {
                ClearResults();

                // Checks the student number and shows who the student is.
                Studentlbl.Text = service.GetStudentDetails(StudentNumbertxt.Text);

                DataTable subjects = service.GetEnrolledSubjects(StudentNumbertxt.Text);
                Subjectsdgv.AutoGenerateColumns = false;
                Subjectsdgv.DataSource = subjects;

                if (subjects.Rows.Count == 0)
                    MessageBox.Show("This student has no enrolled subjects yet.");
            }
            catch (ArgumentException ex)
            {
                ClearResults();
                MessageBox.Show(ex.Message, "Check your input");
            }
            catch (Exception ex)
            {
                ClearResults();
                MessageBox.Show(ex.Message, "Database error");
            }
        }

        private void ClearResults()
        {
            Studentlbl.Text = "";
            Subjectsdgv.DataSource = null;
        }

        // Changing the number clears the old result so it never shows the wrong student.
        private void StudentNumbertxt_TextChanged(object sender, EventArgs e)
        {
            ClearResults();
        }

        private void StudentNumbertxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Viewbtn.PerformClick();
            }
        }
    }
}
