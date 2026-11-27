namespace LibraryData
{
    public class BorrowRecord
    {
        public int RecordId { get; set; }
        public string StudentNumber { get; set; } = "";
        public int BookId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal FineAmount { get; set; }
    }
}
