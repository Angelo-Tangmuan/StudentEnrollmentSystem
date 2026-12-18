namespace EnrollmentFrm
{
    partial class EnrollSubjectfrm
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
            label2 = new Label();
            Subjectsclb = new CheckedListBox();
            label3 = new Label();
            Enrolledlst = new ListBox();
            Enrollbtn = new Button();
            SuspendLayout();
            // 
            // Studentlbl
            // 
            Studentlbl.AutoSize = true;
            Studentlbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Studentlbl.Location = new Point(70, 25);
            Studentlbl.Name = "Studentlbl";
            Studentlbl.TabIndex = 0;
            // 
            // Unitslbl
            // 
            Unitslbl.AutoSize = true;
            Unitslbl.Location = new Point(70, 50);
            Unitslbl.Name = "Unitslbl";
            Unitslbl.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 90);
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Available subjects:";
            // 
            // Subjectsclb
            // 
            Subjectsclb.CheckOnClick = true;
            Subjectsclb.FormattingEnabled = true;
            Subjectsclb.Location = new Point(70, 112);
            Subjectsclb.Name = "Subjectsclb";
            Subjectsclb.Size = new Size(330, 184);
            Subjectsclb.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(430, 90);
            label3.Name = "label3";
            label3.TabIndex = 4;
            label3.Text = "Already enrolled:";
            // 
            // Enrolledlst
            // 
            Enrolledlst.BackColor = Color.Honeydew;
            Enrolledlst.ForeColor = Color.DarkGreen;
            Enrolledlst.FormattingEnabled = true;
            Enrolledlst.Location = new Point(430, 112);
            Enrolledlst.Name = "Enrolledlst";
            Enrolledlst.SelectionMode = SelectionMode.None;
            Enrolledlst.Size = new Size(300, 184);
            Enrolledlst.TabIndex = 5;
            Enrolledlst.TabStop = false;
            // 
            // Enrollbtn
            // 
            Enrollbtn.Location = new Point(240, 320);
            Enrollbtn.Name = "Enrollbtn";
            Enrollbtn.Size = new Size(160, 40);
            Enrollbtn.TabIndex = 6;
            Enrollbtn.Text = "Enroll selected";
            Enrollbtn.UseVisualStyleBackColor = true;
            Enrollbtn.Click += Enrollbtn_Click;
            // 
            // EnrollSubjectfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Studentlbl);
            Controls.Add(Unitslbl);
            Controls.Add(label2);
            Controls.Add(Subjectsclb);
            Controls.Add(label3);
            Controls.Add(Enrolledlst);
            Controls.Add(Enrollbtn);
            Name = "EnrollSubjectfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enroll in Subject";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Studentlbl;
        private Label Unitslbl;
        private Label label2;
        private CheckedListBox Subjectsclb;
        private Label label3;
        private ListBox Enrolledlst;
        private Button Enrollbtn;
    }
}
