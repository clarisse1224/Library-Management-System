using LibraryBusinessLogic;

namespace LibraryForms
{
    public partial class AdminForm : Form
    {
        BookLogic bookLogic = new BookLogic();
        StudentLogic studentLogic = new StudentLogic();
        BorrowingLogic borrowLogic = new BorrowingLogic();

        public AdminForm()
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

        private void AdminForm_Load(object? sender, EventArgs e) => RefreshAll();

        private void btnAddBook_Click(object? sender, EventArgs e) =>
            Done(bookLogic.AddBook(txtTitle.Text, txtAuthor.Text, int.TryParse(txtCopies.Text, out int c) ? c : 0));

        private void btnDeleteBook_Click(object? sender, EventArgs e)
        {
            if (Selected(gBooks, "BookId") is int id) Done(bookLogic.DeleteBook(id));
        }

        private void btnIssue_Click(object? sender, EventArgs e) =>
            Done(borrowLogic.IssueBook(txtIssueStudent.Text, int.TryParse(txtIssueBook.Text, out int b) ? b : -1));

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (Selected(gBorrow, "RecordId") is int id) Done(borrowLogic.ReturnBook(id));
        }

        private void btnRegister_Click(object? sender, EventArgs e) =>
            Done(studentLogic.RegisterStudent(txtRegNo.Text, txtRegName.Text));

        static int? Selected(DataGridView g, string col) =>
            g.CurrentRow?.Cells[col].Value is int v ? v : null;

        void Done(OperationResult r)
        {
            MessageBox.Show(r.Message, r.Success ? "Success" : "Error");
            RefreshAll();
        }

        void RefreshAll()
        {
            gBooks.DataSource = bookLogic.GetAllBooks();
            gStudents.DataSource = studentLogic.GetAllStudents();
            gBorrow.DataSource = borrowLogic.GetAllActiveBorrowings().Select(d => new
            {
                RecordId = d.Record.RecordId, d.StudentName, d.BookTitle,
                Due = d.Record.DueDate.ToString("yyyy-MM-dd"), d.DaysOverdue, Fine = d.CurrentFine
            }).ToList();
        }
    }
}
