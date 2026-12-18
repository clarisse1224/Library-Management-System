using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class BorrowRecordDBDataService
    {
        const string Columns = "RecordId, StudentNumber, BookId, BorrowDate, DueDate, ReturnDate, FineAmount";

        static BorrowRecord Map(SqlDataReader r) => new BorrowRecord
        {
            RecordId = (int)r["RecordId"],
            StudentNumber = r["StudentNumber"].ToString()!,
            BookId = (int)r["BookId"],
            BorrowDate = (DateTime)r["BorrowDate"],
            DueDate = (DateTime)r["DueDate"],
            ReturnDate = r["ReturnDate"] == DBNull.Value ? null : (DateTime)r["ReturnDate"],
            FineAmount = (decimal)r["FineAmount"]
        };

        static List<BorrowRecord> Query(string where, params SqlParameter[] parameters)
        {
            var records = new List<BorrowRecord>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand($"SELECT {Columns} FROM BorrowRecord {where} ORDER BY RecordId", conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) records.Add(Map(reader));
            return records;
        }

        public List<BorrowRecord> RetrieveAllRecords() => Query("");

        public BorrowRecord? GetRecord(int recordId) =>
            Query("WHERE RecordId = @Id", new SqlParameter("@Id", recordId)).FirstOrDefault();

        public List<BorrowRecord> RetrieveActiveRecords() => Query("WHERE ReturnDate IS NULL");

        public List<BorrowRecord> RetrieveActiveRecordsByStudent(string studentNumber) =>
            Query("WHERE ReturnDate IS NULL AND StudentNumber = @No", new SqlParameter("@No", (studentNumber ?? "").Trim()));

        public List<BorrowRecord> RetrieveAllRecordsByStudent(string studentNumber) =>
            Query("WHERE StudentNumber = @No", new SqlParameter("@No", (studentNumber ?? "").Trim()));

        public bool HasActiveRecordForBook(int bookId) =>
            Query("WHERE ReturnDate IS NULL AND BookId = @BookId", new SqlParameter("@BookId", bookId)).Count > 0;

        public BorrowRecord AddRecord(BorrowRecord record)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO BorrowRecord (StudentNumber, BookId, BorrowDate, DueDate, FineAmount) OUTPUT INSERTED.RecordId VALUES (@No, @BookId, @Borrow, @Due, 0)", conn);
            cmd.Parameters.AddWithValue("@No", record.StudentNumber);
            cmd.Parameters.AddWithValue("@BookId", record.BookId);
            cmd.Parameters.AddWithValue("@Borrow", record.BorrowDate);
            cmd.Parameters.AddWithValue("@Due", record.DueDate);
            conn.Open();
            record.RecordId = (int)cmd.ExecuteScalar()!;
            return record;
        }

        public bool UpdateRecord(BorrowRecord record)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand(
                "UPDATE BorrowRecord SET ReturnDate=@Return, FineAmount=@Fine WHERE RecordId=@RecordId", conn);
            cmd.Parameters.AddWithValue("@RecordId", record.RecordId);
            cmd.Parameters.AddWithValue("@Return", (object?)record.ReturnDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fine", record.FineAmount);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
