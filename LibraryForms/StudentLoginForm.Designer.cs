namespace LibraryForms
{
    partial class StudentLoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblPrompt = new Label();
            txtId = new TextBox();
            btnLogin = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(224, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Portal";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrompt.ForeColor = Color.Black;
            lblPrompt.Location = new Point(293, 91);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(165, 28);
            lblPrompt.TabIndex = 1;
            lblPrompt.Text = "Student number";
            lblPrompt.Click += lblPrompt_Click;
            // 
            // txtId
            // 
            txtId.BackColor = Color.GhostWhite;
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 11F);
            txtId.ForeColor = Color.Black;
            txtId.Location = new Point(293, 122);
            txtId.Name = "txtId";
            txtId.Size = new Size(300, 37);
            txtId.TabIndex = 2;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Purple;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(293, 179);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 48);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Lavender;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.Black;
            btnBack.Location = new Point(293, 242);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(300, 40);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // StudentLoginForm
            // 
            AcceptButton = btnLogin;
            BackColor = Color.GhostWhite;
            CancelButton = btnBack;
            ClientSize = new Size(870, 378);
            Controls.Add(lblTitle);
            Controls.Add(lblPrompt);
            Controls.Add(txtId);
            Controls.Add(btnLogin);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "StudentLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library - Student Login";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblPrompt;
        private TextBox txtId;
        private Button btnLogin;
        private Button btnBack;
    }
}
