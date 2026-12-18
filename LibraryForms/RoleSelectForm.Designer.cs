namespace LibraryForms
{
    partial class RoleSelectForm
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
            btnStudent = new Button();
            btnAdmin = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.GhostWhite;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(246, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Library Management System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStudent
            // 
            btnStudent.BackColor = Color.Purple;
            btnStudent.Cursor = Cursors.Hand;
            btnStudent.FlatAppearance.BorderSize = 0;
            btnStudent.FlatStyle = FlatStyle.Flat;
            btnStudent.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudent.ForeColor = Color.White;
            btnStudent.Location = new Point(300, 136);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(300, 48);
            btnStudent.TabIndex = 1;
            btnStudent.Text = "Student login";
            btnStudent.UseVisualStyleBackColor = false;
            btnStudent.Click += btnStudent_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.Purple;
            btnAdmin.Cursor = Cursors.Hand;
            btnAdmin.FlatAppearance.BorderSize = 0;
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdmin.ForeColor = Color.White;
            btnAdmin.Location = new Point(300, 199);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(300, 48);
            btnAdmin.TabIndex = 2;
            btnAdmin.Text = "Admin login";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // RoleSelectForm
            // 
            BackColor = Color.GhostWhite;
            ClientSize = new Size(870, 378);
            Controls.Add(lblTitle);
            Controls.Add(btnStudent);
            Controls.Add(btnAdmin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "RoleSelectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            ResumeLayout(false);
        }

        private Label lblTitle;
        private Button btnStudent;
        private Button btnAdmin;
    }
}
