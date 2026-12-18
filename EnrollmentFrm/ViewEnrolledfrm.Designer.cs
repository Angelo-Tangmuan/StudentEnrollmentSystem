namespace EnrollmentFrm
{
    partial class ViewEnrolledfrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Studentlbl = new Label();
            Unitslbl = new Label();
            Subjectsdgv = new DataGridView();
            SubjectCodecol = new DataGridViewTextBoxColumn();
            SubjectTitlecol = new DataGridViewTextBoxColumn();
            Unitscol = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)Subjectsdgv).BeginInit();
            SuspendLayout();
            // 
            // Studentlbl
            // 
            Studentlbl.AutoSize = true;
            Studentlbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Studentlbl.Location = new Point(150, 40);
            Studentlbl.Name = "Studentlbl";
            Studentlbl.TabIndex = 0;
            // 
            // Unitslbl
            // 
            Unitslbl.AutoSize = true;
            Unitslbl.Location = new Point(150, 65);
            Unitslbl.Name = "Unitslbl";
            Unitslbl.TabIndex = 1;
            // 
            // Subjectsdgv
            // 
            Subjectsdgv.AllowUserToAddRows = false;
            Subjectsdgv.AllowUserToDeleteRows = false;
            Subjectsdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Subjectsdgv.Columns.AddRange(new DataGridViewColumn[] { SubjectCodecol, SubjectTitlecol, Unitscol });
            Subjectsdgv.Location = new Point(150, 100);
            Subjectsdgv.Name = "Subjectsdgv";
            Subjectsdgv.ReadOnly = true;
            Subjectsdgv.RowHeadersVisible = false;
            Subjectsdgv.Size = new Size(500, 260);
            Subjectsdgv.TabIndex = 2;
            // 
            // SubjectCodecol
            // 
            SubjectCodecol.DataPropertyName = "SubjectCode";
            SubjectCodecol.HeaderText = "Subject Code";
            SubjectCodecol.Name = "SubjectCodecol";
            SubjectCodecol.ReadOnly = true;
            SubjectCodecol.Width = 110;
            // 
            // SubjectTitlecol
            // 
            SubjectTitlecol.DataPropertyName = "SubjectTitle";
            SubjectTitlecol.HeaderText = "Subject Title";
            SubjectTitlecol.Name = "SubjectTitlecol";
            SubjectTitlecol.ReadOnly = true;
            SubjectTitlecol.Width = 307;
            // 
            // Unitscol
            // 
            Unitscol.DataPropertyName = "Units";
            Unitscol.HeaderText = "Units";
            Unitscol.Name = "Unitscol";
            Unitscol.ReadOnly = true;
            Unitscol.Width = 80;
            // 
            // ViewEnrolledfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Studentlbl);
            Controls.Add(Unitslbl);
            Controls.Add(Subjectsdgv);
            Name = "ViewEnrolledfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "View Enrolled Subjects";
            ((System.ComponentModel.ISupportInitialize)Subjectsdgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Studentlbl;
        private Label Unitslbl;
        private DataGridView Subjectsdgv;
        private DataGridViewTextBoxColumn SubjectCodecol;
        private DataGridViewTextBoxColumn SubjectTitlecol;
        private DataGridViewTextBoxColumn Unitscol;
    }
}
