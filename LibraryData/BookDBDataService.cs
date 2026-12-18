using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class BookDBDataService
    {
        const string Columns = "BookId, Title, Author, TotalCopies, AvailableCopies";

        static Book Map(SqlDataReader r) => new Book
        {
            BookId = (int)r["BookId"],
            Title = r["Title"].ToString()!,
            Author = r["Author"].ToString()!,
            TotalCopies = (int)r["TotalCopies"],
            AvailableCopies = (int)r["AvailableCopies"]
        };

        static List<Book> Query(string where, params SqlParameter[] parameters)
        {
            var books = new List<Book>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand($"SELECT {Columns} FROM Book {where} ORDER BY BookId", conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) books.Add(Map(reader));
            return books;
        }

        public List<Book> RetrieveAllBooks() => Query("");

        public Book? GetBook(int bookId) =>
            Query("WHERE BookId = @BookId", new SqlParameter("@BookId", bookId)).FirstOrDefault();

        public List<Book> SearchBooks(string keyword) =>
            Query("WHERE Title LIKE @K OR Author LIKE @K", new SqlParameter("@K", "%" + (keyword ?? "").Trim() + "%"));

        public Book AddBook(Book book)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO Book (Title, Author, TotalCopies, AvailableCopies) OUTPUT INSERTED.BookId VALUES (@Title, @Author, @Total, @Available)", conn);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@Total", book.TotalCopies);
            cmd.Parameters.AddWithValue("@Available", book.AvailableCopies);
            conn.Open();
            book.BookId = (int)cmd.ExecuteScalar()!;
            return book;
        }

        public bool UpdateBook(Book book)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "UPDATE Book SET Title=@Title, Author=@Author, TotalCopies=@Total, AvailableCopies=@Available WHERE BookId=@BookId", conn);
            cmd.Parameters.AddWithValue("@BookId", book.BookId);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@Total", book.TotalCopies);
            cmd.Parameters.AddWithValue("@Available", book.AvailableCopies);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteBook(int bookId)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Book WHERE BookId=@BookId", conn);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
