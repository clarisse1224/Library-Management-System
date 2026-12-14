namespace Library_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Library Management System");

            Console.WriteLine("Enter 1 - for Admin Login");
            Console.WriteLine("Enter 2 - for Student Login");
            Console.WriteLine("Enter x - to exit");

            Console.Write("User Input: ");

            string adminId = "ADMIN-2026";
            string checkLogin = Console.ReadLine();

            string studentNumber = "2026-00024-BN-0";
            int borrowedBooksCount = 2;

            while (checkLogin != "x")
            {
                if (checkLogin == "1")
                {
                    Console.Write("Enter Admin ID: ");
                    string adminInput = Console.ReadLine();

                    if (adminId == adminInput)
                    {
                        Console.Write("Enter the student number to issue a book: ");
                        string checkStudentNumber = Console.ReadLine();

                        if (checkStudentNumber == studentNumber)
                        {
                            Console.Write("Enter number of books to issue: ");
                            int booksToIssue = Convert.ToInt16(Console.ReadLine());
                            borrowedBooksCount += booksToIssue;
                            Console.WriteLine($"{booksToIssue} book(s) successfully issued.");
                        }
                        else
                        {
                            Console.WriteLine("Student record not found.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Admin ID.");
                    }
                }
                else if (checkLogin == "2")
                {
                    Console.Write("Enter your student number: ");
                    string userInput = Console.ReadLine();
                    bool response = userInput == studentNumber;

                    if (response)
                    {
                        Console.WriteLine("Welcome to your Library Account!!");

                        Console.WriteLine("Enter 1 - to view borrowed books");
                        Console.WriteLine("Enter 2 - to return a book");
                        Console.WriteLine("Enter 3 - to exit");

                        Console.Write("Enter your option: ");
                        int choice = Convert.ToInt16(Console.ReadLine());

                        switch (choice)
                        {
                            case 1:
                                Console.WriteLine($"You currently have {borrowedBooksCount} book(s) borrowed.");
                                break;
                            case 2:
                                Console.WriteLine("Book return automation feature is still in progress...");
                                break;
                            case 3:
                                Console.WriteLine("Thank you for using Library Management System.");
                                break;
                            default:
                                Console.WriteLine("Incorrect input...");
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid student number.");
                    }
                }

                Console.WriteLine("\nEnter 1 - for Admin Login");
                Console.WriteLine("Enter 2 - for Student Login");
                Console.WriteLine("Enter x - to exit");
                Console.Write("User Input: ");
                checkLogin = Console.ReadLine();
            }
        }
    }
}