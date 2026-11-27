using LibraryData;

namespace LibraryBusinessLogic
{
    public record BorrowDetail(BorrowRecord Record, string BookTitle, string StudentName, int DaysOverdue, decimal CurrentFine);

    public class BorrowingLogic
    {
        public const int MaxBooksPerStudent = 3;
        public const int LoanDays = 7;
        public const decimal FinePerDay = 5m;   

        StudentJsonDataService studentDS = new StudentJsonDataService();
        BookJsonDataService bookDS = new BookJsonDataService();
        BorrowRecordJsonDataService recordDS = new BorrowRecordJsonDataService();

        public OperationResult IssueBook(string studentNumber, int bookId)
        {
            var student = studentDS.GetStudent(studentNumber);
            if (student == null)
                return new OperationResult(false, "Student record not found.");

            var book = bookDS.GetBook(bookId);
            if (book == null)
                return new OperationResult(false, "Book not found.");
            if (book.AvailableCopies < 1)
                return new OperationResult(false, "No copies available.");

            var active = recordDS.RetrieveActiveRecordsByStudent(student.StudentNumber);
            if (active.Count >= MaxBooksPerStudent)
                return new OperationResult(false, $"Student already has {MaxBooksPerStudent} borrowed books (the limit).");
            if (active.Any(r => r.DueDate.Date < DateTime.Today))
                return new OperationResult(false, "Student has overdue books. Return them first.");
            if (active.Any(r => r.BookId == bookId))
                return new OperationResult(false, "Student already borrowed this book.");

            var record = recordDS.AddRecord(new BorrowRecord
            {
                StudentNumber = student.StudentNumber,
                BookId = book.BookId,
                BorrowDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(LoanDays)
            });

            book.AvailableCopies--;
            bookDS.UpdateBook(book);

            return new OperationResult(true,
                $"\"{book.Title}\" successfully issued. Record ID {record.RecordId}, due {record.DueDate:yyyy-MM-dd}.");
        }

       
        public OperationResult ReturnBook(int recordId, string? studentNumber = null)
        {
            var record = recordDS.GetRecord(recordId);
            if (record == null)
                return new OperationResult(false, "Borrow record not found.");
            if (studentNumber != null &&
                !string.Equals(record.StudentNumber, studentNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                return new OperationResult(false, "That record does not belong to you.");
            if (record.ReturnDate != null)
                return new OperationResult(false, "This book was already returned.");

            int daysOverdue = Math.Max(0, (DateTime.Today - record.DueDate.Date).Days);
            record.ReturnDate = DateTime.Today;
            record.FineAmount = daysOverdue * FinePerDay;
            recordDS.UpdateRecord(record);

            var book = bookDS.GetBook(record.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                bookDS.UpdateBook(book);
            }

            return daysOverdue == 0
                ? new OperationResult(true, "Book returned on time. Thank you!")
                : new OperationResult(true, $"Book returned {daysOverdue} day(s) late. Fine: PHP {record.FineAmount:N2}.");
        }

        public int GetBorrowedBooksCount(string studentNumber) =>
            recordDS.RetrieveActiveRecordsByStudent(studentNumber).Count;

        public List<BorrowDetail> GetBorrowedBooks(string studentNumber) =>
            recordDS.RetrieveActiveRecordsByStudent(studentNumber).Select(ToDetail).ToList();

        public List<BorrowDetail> GetBorrowingHistory(string studentNumber) =>
            recordDS.RetrieveAllRecordsByStudent(studentNumber).Select(ToDetail).ToList();

        public List<BorrowDetail> GetAllActiveBorrowings() =>
            recordDS.RetrieveActiveRecords().Select(ToDetail).ToList();

        public List<BorrowDetail> GetOverdueBorrowings() =>
            GetAllActiveBorrowings().Where(d => d.DaysOverdue > 0).ToList();

        private BorrowDetail ToDetail(BorrowRecord record)
        {
            string title = bookDS.GetBook(record.BookId)?.Title ?? "(deleted book)";
            string name = studentDS.GetStudent(record.StudentNumber)?.StudentName ?? record.StudentNumber;
            int overdue = record.ReturnDate == null
                ? Math.Max(0, (DateTime.Today - record.DueDate.Date).Days)
                : 0;
            decimal fine = record.ReturnDate == null ? overdue * FinePerDay : record.FineAmount;
            return new BorrowDetail(record, title, name, overdue, fine);
        }
    }
}
