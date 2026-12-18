namespace LibraryForms
{
    partial class AdminPortalForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabs = new TabControl();
            tabBooks = new TabPage();
            gBooks = new DataGridView();
            pnlBooks = new Panel();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblCopies = new Label();
            txtCopies = new TextBox();
            btnAddBook = new Button();
            btnDeleteBook = new Button();
            tabIssue = new TabPage();
            gBorrow = new DataGridView();
            pnlIssue = new Panel();
            lblIssueStudent = new Label();
            txtIssueStudent = new TextBox();
            lblIssueBook = new Label();
            txtIssueBook = new TextBox();
            btnIssue = new Button();
            btnReturn = new Button();
            tabStudents = new TabPage();
            gStudents = new DataGridView();
            pnlStudents = new Panel();
            lblRegNo = new Label();
            txtRegNo = new TextBox();
            lblRegName = new Label();
            txtRegName = new TextBox();
            btnRegister = new Button();
            tabs.SuspendLayout();
            tabBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gBooks).BeginInit();
            pnlBooks.SuspendLayout();
            tabIssue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gBorrow).BeginInit();
            pnlIssue.SuspendLayout();
            tabStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gStudents).BeginInit();
            pnlStudents.SuspendLayout();
            SuspendLayout();
            
            tabs.Controls.Add(tabBooks);
            tabs.Controls.Add(tabIssue);
            tabs.Controls.Add(tabStudents);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(900, 520);
            tabs.TabIndex = 0;
            tabs.SelectedIndexChanged += tabs_SelectedIndexChanged;
            
            tabBooks.Controls.Add(gBooks);
            tabBooks.Controls.Add(pnlBooks);
            tabBooks.Location = new Point(4, 34);
            tabBooks.Name = "tabBooks";
            tabBooks.Size = new Size(892, 482);
            tabBooks.TabIndex = 0;
            tabBooks.Text = "Books";
            
            gBooks.BackgroundColor = Color.GhostWhite;
            gBooks.ColumnHeadersHeight = 34;
            gBooks.Dock = DockStyle.Fill;
            gBooks.Location = new Point(0, 48);
            gBooks.Name = "gBooks";
            gBooks.RowHeadersWidth = 62;
            gBooks.Size = new Size(892, 434);
            gBooks.TabIndex = 0;
             
            pnlBooks.BackColor = Color.Lavender;
            pnlBooks.Controls.Add(lblTitle);
            pnlBooks.Controls.Add(txtTitle);
            pnlBooks.Controls.Add(lblAuthor);
            pnlBooks.Controls.Add(txtAuthor);
            pnlBooks.Controls.Add(lblCopies);
            pnlBooks.Controls.Add(txtCopies);
            pnlBooks.Controls.Add(btnAddBook);
            pnlBooks.Controls.Add(btnDeleteBook);
            pnlBooks.Dock = DockStyle.Top;
            pnlBooks.Location = new Point(0, 0);
            pnlBooks.Name = "pnlBooks";
            pnlBooks.Size = new Size(892, 48);
            pnlBooks.TabIndex = 1;
            
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(10, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(44, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";
             
            txtTitle.Location = new Point(60, 12);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(180, 31);
            txtTitle.TabIndex = 1;
             
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(250, 15);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "Author";
            
            txtAuthor.Location = new Point(319, 13);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(160, 31);
            txtAuthor.TabIndex = 3;
             
            lblCopies.AutoSize = true;
            lblCopies.Location = new Point(485, 15);
            lblCopies.Name = "lblCopies";
            lblCopies.Size = new Size(66, 25);
            lblCopies.TabIndex = 4;
            lblCopies.Text = "Copies";
            
            txtCopies.Location = new Point(557, 13);
            txtCopies.Name = "txtCopies";
            txtCopies.Size = new Size(50, 31);
            txtCopies.TabIndex = 5;
             
            btnAddBook.BackColor = Color.Purple;
            btnAddBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddBook.ForeColor = SystemColors.Control;
            btnAddBook.Location = new Point(627, 7);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(130, 36);
            btnAddBook.TabIndex = 6;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
             
            btnDeleteBook.BackColor = Color.Purple;
            btnDeleteBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteBook.ForeColor = SystemColors.Control;
            btnDeleteBook.Location = new Point(759, 6);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(130, 36);
            btnDeleteBook.TabIndex = 7;
            btnDeleteBook.Text = "Delete selected";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            
            tabIssue.Controls.Add(gBorrow);
            tabIssue.Controls.Add(pnlIssue);
            tabIssue.Location = new Point(4, 34);
            tabIssue.Name = "tabIssue";
            tabIssue.Size = new Size(892, 482);
            tabIssue.TabIndex = 1;
            tabIssue.Text = "Issue / Return";
            
            gBorrow.BackgroundColor = Color.GhostWhite;
            gBorrow.ColumnHeadersHeight = 34;
            gBorrow.Dock = DockStyle.Fill;
            gBorrow.Location = new Point(0, 48);
            gBorrow.Name = "gBorrow";
            gBorrow.RowHeadersWidth = 62;
            gBorrow.Size = new Size(892, 434);
            gBorrow.TabIndex = 0;
            
            pnlIssue.BackColor = Color.Lavender;
            pnlIssue.Controls.Add(lblIssueStudent);
            pnlIssue.Controls.Add(txtIssueStudent);
            pnlIssue.Controls.Add(lblIssueBook);
            pnlIssue.Controls.Add(txtIssueBook);
            pnlIssue.Controls.Add(btnIssue);
            pnlIssue.Controls.Add(btnReturn);
            pnlIssue.Dock = DockStyle.Top;
            pnlIssue.Location = new Point(0, 0);
            pnlIssue.Name = "pnlIssue";
            pnlIssue.Size = new Size(892, 48);
            pnlIssue.TabIndex = 1;
             
            lblIssueStudent.AutoSize = true;
            lblIssueStudent.Location = new Point(10, 15);
            lblIssueStudent.Name = "lblIssueStudent";
            lblIssueStudent.Size = new Size(103, 25);
            lblIssueStudent.TabIndex = 0;
            lblIssueStudent.Text = "Student no.";
             
            txtIssueStudent.Location = new Point(109, 12);
            txtIssueStudent.Name = "txtIssueStudent";
            txtIssueStudent.Size = new Size(170, 31);
            txtIssueStudent.TabIndex = 1;
             
            lblIssueBook.AutoSize = true;
            lblIssueBook.Location = new Point(285, 15);
            lblIssueBook.Name = "lblIssueBook";
            lblIssueBook.Size = new Size(76, 25);
            lblIssueBook.TabIndex = 2;
            lblIssueBook.Text = "Book ID";
             
            txtIssueBook.Location = new Point(367, 12);
            txtIssueBook.Name = "txtIssueBook";
            txtIssueBook.Size = new Size(50, 31);
            txtIssueBook.TabIndex = 3;
            
            btnIssue.BackColor = Color.Purple;
            btnIssue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIssue.ForeColor = SystemColors.Control;
            btnIssue.Location = new Point(469, 9);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(130, 36);
            btnIssue.TabIndex = 4;
            btnIssue.Text = "Issue";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
             
            btnReturn.BackColor = Color.Purple;
            btnReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = SystemColors.Control;
            btnReturn.Location = new Point(616, 9);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(130, 36);
            btnReturn.TabIndex = 5;
            btnReturn.Text = "Return selected";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
             
            tabStudents.Controls.Add(gStudents);
            tabStudents.Controls.Add(pnlStudents);
            tabStudents.Location = new Point(4, 34);
            tabStudents.Name = "tabStudents";
            tabStudents.Size = new Size(892, 482);
            tabStudents.TabIndex = 2;
            tabStudents.Text = "Students";
             
            gStudents.BackgroundColor = Color.GhostWhite;
            gStudents.ColumnHeadersHeight = 34;
            gStudents.Dock = DockStyle.Fill;
            gStudents.Location = new Point(0, 48);
            gStudents.Name = "gStudents";
            gStudents.RowHeadersWidth = 62;
            gStudents.Size = new Size(892, 434);
            gStudents.TabIndex = 0;
            
            pnlStudents.BackColor = Color.Lavender;
            pnlStudents.Controls.Add(lblRegNo);
            pnlStudents.Controls.Add(txtRegNo);
            pnlStudents.Controls.Add(lblRegName);
            pnlStudents.Controls.Add(txtRegName);
            pnlStudents.Controls.Add(btnRegister);
            pnlStudents.Dock = DockStyle.Top;
            pnlStudents.Location = new Point(0, 0);
            pnlStudents.Name = "pnlStudents";
            pnlStudents.Size = new Size(892, 48);
            pnlStudents.TabIndex = 1;
             
            lblRegNo.AutoSize = true;
            lblRegNo.Location = new Point(10, 15);
            lblRegNo.Name = "lblRegNo";
            lblRegNo.Size = new Size(103, 25);
            lblRegNo.TabIndex = 0;
            lblRegNo.Text = "Student no.";
             
            txtRegNo.Location = new Point(119, 12);
            txtRegNo.Name = "txtRegNo";
            txtRegNo.Size = new Size(170, 31);
            txtRegNo.TabIndex = 1;
            
            lblRegName.AutoSize = true;
            lblRegName.Location = new Point(297, 15);
            lblRegName.Name = "lblRegName";
            lblRegName.Size = new Size(59, 25);
            lblRegName.TabIndex = 2;
            lblRegName.Text = "Name";
             
            txtRegName.Location = new Point(362, 12);
            txtRegName.Name = "txtRegName";
            txtRegName.Size = new Size(200, 31);
            txtRegName.TabIndex = 3;
             
            btnRegister.BackColor = Color.Purple;
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.Control;
            btnRegister.Location = new Point(619, 9);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(130, 36);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
             
            ClientSize = new Size(900, 520);
            Controls.Add(tabs);
            Name = "AdminPortalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library - Admin Portal";
            Load += AdminPortalForm_Load;
            tabs.ResumeLayout(false);
            tabBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gBooks).EndInit();
            pnlBooks.ResumeLayout(false);
            pnlBooks.PerformLayout();
            tabIssue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gBorrow).EndInit();
            pnlIssue.ResumeLayout(false);
            pnlIssue.PerformLayout();
            tabStudents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gStudents).EndInit();
            pnlStudents.ResumeLayout(false);
            pnlStudents.PerformLayout();
            ResumeLayout(false);
        }

        private TabControl tabs;
        private TabPage tabBooks, tabIssue, tabStudents;
        private DataGridView gBooks, gBorrow, gStudents;
        private Panel pnlBooks, pnlIssue, pnlStudents;
        private Label lblTitle, lblAuthor, lblCopies, lblIssueStudent, lblIssueBook, lblRegNo, lblRegName;
        private TextBox txtTitle, txtAuthor, txtCopies, txtIssueStudent, txtIssueBook, txtRegNo, txtRegName;
        private Button btnAddBook, btnDeleteBook, btnIssue, btnReturn, btnRegister;
    }
}
