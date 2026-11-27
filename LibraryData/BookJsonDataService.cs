namespace LibraryData
{
    public class BookJsonDataService : JsonDataService<Book>
    {
        public BookJsonDataService() : base("Books.json") { }

        public List<Book> RetrieveAllBooks() => RetrieveDataFromJsonFile();

        public Book? GetBook(int bookId) =>
            RetrieveDataFromJsonFile().FirstOrDefault(b => b.BookId == bookId);

        public Book AddBook(Book book)
        {
            var books = RetrieveDataFromJsonFile();
            book.BookId = books.Count == 0 ? 1 : books.Max(b => b.BookId) + 1;
            books.Add(book);
            SaveDataToJsonFile(books);
            return book;
        }

        public bool UpdateBook(Book book)
        {
            var books = RetrieveDataFromJsonFile();
            int index = books.FindIndex(b => b.BookId == book.BookId);
            if (index < 0) return false;
            books[index] = book;
            SaveDataToJsonFile(books);
            return true;
        }

        public bool DeleteBook(int bookId)
        {
            var books = RetrieveDataFromJsonFile();
            if (books.RemoveAll(b => b.BookId == bookId) == 0) return false;
            SaveDataToJsonFile(books);
            return true;
        }

        public List<Book> SearchBooks(string keyword)
        {
            keyword = keyword.Trim();
            return RetrieveDataFromJsonFile().Where(b =>
                b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
