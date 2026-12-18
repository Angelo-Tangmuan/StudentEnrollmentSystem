namespace EnrollmentFrm
{
    partial class DropSubjectfrm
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
            label1 = new Label();
            StudentNumbertxt = new TextBox();
            Checkbtn = new Button();
            Studentlbl = new Label();
            Subjectspnl = new Panel();
            label2 = new Label();
            Subjectsclb = new CheckedListBox();
            Dropbtn = new Button();
            Subjectspnl.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 40);
            label1.Name = "label1";
            label1.TabIndex = 0;
            label1.Text = "Student Number:";
            // 
            // StudentNumbertxt
            // 
            StudentNumbertxt.Location = new Point(182, 37);
            StudentNumbertxt.Name = "StudentNumbertxt";
            StudentNumbertxt.Size = new Size(232, 23);
            StudentNumbertxt.TabIndex = 1;
            StudentNumbertxt.TextChanged += StudentNumbertxt_TextChanged;
            StudentNumbertxt.KeyDown += StudentNumbertxt_KeyDown;
            // 
            // Checkbtn
            // 
            Checkbtn.Location = new Point(430, 36);
            Checkbtn.Name = "Checkbtn";
            Checkbtn.Size = new Size(90, 25);
            Checkbtn.TabIndex = 2;
            Checkbtn.Text = "Check";
            Checkbtn.UseVisualStyleBackColor = true;
            Checkbtn.Click += Checkbtn_Click;
            // 
            // Studentlbl
            // 
            Studentlbl.AutoSize = true;
            Studentlbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Studentlbl.Location = new Point(70, 72);
            Studentlbl.Name = "Studentlbl";
            Studentlbl.TabIndex = 3;
            // 
            // Subjectspnl
            // 
            Subjectspnl.Controls.Add(label2);
            Subjectspnl.Controls.Add(Subjectsclb);
            Subjectspnl.Controls.Add(Dropbtn);
            Subjectspnl.Location = new Point(0, 100);
            Subjectspnl.Name = "Subjectspnl";
            Subjectspnl.Size = new Size(792, 290);
            Subjectspnl.TabIndex = 4;
            Subjectspnl.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 0);
            label2.Name = "label2";
            label2.TabIndex = 0;
            label2.Text = "Enrolled subjects (check the ones to drop):";
            // 
            // Subjectsclb
            // 
            Subjectsclb.CheckOnClick = true;
            Subjectsclb.FormattingEnabled = true;
            Subjectsclb.Location = new Point(70, 22);
            Subjectsclb.Name = "Subjectsclb";
            Subjectsclb.Size = new Size(500, 184);
            Subjectsclb.TabIndex = 1;
            // 
            // Dropbtn
            // 
            Dropbtn.Location = new Point(70, 230);
            Dropbtn.Name = "Dropbtn";
            Dropbtn.Size = new Size(200, 40);
            Dropbtn.TabIndex = 2;
            Dropbtn.Text = "Drop selected subjects";
            Dropbtn.UseVisualStyleBackColor = true;
            Dropbtn.Click += Dropbtn_Click;
            // 
            // DropSubjectfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(StudentNumbertxt);
            Controls.Add(Checkbtn);
            Controls.Add(Studentlbl);
            Controls.Add(Subjectspnl);
            Name = "DropSubjectfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Drop Subject";
            Subjectspnl.ResumeLayout(false);
            Subjectspnl.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox StudentNumbertxt;
        private Button Checkbtn;
        private Label Studentlbl;
        private Panel Subjectspnl;
        private Label label2;
        private CheckedListBox Subjectsclb;
        private Button Dropbtn;
    }
}
