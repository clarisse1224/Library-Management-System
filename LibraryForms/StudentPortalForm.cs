using LibraryBusinessLogic;

namespace LibraryForms
{
    public partial class StudentPortalForm : Form
    {
        BorrowingLogic logic = new BorrowingLogic();
        string number = "";

        public StudentPortalForm()
        {
            InitializeComponent();
            foreach (var g in new[] { gActive, gHistory })
            {
                g.ReadOnly = true;
                g.AllowUserToAddRows = false;
                g.MultiSelect = false;
                g.RowHeadersVisible = false;
                g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        public StudentPortalForm(string studentNumber) : this()
        {
            number = studentNumber;
            Text = "Library - Student Portal " + number;
        }

        private void StudentPortalForm_Load(object? sender, EventArgs e)
        {
            if (number != "") RefreshAll();
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (gActive.CurrentRow?.Cells["RecordId"].Value is not int id) return;
            MessageBox.Show(logic.ReturnBook(id, number).Message);
            RefreshAll();
        }

        static object Row(BorrowDetail d) => new
        {
            RecordId = d.Record.RecordId,
            Book = d.BookTitle,
            Borrowed = d.Record.BorrowDate.ToString("yyyy-MM-dd"),
            Due = d.Record.DueDate.ToString("yyyy-MM-dd"),
            Returned = d.Record.ReturnDate?.ToString("yyyy-MM-dd") ?? "",
            d.DaysOverdue,
            Fine = d.CurrentFine
        };

        void RefreshAll()
        {
            lblCount.Text = $"You currently have {logic.GetBorrowedBooksCount(number)} book(s) borrowed.";
            gActive.DataSource = logic.GetBorrowedBooks(number).Select(Row).ToList();
            gHistory.DataSource = logic.GetBorrowingHistory(number).Select(Row).ToList();
        }

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
