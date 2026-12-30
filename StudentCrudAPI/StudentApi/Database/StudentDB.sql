-- Run this once in Visual Studio (View > SQL Server Object Explorer > New Query)
CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

-- Parent table (create it first)
CREATE TABLE Departments
(
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
GO

-- Child table: DepartmentId points to Departments.Id
CREATE TABLE Students
(
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(50)  NOT NULL,
    Email        NVARCHAR(100) NOT NULL,
    Age          INT           NOT NULL,
    DepartmentId INT           NOT NULL FOREIGN KEY REFERENCES Departments(Id)
);
GO

INSERT INTO Departments (Name)
VALUES ('Computer Science'),
       ('Software Engineering'),
       ('Information Technology');

INSERT INTO Students (Name, Email, Age, DepartmentId)
VALUES ('Ali Khan', 'ali@example.com', 21, 1),
       ('Sara Ahmed', 'sara@example.com', 22, 2);
GO
