namespace EnrollmentFrm
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AddStudentbtn = new Button();
            EnrollSubjectbtn = new Button();
            ViewEnrolledbtn = new Button();
            SuspendLayout();
            // 
            // AddStudentbtn
            // 
            AddStudentbtn.Location = new Point(227, 115);
            AddStudentbtn.Name = "AddStudentbtn";
            AddStudentbtn.Size = new Size(305, 56);
            AddStudentbtn.TabIndex = 0;
            AddStudentbtn.Text = "Add Student";
            AddStudentbtn.UseVisualStyleBackColor = true;
            AddStudentbtn.Click += AddStudentbtn_Click;
            // 
            // EnrollSubjectbtn
            // 
            EnrollSubjectbtn.Location = new Point(225, 188);
            EnrollSubjectbtn.Name = "EnrollSubjectbtn";
            EnrollSubjectbtn.Size = new Size(305, 54);
            EnrollSubjectbtn.TabIndex = 1;
            EnrollSubjectbtn.Text = "Enroll in Subject";
            EnrollSubjectbtn.UseVisualStyleBackColor = true;
            EnrollSubjectbtn.Click += EnrollSubjectbtn_Click;
            // 
            // ViewEnrolledbtn
            // 
            ViewEnrolledbtn.Location = new Point(228, 259);
            ViewEnrolledbtn.Name = "ViewEnrolledbtn";
            ViewEnrolledbtn.Size = new Size(302, 52);
            ViewEnrolledbtn.TabIndex = 2;
            ViewEnrolledbtn.Text = "View Enrolled Subjects";
            ViewEnrolledbtn.UseVisualStyleBackColor = true;
            ViewEnrolledbtn.Click += ViewEnrolledbtn_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ViewEnrolledbtn);
            Controls.Add(EnrollSubjectbtn);
            Controls.Add(AddStudentbtn);
            Name = "Main";
            Text = "Main";
            ResumeLayout(false);
        }

        #endregion

        private Button AddStudentbtn;
        private Button EnrollSubjectbtn;
        private Button ViewEnrolledbtn;
    }
}
