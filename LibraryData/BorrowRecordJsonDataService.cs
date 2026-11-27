namespace LibraryData
{
    public class BorrowRecordJsonDataService : JsonDataService<BorrowRecord>
    {
        public BorrowRecordJsonDataService() : base("BorrowRecords.json") { }

        public List<BorrowRecord> RetrieveAllRecords() => RetrieveDataFromJsonFile();

        public BorrowRecord? GetRecord(int recordId) =>
            RetrieveDataFromJsonFile().FirstOrDefault(r => r.RecordId == recordId);

        public List<BorrowRecord> RetrieveActiveRecords() =>
            RetrieveDataFromJsonFile().Where(r => r.ReturnDate == null).ToList();

        public List<BorrowRecord> RetrieveActiveRecordsByStudent(string studentNumber) =>
            RetrieveDataFromJsonFile().Where(r => r.ReturnDate == null &&
                string.Equals(r.StudentNumber, studentNumber.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        public List<BorrowRecord> RetrieveAllRecordsByStudent(string studentNumber) =>
            RetrieveDataFromJsonFile().Where(r =>
                string.Equals(r.StudentNumber, studentNumber.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        public bool HasActiveRecordForBook(int bookId) =>
            RetrieveDataFromJsonFile().Any(r => r.BookId == bookId && r.ReturnDate == null);

        public BorrowRecord AddRecord(BorrowRecord record)
        {
            var records = RetrieveDataFromJsonFile();
            record.RecordId = records.Count == 0 ? 1 : records.Max(r => r.RecordId) + 1;
            records.Add(record);
            SaveDataToJsonFile(records);
            return record;
        }

        public bool UpdateRecord(BorrowRecord record)
        {
            var records = RetrieveDataFromJsonFile();
            int index = records.FindIndex(r => r.RecordId == record.RecordId);
            if (index < 0) return false;
            records[index] = record;
            SaveDataToJsonFile(records);
            return true;
        }
    }
}
