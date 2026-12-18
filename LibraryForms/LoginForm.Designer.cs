namespace LibraryForms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblLoginAs = new Label();
            rbAdmin = new RadioButton();
            rbStudent = new RadioButton();
            lblId = new Label();
            txtId = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
             
            lblLoginAs.AutoSize = true;
            lblLoginAs.Location = new Point(99, 34);
            lblLoginAs.Name = "lblLoginAs";
            lblLoginAs.Size = new Size(82, 25);
            lblLoginAs.TabIndex = 0;
            lblLoginAs.Text = "Login as:";
            
            rbAdmin.AutoSize = true;
            rbAdmin.Checked = true;
            rbAdmin.Location = new Point(99, 62);
            rbAdmin.Name = "rbAdmin";
            rbAdmin.Size = new Size(90, 29);
            rbAdmin.TabIndex = 1;
            rbAdmin.TabStop = true;
            rbAdmin.Text = "Admin";
            
            rbStudent.AutoSize = true;
            rbStudent.Location = new Point(218, 62);
            rbStudent.Name = "rbStudent";
            rbStudent.Size = new Size(98, 29);
            rbStudent.TabIndex = 2;
            rbStudent.Text = "Student";
             
            lblId.AutoSize = true;
            lblId.Location = new Point(99, 125);
            lblId.Name = "lblId";
            lblId.Size = new Size(237, 25);
            lblId.TabIndex = 3;
            lblId.Text = "Admin ID / Student number:";
             
            txtId.BackColor = Color.GhostWhite;
            txtId.Location = new Point(99, 153);
            txtId.Name = "txtId";
            txtId.Size = new Size(260, 31);
            txtId.TabIndex = 4;
             
            btnLogin.BackColor = Color.Purple;
            btnLogin.ForeColor = SystemColors.ButtonHighlight;
            btnLogin.Location = new Point(99, 202);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(260, 46);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
             
            AcceptButton = btnLogin;
            BackColor = Color.Lavender;
            ClientSize = new Size(450, 260);
            Controls.Add(lblLoginAs);
            Controls.Add(rbAdmin);
            Controls.Add(rbStudent);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System - Login";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblLoginAs;
        private RadioButton rbAdmin;
        private RadioButton rbStudent;
        private Label lblId;
        private TextBox txtId;
        private Button btnLogin;
    }
}
