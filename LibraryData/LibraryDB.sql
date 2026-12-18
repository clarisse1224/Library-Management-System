CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO
CREATE TABLE Admin   (AdminID VARCHAR(30) PRIMARY KEY, AdminName VARCHAR(100) NOT NULL);
CREATE TABLE Student (StudentNumber VARCHAR(30) PRIMARY KEY, StudentName VARCHAR(100) NOT NULL);
CREATE TABLE Book (
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title VARCHAR(200) NOT NULL, Author VARCHAR(100) NOT NULL,
    TotalCopies INT NOT NULL, AvailableCopies INT NOT NULL);
CREATE TABLE BorrowRecord (
    RecordId INT IDENTITY(1,1) PRIMARY KEY,
    StudentNumber VARCHAR(30) NOT NULL REFERENCES Student(StudentNumber),
    BookId INT NOT NULL REFERENCES Book(BookId),
    BorrowDate DATETIME NOT NULL, DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL, FineAmount DECIMAL(10,2) NOT NULL DEFAULT 0);
GO
INSERT INTO Admin VALUES ('ADMIN-2026', 'Librarian');
INSERT INTO Student VALUES ('2026-00024-BN-0', 'Sample Student');
INSERT INTO Book (Title, Author, TotalCopies, AvailableCopies) VALUES
 ('Clean Code','Robert C. Martin',3,3),
 ('Head First Design Patterns','Eric Freeman',2,2),
 ('To Kill a Mockingbird','Harper Lee',2,2);
