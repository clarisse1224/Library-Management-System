using LibraryData;

namespace LibraryBusinessLogic
{
    public class BookLogic
    {
        BookJsonDataService bookDS = new BookJsonDataService();
        BorrowRecordJsonDataService recordDS = new BorrowRecordJsonDataService();

        public List<Book> GetAllBooks() => bookDS.RetrieveAllBooks();

        public Book? GetBook(int bookId) => bookDS.GetBook(bookId);

        public List<Book> SearchBooks(string keyword) =>
            string.IsNullOrWhiteSpace(keyword) ? bookDS.RetrieveAllBooks() : bookDS.SearchBooks(keyword);

        public OperationResult AddBook(string title, string author, int copies)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                return new OperationResult(false, "Title and author are required.");
            if (copies < 1)
                return new OperationResult(false, "Copies must be at least 1.");

            var book = bookDS.AddBook(new Book
            {
                Title = title.Trim(),
                Author = author.Trim(),
                TotalCopies = copies,
                AvailableCopies = copies
            });
            return new OperationResult(true, $"Book added with ID {book.BookId}.");
        }

        public OperationResult DeleteBook(int bookId)
        {
            if (bookDS.GetBook(bookId) == null)
                return new OperationResult(false, "Book not found.");
            if (recordDS.HasActiveRecordForBook(bookId))
                return new OperationResult(false, "Cannot delete a book that is currently borrowed.");

            bookDS.DeleteBook(bookId);
            return new OperationResult(true, "Book deleted.");
        }
    }
}
