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

        private void btnAddBook_Click(object? sender, EventArgs e)
        {
            var result = bookLogic.AddBook(
                txtTitle.Text,
                txtAuthor.Text,
                int.TryParse(txtCopies.Text, out int c) ? c : 0);

            Done(result);

            if (result.Success)
                ClearBookInputs();
        }

        private void ClearBookInputs()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCopies.Clear();
            txtTitle.Focus();
        }

        private void btnDeleteBook_Click(object? sender, EventArgs e)
        {
            // Column name stays "BookId" (it comes from the Book property); only the header text is changed
            if (Selected(gBooks, "BookId") is int id) Done(bookLogic.DeleteBook(id));
        }

        private void btnIssue_Click(object? sender, EventArgs e)
        {
            var result = borrowLogic.IssueBook(
                txtIssueStudent.Text,
                int.TryParse(txtIssueBook.Text, out int b) ? b : -1);

            Done(result);

            if (result.Success)
                ClearIssueInputs();
        }

        private void ClearIssueInputs()
        {
            txtIssueStudent.Clear();
            txtIssueBook.Clear();
            txtIssueStudent.Focus();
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
                ClearStudentInputs();
        }

        private void ClearStudentInputs()
        {
            txtRegNo.Clear();
            txtRegName.Clear();
            txtRegNo.Focus();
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
            gBooks.DataSource = bookLogic.GetAllBooks();
            if (gBooks.Columns["BookId"] is DataGridViewColumn bookIdCol)
                bookIdCol.HeaderText = "BookID";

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

        private void txtIssueStudent_TextChanged(object sender, EventArgs e)
        {

        }
    }
}