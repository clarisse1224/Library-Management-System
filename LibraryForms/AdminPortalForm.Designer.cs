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
            // 
            // tabs
            // 
            tabs.Controls.Add(tabBooks);
            tabs.Controls.Add(tabIssue);
            tabs.Controls.Add(tabStudents);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(900, 520);
            tabs.TabIndex = 0;
            // 
            // tabBooks
            // 
            tabBooks.Controls.Add(gBooks);
            tabBooks.Controls.Add(pnlBooks);
            tabBooks.Location = new Point(4, 34);
            tabBooks.Name = "tabBooks";
            tabBooks.Size = new Size(892, 482);
            tabBooks.TabIndex = 0;
            tabBooks.Text = "Books";
            // 
            // gBooks
            // 
            gBooks.BackgroundColor = Color.GhostWhite;
            gBooks.ColumnHeadersHeight = 34;
            gBooks.Dock = DockStyle.Fill;
            gBooks.Location = new Point(0, 48);
            gBooks.Name = "gBooks";
            gBooks.RowHeadersWidth = 62;
            gBooks.Size = new Size(892, 434);
            gBooks.TabIndex = 0;
            // 
            // pnlBooks
            // 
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
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(10, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(44, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(55, 12);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(180, 31);
            txtTitle.TabIndex = 1;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(250, 15);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "Author";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(323, 14);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(160, 31);
            txtAuthor.TabIndex = 3;
            // 
            // lblCopies
            // 
            lblCopies.AutoSize = true;
            lblCopies.Location = new Point(501, 15);
            lblCopies.Name = "lblCopies";
            lblCopies.Size = new Size(66, 25);
            lblCopies.TabIndex = 4;
            lblCopies.Text = "Copies";
            // 
            // txtCopies
            // 
            txtCopies.Location = new Point(573, 12);
            txtCopies.Name = "txtCopies";
            txtCopies.Size = new Size(50, 31);
            txtCopies.TabIndex = 5;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.Purple;
            btnAddBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddBook.ForeColor = SystemColors.Control;
            btnAddBook.Location = new Point(654, 10);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(100, 35);
            btnAddBook.TabIndex = 6;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.Purple;
            btnDeleteBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteBook.ForeColor = SystemColors.Control;
            btnDeleteBook.Location = new Point(760, 10);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(100, 35);
            btnDeleteBook.TabIndex = 7;
            btnDeleteBook.Text = "Delete selected";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // tabIssue
            // 
            tabIssue.Controls.Add(gBorrow);
            tabIssue.Controls.Add(pnlIssue);
            tabIssue.Location = new Point(4, 34);
            tabIssue.Name = "tabIssue";
            tabIssue.Size = new Size(892, 482);
            tabIssue.TabIndex = 1;
            tabIssue.Text = "Issue / Return";
            // 
            // gBorrow
            // 
            gBorrow.BackgroundColor = Color.GhostWhite;
            gBorrow.ColumnHeadersHeight = 34;
            gBorrow.Dock = DockStyle.Fill;
            gBorrow.Location = new Point(0, 48);
            gBorrow.Name = "gBorrow";
            gBorrow.RowHeadersWidth = 62;
            gBorrow.Size = new Size(892, 434);
            gBorrow.TabIndex = 0;
            // 
            // pnlIssue
            // 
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
            // 
            // lblIssueStudent
            // 
            lblIssueStudent.AutoSize = true;
            lblIssueStudent.Location = new Point(10, 15);
            lblIssueStudent.Name = "lblIssueStudent";
            lblIssueStudent.Size = new Size(103, 25);
            lblIssueStudent.TabIndex = 0;
            lblIssueStudent.Text = "Student no.";
            // 
            // txtIssueStudent
            // 
            txtIssueStudent.Location = new Point(117, 12);
            txtIssueStudent.Name = "txtIssueStudent";
            txtIssueStudent.Size = new Size(170, 31);
            txtIssueStudent.TabIndex = 1;
            // 
            // lblIssueBook
            // 
            lblIssueBook.AutoSize = true;
            lblIssueBook.Location = new Point(307, 15);
            lblIssueBook.Name = "lblIssueBook";
            lblIssueBook.Size = new Size(76, 25);
            lblIssueBook.TabIndex = 2;
            lblIssueBook.Text = "Book ID";
            // 
            // txtIssueBook
            // 
            txtIssueBook.Location = new Point(389, 12);
            txtIssueBook.Name = "txtIssueBook";
            txtIssueBook.Size = new Size(50, 31);
            txtIssueBook.TabIndex = 3;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.Purple;
            btnIssue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIssue.ForeColor = SystemColors.Control;
            btnIssue.Location = new Point(496, 8);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(100, 35);
            btnIssue.TabIndex = 4;
            btnIssue.Text = "Issue";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.Purple;
            btnReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = SystemColors.Control;
            btnReturn.Location = new Point(612, 8);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(144, 35);
            btnReturn.TabIndex = 5;
            btnReturn.Text = "Return selected";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // tabStudents
            // 
            tabStudents.Controls.Add(gStudents);
            tabStudents.Controls.Add(pnlStudents);
            tabStudents.Location = new Point(4, 34);
            tabStudents.Name = "tabStudents";
            tabStudents.Size = new Size(892, 482);
            tabStudents.TabIndex = 2;
            tabStudents.Text = "Students";
            // 
            // gStudents
            // 
            gStudents.BackgroundColor = Color.GhostWhite;
            gStudents.ColumnHeadersHeight = 34;
            gStudents.Dock = DockStyle.Fill;
            gStudents.Location = new Point(0, 48);
            gStudents.Name = "gStudents";
            gStudents.RowHeadersWidth = 62;
            gStudents.Size = new Size(892, 434);
            gStudents.TabIndex = 0;
            // 
            // pnlStudents
            // 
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
            // 
            // lblRegNo
            // 
            lblRegNo.AutoSize = true;
            lblRegNo.Location = new Point(10, 15);
            lblRegNo.Name = "lblRegNo";
            lblRegNo.Size = new Size(103, 25);
            lblRegNo.TabIndex = 0;
            lblRegNo.Text = "Student no.";
            // 
            // txtRegNo
            // 
            txtRegNo.Location = new Point(119, 12);
            txtRegNo.Name = "txtRegNo";
            txtRegNo.Size = new Size(170, 31);
            txtRegNo.TabIndex = 1;
            // 
            // lblRegName
            // 
            lblRegName.AutoSize = true;
            lblRegName.Location = new Point(319, 15);
            lblRegName.Name = "lblRegName";
            lblRegName.Size = new Size(59, 25);
            lblRegName.TabIndex = 2;
            lblRegName.Text = "Name";
            // 
            // txtRegName
            // 
            txtRegName.Location = new Point(384, 12);
            txtRegName.Name = "txtRegName";
            txtRegName.Size = new Size(200, 31);
            txtRegName.TabIndex = 3;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Purple;
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.Control;
            btnRegister.Location = new Point(643, 10);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(100, 35);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // AdminPortalForm
            // 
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
