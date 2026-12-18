namespace EnrollmentFrm
{
    partial class Loginfrm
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
            Titlelbl = new Label();
            Subtitlelbl = new Label();
            label1 = new Label();
            Usernametxt = new TextBox();
            label2 = new Label();
            Passwordtxt = new TextBox();
            Loginbtn = new Button();
            Hintlbl = new Label();
            SuspendLayout();
            // 
            // Titlelbl
            // 
            Titlelbl.AutoSize = true;
            Titlelbl.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            Titlelbl.Location = new Point(38, 24);
            Titlelbl.Name = "Titlelbl";
            Titlelbl.TabIndex = 0;
            Titlelbl.Text = "Student Enrollment System";
            // 
            // Subtitlelbl
            // 
            Subtitlelbl.AutoSize = true;
            Subtitlelbl.Location = new Point(40, 62);
            Subtitlelbl.Name = "Subtitlelbl";
            Subtitlelbl.TabIndex = 1;
            Subtitlelbl.Text = "Log in to continue.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 105);
            label1.Name = "label1";
            label1.TabIndex = 2;
            label1.Text = "Username:";
            // 
            // Usernametxt
            // 
            Usernametxt.Location = new Point(40, 125);
            Usernametxt.Name = "Usernametxt";
            Usernametxt.Size = new Size(300, 23);
            Usernametxt.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 160);
            label2.Name = "label2";
            label2.TabIndex = 4;
            label2.Text = "Password:";
            // 
            // Passwordtxt
            // 
            Passwordtxt.Location = new Point(40, 180);
            Passwordtxt.Name = "Passwordtxt";
            Passwordtxt.Size = new Size(300, 23);
            Passwordtxt.TabIndex = 5;
            Passwordtxt.UseSystemPasswordChar = true;
            // 
            // Loginbtn
            // 
            Loginbtn.Location = new Point(40, 225);
            Loginbtn.Name = "Loginbtn";
            Loginbtn.Size = new Size(300, 36);
            Loginbtn.TabIndex = 6;
            Loginbtn.Text = "Log in";
            Loginbtn.UseVisualStyleBackColor = true;
            Loginbtn.Click += Loginbtn_Click;
            // 
            // Hintlbl
            // 
            Hintlbl.AutoSize = true;
            Hintlbl.ForeColor = SystemColors.GrayText;
            Hintlbl.Location = new Point(40, 275);
            Hintlbl.Name = "Hintlbl";
            Hintlbl.TabIndex = 7;
            Hintlbl.Text = "Students: your username is your student number.";
            // 
            // Loginfrm
            // 
            AcceptButton = Loginbtn;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 315);
            Controls.Add(Titlelbl);
            Controls.Add(Subtitlelbl);
            Controls.Add(label1);
            Controls.Add(Usernametxt);
            Controls.Add(label2);
            Controls.Add(Passwordtxt);
            Controls.Add(Loginbtn);
            Controls.Add(Hintlbl);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Loginfrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log in";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Titlelbl;
        private Label Subtitlelbl;
        private Label label1;
        private TextBox Usernametxt;
        private Label label2;
        private TextBox Passwordtxt;
        private Button Loginbtn;
        private Label Hintlbl;
    }
}
