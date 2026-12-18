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
            Rolepnl = new Panel();
            Studentbtn = new Button();
            Facultybtn = new Button();
            Loginpnl = new Panel();
            Usernamelbl = new Label();
            Usernametxt = new TextBox();
            Passwordlbl = new Label();
            Passwordtxt = new TextBox();
            Loginbtn = new Button();
            Backbtn = new Button();
            Rolepnl.SuspendLayout();
            Loginpnl.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelbl
            // 
            Titlelbl.AutoSize = false;
            Titlelbl.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            Titlelbl.Location = new Point(0, 24);
            Titlelbl.Name = "Titlelbl";
            Titlelbl.Size = new Size(380, 36);
            Titlelbl.TabIndex = 0;
            Titlelbl.Text = "Student Enrollment System";
            Titlelbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Subtitlelbl
            // 
            Subtitlelbl.AutoSize = false;
            Subtitlelbl.Location = new Point(0, 66);
            Subtitlelbl.Name = "Subtitlelbl";
            Subtitlelbl.Size = new Size(380, 20);
            Subtitlelbl.TabIndex = 1;
            Subtitlelbl.Text = "Please select your role.";
            Subtitlelbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Rolepnl
            // 
            Rolepnl.Controls.Add(Studentbtn);
            Rolepnl.Controls.Add(Facultybtn);
            Rolepnl.Location = new Point(0, 105);
            Rolepnl.Name = "Rolepnl";
            Rolepnl.Size = new Size(380, 225);
            Rolepnl.TabIndex = 2;
            // 
            // Studentbtn
            // 
            Studentbtn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            Studentbtn.Location = new Point(40, 25);
            Studentbtn.Name = "Studentbtn";
            Studentbtn.Size = new Size(300, 60);
            Studentbtn.TabIndex = 0;
            Studentbtn.Text = "Student";
            Studentbtn.UseVisualStyleBackColor = true;
            Studentbtn.Click += Studentbtn_Click;
            // 
            // Facultybtn
            // 
            Facultybtn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            Facultybtn.Location = new Point(40, 105);
            Facultybtn.Name = "Facultybtn";
            Facultybtn.Size = new Size(300, 60);
            Facultybtn.TabIndex = 1;
            Facultybtn.Text = "Faculty";
            Facultybtn.UseVisualStyleBackColor = true;
            Facultybtn.Click += Facultybtn_Click;
            // 
            // Loginpnl
            // 
            Loginpnl.Controls.Add(Usernamelbl);
            Loginpnl.Controls.Add(Usernametxt);
            Loginpnl.Controls.Add(Passwordlbl);
            Loginpnl.Controls.Add(Passwordtxt);
            Loginpnl.Controls.Add(Loginbtn);
            Loginpnl.Controls.Add(Backbtn);
            Loginpnl.Location = new Point(0, 105);
            Loginpnl.Name = "Loginpnl";
            Loginpnl.Size = new Size(380, 225);
            Loginpnl.TabIndex = 3;
            Loginpnl.Visible = false;
            // 
            // Usernamelbl
            // 
            Usernamelbl.AutoSize = true;
            Usernamelbl.Location = new Point(40, 0);
            Usernamelbl.Name = "Usernamelbl";
            Usernamelbl.TabIndex = 0;
            Usernamelbl.Text = "Username:";
            // 
            // Usernametxt
            // 
            Usernametxt.Location = new Point(40, 20);
            Usernametxt.Name = "Usernametxt";
            Usernametxt.Size = new Size(300, 23);
            Usernametxt.TabIndex = 1;
            // 
            // Passwordlbl
            // 
            Passwordlbl.AutoSize = true;
            Passwordlbl.Location = new Point(40, 55);
            Passwordlbl.Name = "Passwordlbl";
            Passwordlbl.TabIndex = 2;
            Passwordlbl.Text = "Password:";
            // 
            // Passwordtxt
            // 
            Passwordtxt.Location = new Point(40, 75);
            Passwordtxt.Name = "Passwordtxt";
            Passwordtxt.Size = new Size(300, 23);
            Passwordtxt.TabIndex = 2;
            Passwordtxt.UseSystemPasswordChar = true;
            // 
            // Loginbtn
            // 
            Loginbtn.Location = new Point(40, 120);
            Loginbtn.Name = "Loginbtn";
            Loginbtn.Size = new Size(300, 36);
            Loginbtn.TabIndex = 3;
            Loginbtn.Text = "Log in";
            Loginbtn.UseVisualStyleBackColor = true;
            Loginbtn.Click += Loginbtn_Click;
            // 
            // Backbtn
            // 
            Backbtn.Location = new Point(40, 164);
            Backbtn.Name = "Backbtn";
            Backbtn.Size = new Size(300, 30);
            Backbtn.TabIndex = 4;
            Backbtn.Text = "Back";
            Backbtn.UseVisualStyleBackColor = true;
            Backbtn.Click += Backbtn_Click;
            // 
            // Loginfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 335);
            Controls.Add(Titlelbl);
            Controls.Add(Subtitlelbl);
            Controls.Add(Rolepnl);
            Controls.Add(Loginpnl);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Loginfrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log in";
            Rolepnl.ResumeLayout(false);
            Loginpnl.ResumeLayout(false);
            Loginpnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label Titlelbl;
        private Label Subtitlelbl;
        private Panel Rolepnl;
        private Button Studentbtn;
        private Button Facultybtn;
        private Panel Loginpnl;
        private Label Usernamelbl;
        private TextBox Usernametxt;
        private Label Passwordlbl;
        private TextBox Passwordtxt;
        private Button Loginbtn;
        private Button Backbtn;
    }
}
