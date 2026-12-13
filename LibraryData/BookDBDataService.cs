using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class BookDBDataService
    {
        public List<Book> GetAllBooks()
        {
            var books = new List<Book>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("SELECT BookId, Title, Author, TotalCopies, AvailableCopies FROM Book", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                books.Add(new Book
                {
                    BookId = (int)reader["BookId"],
                    Title = reader["Title"].ToString()!,
                    Author = reader["Author"].ToString()!,
                    TotalCopies = (int)reader["TotalCopies"],
                    AvailableCopies = (int)reader["AvailableCopies"]
                });
            return books;
        }

        public Book CreateBook(Book book)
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

        public bool RemoveBook(int bookId)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Book WHERE BookId=@BookId", conn);
            cmd.Parameters.AddWithValue("@BookId", bookId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
