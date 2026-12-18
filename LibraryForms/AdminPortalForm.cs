using LibraryBusinessLogic;

namespace LibraryForms
{
    public partial class AdminPortalForm : Form
    {
        BookLogic bookLogic = new BookLogic();
        StudentLogic studentLogic = new StudentLogic();
        BorrowingLogic borrowLogic = new BorrowingLogic();

        public AdminPortalForm()
        {
            InitializeComponent();
            foreach (var g in new[] { gBooks, gBorrow, gStudents })
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.MultiSelect = false;
                g.RowHeadersVisible = false;
                g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void AdminPortalForm_Load(object? sender, EventArgs e) => RefreshAll();

        private void btnAddBook_Click(object? sender, EventArgs e)
        {
            var result = bookLogic.AddBook(txtTitle.Text, txtAuthor.Text, int.TryParse(txtCopies.Text, out int c) ? c : 0);
            Done(result);
            if (result.Success)
            {
                txtTitle.Clear();
                txtAuthor.Clear();
                txtCopies.Clear();
                txtTitle.Focus();
            }
        }

        private void btnDeleteBook_Click(object? sender, EventArgs e)
        {
            if (Selected(gBooks, "BookID") is int id) Done(bookLogic.DeleteBook(id));
        }

        private void btnIssue_Click(object? sender, EventArgs e)
        {
            var result = borrowLogic.IssueBook(txtIssueStudent.Text, int.TryParse(txtIssueBook.Text, out int b) ? b : -1);
            Done(result);
            if (result.Success)
            {
                txtIssueStudent.Clear();
                txtIssueBook.Clear();
                txtIssueStudent.Focus();
            }
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (Selected(gBorrow, "RecordID") is int id) Done(borrowLogic.ReturnBook(id));
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            var result = studentLogic.RegisterStudent(txtRegNo.Text, txtRegName.Text);
            Done(result);
            if (result.Success)
            {
                txtRegNo.Clear();
                txtRegName.Clear();
                txtRegNo.Focus();
            }
        }

        static int? Selected(DataGridView g, string col) =>
            g.CurrentRow?.Cells[col].Value is int v ? v : null;

        void Done(OperationResult r)
        {
            MessageBox.Show(r.Message, r.Success ? "Success" : "Error");
            RefreshAll();
        }

        void RefreshAll()
        {
            gBooks.DataSource = bookLogic.GetAllBooks().Select(b => new
            {
                BookID = b.BookId,
                b.Title,
                b.Author,
                b.TotalCopies,
                b.AvailableCopies
            }).ToList();
            gStudents.DataSource = studentLogic.GetAllStudents();
            gBorrow.DataSource = borrowLogic.GetAllActiveBorrowings().Select(d => new
            {
                RecordID = d.Record.RecordId,
                d.StudentName,
                d.BookTitle,
                Due = d.Record.DueDate.ToString("yyyy-MM-dd"),
                d.DaysOverdue,
                Fine = d.CurrentFine
            }).ToList();
        }

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}