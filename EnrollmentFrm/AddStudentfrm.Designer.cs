namespace EnrollmentFrm
{
    partial class AddStudentfrm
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
            label1 = new Label();
            FirstNametxt = new TextBox();
            label2 = new Label();
            MiddleNametxt = new TextBox();
            label3 = new Label();
            LastNametxt = new TextBox();
            label4 = new Label();
            Programcmb = new ComboBox();
            label5 = new Label();
            Yearcmb = new ComboBox();
            label6 = new Label();
            Sectioncmb = new ComboBox();
            Savebtn = new Button();
            Resultpnl = new Panel();
            label7 = new Label();
            StudentNumberResulttxt = new TextBox();
            label8 = new Label();
            PasswordResulttxt = new TextBox();
            Hintlbl = new Label();
            Rootlay.SuspendLayout();
            Contentpnl.SuspendLayout();
            Resultpnl.SuspendLayout();
            SuspendLayout();
            // 
            // Rootlay
            // 
            // A 3 x 3 grid: the inputs sit in the middle cell, so they are centered
            // both ways. The result panel sits in the cell below, so it never moves the inputs.
            Rootlay.ColumnCount = 3;
            Rootlay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            Rootlay.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Rootlay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            Rootlay.RowCount = 3;
            Rootlay.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            Rootlay.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Rootlay.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            Rootlay.Controls.Add(Contentpnl, 1, 1);
            Rootlay.Controls.Add(Resultpnl, 1, 2);
            Rootlay.Dock = DockStyle.Fill;
            Rootlay.Location = new Point(0, 0);
            Rootlay.Name = "Rootlay";
            Rootlay.Size = new Size(800, 450);
            Rootlay.TabIndex = 0;
            // 
            // Contentpnl
            // 
            Contentpnl.Anchor = AnchorStyles.None;
            Contentpnl.Controls.Add(label1);
            Contentpnl.Controls.Add(FirstNametxt);
            Contentpnl.Controls.Add(label2);
            Contentpnl.Controls.Add(MiddleNametxt);
            Contentpnl.Controls.Add(label3);
            Contentpnl.Controls.Add(LastNametxt);
            Contentpnl.Controls.Add(label4);
            Contentpnl.Controls.Add(Programcmb);
            Contentpnl.Controls.Add(label5);
            Contentpnl.Controls.Add(Yearcmb);
            Contentpnl.Controls.Add(label6);
            Contentpnl.Controls.Add(Sectioncmb);
            Contentpnl.Controls.Add(Savebtn);
            Contentpnl.Name = "Contentpnl";
            Contentpnl.Size = new Size(660, 235);
            Contentpnl.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.TabIndex = 0;
            label1.Text = "First name:";
            // 
            // FirstNametxt
            // 
            FirstNametxt.Location = new Point(0, 20);
            FirstNametxt.Name = "FirstNametxt";
            FirstNametxt.Size = new Size(280, 23);
            FirstNametxt.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 60);
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Middle name:";
            // 
            // MiddleNametxt
            // 
            MiddleNametxt.Location = new Point(0, 80);
            MiddleNametxt.Name = "MiddleNametxt";
            MiddleNametxt.Size = new Size(280, 23);
            MiddleNametxt.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 120);
            label3.Name = "label3";
            label3.TabIndex = 4;
            label3.Text = "Last name:";
            // 
            // LastNametxt
            // 
            LastNametxt.Location = new Point(0, 140);
            LastNametxt.Name = "LastNametxt";
            LastNametxt.Size = new Size(280, 23);
            LastNametxt.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(320, 0);
            label4.Name = "label4";
            label4.TabIndex = 6;
            label4.Text = "Program:";
            // 
            // Programcmb
            // 
            Programcmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Programcmb.DropDownWidth = 340;
            Programcmb.FormattingEnabled = true;
            Programcmb.Location = new Point(320, 20);
            Programcmb.Name = "Programcmb";
            Programcmb.Size = new Size(340, 23);
            Programcmb.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(320, 60);
            label5.Name = "label5";
            label5.TabIndex = 8;
            label5.Text = "Year level:";
            // 
            // Yearcmb
            // 
            Yearcmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Yearcmb.FormattingEnabled = true;
            Yearcmb.Items.AddRange(new object[] { "1", "2", "3", "4" });
            Yearcmb.Location = new Point(320, 80);
            Yearcmb.Name = "Yearcmb";
            Yearcmb.Size = new Size(340, 23);
            Yearcmb.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(320, 120);
            label6.Name = "label6";
            label6.TabIndex = 10;
            label6.Text = "Section:";
            // 
            // Sectioncmb
            // 
            Sectioncmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Sectioncmb.FormattingEnabled = true;
            Sectioncmb.Location = new Point(320, 140);
            Sectioncmb.Name = "Sectioncmb";
            Sectioncmb.Size = new Size(340, 23);
            Sectioncmb.TabIndex = 6;
            // 
            // Savebtn
            // 
            // Centered under both columns: (660 - 200) / 2 = 230.
            Savebtn.Location = new Point(230, 195);
            Savebtn.Name = "Savebtn";
            Savebtn.Size = new Size(200, 40);
            Savebtn.TabIndex = 7;
            Savebtn.Text = "Add Student";
            Savebtn.UseVisualStyleBackColor = true;
            Savebtn.Click += Savebtn_Click;
            // 
            // Resultpnl
            // 
            Resultpnl.Anchor = AnchorStyles.Top;
            Resultpnl.Controls.Add(label7);
            Resultpnl.Controls.Add(StudentNumberResulttxt);
            Resultpnl.Controls.Add(label8);
            Resultpnl.Controls.Add(PasswordResulttxt);
            Resultpnl.Controls.Add(Hintlbl);
            Resultpnl.Margin = new Padding(3, 12, 3, 3);
            Resultpnl.Name = "Resultpnl";
            Resultpnl.Size = new Size(660, 70);
            Resultpnl.TabIndex = 1;
            Resultpnl.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.TabIndex = 0;
            label7.Text = "Student number:";
            // 
            // StudentNumberResulttxt
            // 
            StudentNumberResulttxt.Location = new Point(0, 20);
            StudentNumberResulttxt.Name = "StudentNumberResulttxt";
            StudentNumberResulttxt.ReadOnly = true;
            StudentNumberResulttxt.Size = new Size(300, 23);
            StudentNumberResulttxt.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(360, 0);
            label8.Name = "label8";
            label8.TabIndex = 2;
            label8.Text = "Temporary password:";
            // 
            // PasswordResulttxt
            // 
            PasswordResulttxt.Location = new Point(360, 20);
            PasswordResulttxt.Name = "PasswordResulttxt";
            PasswordResulttxt.ReadOnly = true;
            PasswordResulttxt.Size = new Size(300, 23);
            PasswordResulttxt.TabIndex = 3;
            // 
            // Hintlbl
            // 
            Hintlbl.AutoSize = false;
            Hintlbl.ForeColor = SystemColors.GrayText;
            Hintlbl.Location = new Point(0, 50);
            Hintlbl.Name = "Hintlbl";
            Hintlbl.Size = new Size(660, 18);
            Hintlbl.TabIndex = 4;
            Hintlbl.Text = "Give these to the student. The password cannot be shown again.";
            // 
            // AddStudentfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Rootlay);
            Name = "AddStudentfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Student";
            Resultpnl.ResumeLayout(false);
            Resultpnl.PerformLayout();
            Contentpnl.ResumeLayout(false);
            Contentpnl.PerformLayout();
            Rootlay.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel Rootlay;
        private Panel Contentpnl;
        private Label label1;
        private TextBox FirstNametxt;
        private Label label2;
        private TextBox MiddleNametxt;
        private Label label3;
        private TextBox LastNametxt;
        private Label label4;
        private ComboBox Programcmb;
        private Label label5;
        private ComboBox Yearcmb;
        private Label label6;
        private ComboBox Sectioncmb;
        private Button Savebtn;
        private Panel Resultpnl;
        private Label label7;
        private TextBox StudentNumberResulttxt;
        private Label label8;
        private TextBox PasswordResulttxt;
        private Label Hintlbl;
    }
}
