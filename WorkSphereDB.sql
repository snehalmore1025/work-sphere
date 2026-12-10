CREATE DATABASE WorkSphereDB;
GO

USE WorkSphereDB;
GO

CREATE TABLE Departments
(
    DepartmentId INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName VARCHAR(100) NOT NULL
);

INSERT INTO Departments (DepartmentName)
VALUES
('Development'),
('Testing'),
('HR'),
('Cybersecurity');

SELECT * FROM Departments;

CREATE TABLE Persons
(
    PersonId INT PRIMARY KEY IDENTITY(1,1),

    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,

    Email VARCHAR(100) NOT NULL,
    Phone VARCHAR(15),

    PersonType VARCHAR(20) NOT NULL,

    DepartmentId INT NOT NULL,

    JobTitle VARCHAR(100),
    College VARCHAR(100),

    InternshipEndDate DATE,

    ResumeName VARCHAR(255),

    FOREIGN KEY (DepartmentId)
    REFERENCES Departments(DepartmentId)
);

CREATE TABLE AuditLogs
(
    AuditId INT PRIMARY KEY IDENTITY(1,1),
    UserName VARCHAR(100),
    Action VARCHAR(100),
    Details VARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);

SELECT * FROM Departments;

SELECT * FROM Persons;

SELECT * FROM AuditLogs;

--get all employees and interns
CREATE PROCEDURE sp_GetAllPersons AS
BEGIN
    SELECT * FROM Persons;
END;
GO


--get an intern or an employee by ID
CREATE PROCEDURE sp_GetPersonById
    @PersonId INT
AS
BEGIN
    SELECT * FROM Persons
    WHERE PersonId = @PersonId;
END;
GO

--add new intern
CREATE PROCEDURE sp_AddPerson
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @Email VARCHAR(100),
    @Phone VARCHAR(15),
    @PersonType VARCHAR(20),
    @DepartmentId INT,
    @JobTitle VARCHAR(100),
    @College VARCHAR(100),
    @InternshipEndDate DATE
AS
BEGIN
    INSERT INTO Persons
    (
        FirstName,
        LastName,
        Email,
        Phone,
        PersonType,
        DepartmentId,
        JobTitle,
        College,
        InternshipEndDate
    )
    VALUES
    (
        @FirstName,
        @LastName,
        @Email,
        @Phone,
        @PersonType,
        @DepartmentId,
        @JobTitle,
        @College,
        @InternshipEndDate
    );
END;
GO


--update
CREATE PROCEDURE sp_UpdatePerson
    @PersonId INT,
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @Email VARCHAR(100),
    @Phone VARCHAR(15),
    @DepartmentId INT
AS
BEGIN
    UPDATE Persons
    SET
        FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Phone = @Phone,
        DepartmentId = @DepartmentId
    WHERE PersonId = @PersonId;
END;
GO

--delete a record
CREATE PROCEDURE sp_DeletePerson
    @PersonId INT
AS
BEGIN
    DELETE FROM Persons
    WHERE PersonId = @PersonId;
END;
GO

--search persons 
CREATE PROCEDURE sp_SearchPersons
    @Name VARCHAR(100)
AS
BEGIN
    SELECT * FROM Persons
    WHERE FirstName LIKE '%' + @Name + '%'
       OR LastName LIKE '%' + @Name + '%';
END;
GO

EXEC sp_AddPerson
    'Priya',
    'Sharma',
    'priya@gmail.com',
    '9876543210',
    'Intern',
    2,
    'Developer Intern',
    'ABC College',
    '2027-06-30';

EXEC sp_GetAllPersons;
EXEC sp_SearchPersons @Name = 'Priya';
EXEC sp_GetPersonById @PersonId = 1;
EXEC sp_UpdatePerson
    1,
    'Priya',
    'Sharma',
    'priya.sharma@gmail.com',
    '9876543210',
    1;
EXEC sp_DeletePerson @PersonId = 1;