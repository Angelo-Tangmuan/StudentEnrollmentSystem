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
            Rootlay = new TableLayoutPanel();
            Contentpnl = new Panel();
            Studentlbl = new Label();
            Unitslbl = new Label();
            label2 = new Label();
            Subjectsclb = new CheckedListBox();
            label3 = new Label();
            Enrolledlst = new ListBox();
            Enrollbtn = new Button();
            Rootlay.SuspendLayout();
            Contentpnl.SuspendLayout();
            SuspendLayout();
            // 
            // Rootlay
            // 
            // Three columns: empty | content | empty, so the content is always centered sideways.
            Rootlay.ColumnCount = 3;
            Rootlay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            Rootlay.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Rootlay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            Rootlay.RowCount = 1;
            Rootlay.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Rootlay.Controls.Add(Contentpnl, 1, 0);
            Rootlay.Dock = DockStyle.Fill;
            Rootlay.Location = new Point(0, 0);
            Rootlay.Name = "Rootlay";
            Rootlay.Size = new Size(800, 450);
            Rootlay.TabIndex = 0;
            // 
            // Contentpnl
            // 
            Contentpnl.Anchor = AnchorStyles.Top;
            Contentpnl.Controls.Add(Studentlbl);
            Contentpnl.Controls.Add(Unitslbl);
            Contentpnl.Controls.Add(label2);
            Contentpnl.Controls.Add(Subjectsclb);
            Contentpnl.Controls.Add(label3);
            Contentpnl.Controls.Add(Enrolledlst);
            Contentpnl.Controls.Add(Enrollbtn);
            Contentpnl.Margin = new Padding(3, 25, 3, 3);
            Contentpnl.Name = "Contentpnl";
            Contentpnl.Size = new Size(660, 340);
            Contentpnl.TabIndex = 0;
            // 
            // Studentlbl
            // 
            Studentlbl.AutoSize = true;
            Studentlbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Studentlbl.Location = new Point(0, 0);
            Studentlbl.Name = "Studentlbl";
            Studentlbl.TabIndex = 0;
            // 
            // Unitslbl
            // 
            Unitslbl.AutoSize = true;
            Unitslbl.Location = new Point(0, 25);
            Unitslbl.Name = "Unitslbl";
            Unitslbl.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 65);
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Available subjects:";
            // 
            // Subjectsclb
            // 
            Subjectsclb.CheckOnClick = true;
            Subjectsclb.FormattingEnabled = true;
            Subjectsclb.Location = new Point(0, 87);
            Subjectsclb.Name = "Subjectsclb";
            Subjectsclb.Size = new Size(330, 184);
            Subjectsclb.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(360, 65);
            label3.Name = "label3";
            label3.TabIndex = 4;
            label3.Text = "Already enrolled:";
            // 
            // Enrolledlst
            // 
            Enrolledlst.BackColor = Color.Honeydew;
            Enrolledlst.ForeColor = Color.DarkGreen;
            Enrolledlst.FormattingEnabled = true;
            Enrolledlst.Location = new Point(360, 87);
            Enrolledlst.Name = "Enrolledlst";
            Enrolledlst.SelectionMode = SelectionMode.None;
            Enrolledlst.Size = new Size(300, 184);
            Enrolledlst.TabIndex = 5;
            Enrolledlst.TabStop = false;
            // 
            // Enrollbtn
            // 
            // Centered under the two lists: (660 - 160) / 2 = 250.
            Enrollbtn.Location = new Point(250, 295);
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
            Controls.Add(Rootlay);
            Name = "EnrollSubjectfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enroll in Subject";
            Contentpnl.ResumeLayout(false);
            Contentpnl.PerformLayout();
            Rootlay.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel Rootlay;
        private Panel Contentpnl;
        private Label Studentlbl;
        private Label Unitslbl;
        private Label label2;
        private CheckedListBox Subjectsclb;
        private Label label3;
        private ListBox Enrolledlst;
        private Button Enrollbtn;
    }
}
