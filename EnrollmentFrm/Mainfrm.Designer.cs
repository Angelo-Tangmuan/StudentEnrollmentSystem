namespace EnrollmentFrm
{
    partial class Main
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
            tabControl = new TabControl();
            Toppnl = new Panel();
            Userlbl = new Label();
            Logoutbtn = new Button();
            Toppnl.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Dock = DockStyle.Fill;
            tabControl.ItemSize = new Size(180, 30);
            tabControl.Location = new Point(0, 36);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            tabControl.Size = new Size(800, 464);
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.TabIndex = 0;
            // 
            // Toppnl
            // 
            Toppnl.Controls.Add(Userlbl);
            Toppnl.Controls.Add(Logoutbtn);
            Toppnl.Dock = DockStyle.Top;
            Toppnl.Location = new Point(0, 0);
            Toppnl.Name = "Toppnl";
            Toppnl.Size = new Size(800, 36);
            Toppnl.TabIndex = 1;
            // 
            // Userlbl
            // 
            Userlbl.AutoSize = true;
            Userlbl.Location = new Point(12, 10);
            Userlbl.Name = "Userlbl";
            Userlbl.TabIndex = 0;
            // 
            // Logoutbtn
            // 
            Logoutbtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Logoutbtn.Location = new Point(698, 5);
            Logoutbtn.Name = "Logoutbtn";
            Logoutbtn.Size = new Size(90, 26);
            Logoutbtn.TabIndex = 1;
            Logoutbtn.Text = "Log out";
            Logoutbtn.UseVisualStyleBackColor = true;
            Logoutbtn.Click += Logoutbtn_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(tabControl);
            Controls.Add(Toppnl);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Enrollment System";
            Toppnl.ResumeLayout(false);
            Toppnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private Panel Toppnl;
        private Label Userlbl;
        private Button Logoutbtn;
    }
}
