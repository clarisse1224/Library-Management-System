using LibraryBusinessLogic;

namespace Library_Management_System
{
    internal class Program
    {
        static AuthenticationLogic auth = new AuthenticationLogic();
        static BorrowingLogic borrowing = new BorrowingLogic();
        static BookLogic books = new BookLogic();
        static StudentLogic students = new StudentLogic();

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Library Management System");
            string? choice;
            do
            {
                Console.WriteLine("\nEnter 1 - for Admin Login");
                Console.WriteLine("Enter 2 - for Student Login");
                Console.WriteLine("Enter x - to exit");
                choice = Ask("User Input: ")?.ToLower();

                if (choice == "1") AdminMenu();
                else if (choice == "2") StudentMenu();
                else if (choice != "x" && choice != null) Console.WriteLine("Incorrect input...");
            } while (choice != "x" && choice != null);
            Console.WriteLine("Thank you for using Library Management System.");
        }

        static void AdminMenu()
        {
            if (!auth.IsAdminIdCorrect(Ask("Enter Admin ID: ") ?? ""))
            {
                Console.WriteLine("Invalid Admin ID.");
                return;
            }
            while (true)
            {
                Console.WriteLine("\n1 - Issue book  2 - Return book  3 - View books  4 - Add book  5 - Delete book  6 - Register student  7 - Overdue list  8 - Logout");
                string? option = Ask("Option: ");
                if (option == null) return;

                switch (option)
                {
                    case "1":
                        string studentNo = Ask("Student number: ") ?? "";
                        if (TryAskInt("Book ID: ", out int bookId))
                            Console.WriteLine(borrowing.IssueBook(studentNo, bookId).Message);
                        break;
                    case "2":
                        if (TryAskInt("Record ID: ", out int recordId))
                            Console.WriteLine(borrowing.ReturnBook(recordId).Message);
                        break;
                    case "3":
                        ShowList(books.GetAllBooks(), "No books found.",
                            b => $"[{b.BookId}] {b.Title} - {b.Author} ({b.AvailableCopies}/{b.TotalCopies})");
                        break;
                    case "4":
                        string title = Ask("Title: ") ?? "";
                        string author = Ask("Author: ") ?? "";
                        if (TryAskInt("Copies: ", out int copies))
                            Console.WriteLine(books.AddBook(title, author, copies).Message);
                        break;
                    case "5":
                        if (TryAskInt("Book ID to delete: ", out int deleteId))
                            Console.WriteLine(books.DeleteBook(deleteId).Message);
                        break;
                    case "6":
                        string number = Ask("Student number: ") ?? "";
                        string name = Ask("Student name: ") ?? "";
                        Console.WriteLine(students.RegisterStudent(number, name).Message);
                        break;
                    case "7":
                        ShowList(borrowing.GetOverdueBorrowings(), "No overdue books.",
                            d => $"#{d.Record.RecordId} {d.StudentName} - {d.BookTitle}, {d.DaysOverdue} day(s) late, fine PHP {d.CurrentFine:N2}");
                        break;
                    case "8": return;
                    default: Console.WriteLine("Incorrect input..."); break;
                }
            }
        }

        static void StudentMenu()
        {
            string number = Ask("Enter your student number: ") ?? "";
            if (!auth.IsStudentNumberCorrect(number))
            {
                Console.WriteLine("Invalid student number.");
                return;
            }
            Console.WriteLine("Welcome to your Library Account!!");
            while (true)
            {
                Console.WriteLine("\n1 - View borrowed books  2 - Return a book  3 - History  4 - Exit");
                string? option = Ask("Enter your option: ");
                if (option == null) return;

                switch (option)
                {
                    case "1":
                        Console.WriteLine($"You currently have {borrowing.GetBorrowedBooksCount(number)} book(s) borrowed.");
                        ShowList(borrowing.GetBorrowedBooks(number), null,
                            d => $"#{d.Record.RecordId} {d.BookTitle} - due {d.Record.DueDate:yyyy-MM-dd}" +
                                 (d.DaysOverdue > 0 ? $" (OVERDUE, fine PHP {d.CurrentFine:N2})" : ""));
                        break;
                    case "2":
                        if (TryAskInt("Record ID to return: ", out int recordId))
                            Console.WriteLine(borrowing.ReturnBook(recordId, number).Message);
                        break;
                    case "3":
                        ShowList(borrowing.GetBorrowingHistory(number), "No borrowing history yet.",
                            d => $"#{d.Record.RecordId} {d.BookTitle} - {d.Record.BorrowDate:yyyy-MM-dd} to " +
                                 (d.Record.ReturnDate?.ToString("yyyy-MM-dd") ?? "not returned"));
                        break;
                    case "4": return;
                    default: Console.WriteLine("Incorrect input..."); break;
                }
            }
        }

        static string? Ask(string label)
        {
            Console.Write(label);
            return Console.ReadLine()?.Trim();
        }

        static bool TryAskInt(string label, out int value)
        {
            if (int.TryParse(Ask(label), out value)) return true;
            Console.WriteLine("Please enter a valid number.");
            return false;
        }

        static void ShowList<T>(List<T> items, string? emptyMessage, Func<T, string> format)
        {
            if (items.Count == 0 && emptyMessage != null) Console.WriteLine(emptyMessage);
            foreach (var item in items) Console.WriteLine(format(item));
        }
    }
}
