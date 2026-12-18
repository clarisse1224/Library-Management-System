using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class BorrowRecordDBDataService
    {
        public List<BorrowRecord> GetAllRecords()
        {
            var records = new List<BorrowRecord>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "SELECT RecordId, StudentNumber, BookId, BorrowDate, DueDate, ReturnDate, FineAmount FROM BorrowRecord", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                records.Add(new BorrowRecord
                {
                    RecordId = (int)reader["RecordId"],
                    StudentNumber = reader["StudentNumber"].ToString()!,
                    BookId = (int)reader["BookId"],
                    BorrowDate = (DateTime)reader["BorrowDate"],
                    DueDate = (DateTime)reader["DueDate"],
                    ReturnDate = reader["ReturnDate"] == DBNull.Value ? null : (DateTime)reader["ReturnDate"],
                    FineAmount = (decimal)reader["FineAmount"]
                });
            return records;
        }

        public BorrowRecord CreateRecord(BorrowRecord r)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO BorrowRecord (StudentNumber, BookId, BorrowDate, DueDate, FineAmount) OUTPUT INSERTED.RecordId VALUES (@No, @BookId, @Borrow, @Due, 0)", conn);
            cmd.Parameters.AddWithValue("@No", r.StudentNumber);
            cmd.Parameters.AddWithValue("@BookId", r.BookId);
            cmd.Parameters.AddWithValue("@Borrow", r.BorrowDate);
            cmd.Parameters.AddWithValue("@Due", r.DueDate);
            conn.Open();
            r.RecordId = (int)cmd.ExecuteScalar()!;
            return r;
        }

        public bool UpdateRecord(BorrowRecord r)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "UPDATE BorrowRecord SET ReturnDate=@Return, FineAmount=@Fine WHERE RecordId=@RecordId", conn);
            cmd.Parameters.AddWithValue("@RecordId", r.RecordId);
            cmd.Parameters.AddWithValue("@Return", (object?)r.ReturnDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fine", r.FineAmount);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
