IF DB_ID('LibraryDB') IS NULL CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO
IF OBJECT_ID('Admin', 'U') IS NULL
    CREATE TABLE Admin (AdminID VARCHAR(30) PRIMARY KEY, AdminName VARCHAR(100) NOT NULL);
IF OBJECT_ID('Student', 'U') IS NULL
    CREATE TABLE Student (StudentNumber VARCHAR(30) PRIMARY KEY, StudentName VARCHAR(100) NOT NULL);
IF OBJECT_ID('Book', 'U') IS NULL
    CREATE TABLE Book (
        BookId INT IDENTITY(1,1) PRIMARY KEY,
        Title VARCHAR(200) NOT NULL,
        Author VARCHAR(100) NOT NULL,
        TotalCopies INT NOT NULL,
        AvailableCopies INT NOT NULL);
IF OBJECT_ID('BorrowRecord', 'U') IS NULL
    CREATE TABLE BorrowRecord (
        RecordId INT IDENTITY(1,1) PRIMARY KEY,
        StudentNumber VARCHAR(30) NOT NULL REFERENCES Student(StudentNumber),
        BookId INT NOT NULL,
        BorrowDate DATETIME NOT NULL,
        DueDate DATETIME NOT NULL,
        ReturnDate DATETIME NULL,
        FineAmount DECIMAL(10,2) NOT NULL DEFAULT 0);
GO
IF NOT EXISTS (SELECT 1 FROM Admin WHERE AdminID = 'ADMIN-2026')
    INSERT INTO Admin VALUES ('ADMIN-2026', 'Librarian');
IF NOT EXISTS (SELECT 1 FROM Student WHERE StudentNumber = '2026-00024-BN-0')
    INSERT INTO Student VALUES ('2026-00024-BN-0', 'Sample Student');
IF NOT EXISTS (SELECT 1 FROM Book)
    INSERT INTO Book (Title, Author, TotalCopies, AvailableCopies) VALUES
        ('Clean Code', 'Robert C. Martin', 3, 3),
        ('Head First Design Patterns', 'Eric Freeman', 2, 2),
        ('To Kill a Mockingbird', 'Harper Lee', 2, 2);
GO
