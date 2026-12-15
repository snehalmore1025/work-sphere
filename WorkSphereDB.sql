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

USE WorkSphereDB;

SELECT
    u.Email,
    u.FullName,
    r.Name AS AssignedRole
FROM AspNetUsers u
LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id;

SELECT *FROM AuditLogs;
SELECT
    Email,
    PasswordHash
FROM AspNetUsers
WHERE Email = 'hr@worksphere.local';

SELECT UserName, Email, AccessFailedCount,
       LockoutEnabled, LockoutEnd
FROM dbo.AspNetUsers
WHERE Email = 'hr@worksphere.local';


SELECT
    UserName,
    Email,
    AccessFailedCount,
    LockoutEnabled,
    LockoutEnd,
    EmailConfirmed
FROM dbo.AspNetUsers
WHERE Email = 'hr@worksphere.local';

CREATE OR ALTER PROCEDURE sp_UpdatePerson
    @PersonId INT,
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @Email VARCHAR(100),
    @Phone VARCHAR(15),
    @DepartmentId INT,
    @JobTitle VARCHAR(100),
    @College VARCHAR(100),
    @InternshipEndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Persons
    SET
        FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Phone = @Phone,
        DepartmentId = @DepartmentId,
        JobTitle = @JobTitle,
        College = @College,
        InternshipEndDate = @InternshipEndDate
    WHERE PersonId = @PersonId;
END;
GO

SELECT * FROM Persons;

ALTER TABLE Persons
ADD ResumeStoredName NVARCHAR(100) NULL,
    ResumeOriginalName NVARCHAR(255) NULL,
    ResumeContentType NVARCHAR(100) NULL,
    ResumeUploadedAt DATETIME2 NULL;

SELECT * FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME = 'AuditLogs';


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
('Snehal', 'More', 'snehal.more@test.com',
 '9876500011', 'Intern', 1, 'Software Development Intern',
 'IMCC', '2027-03-31'),

('Sancia', 'Menezes', 'sancia.menezes@test.com',
 '9876500012', 'Intern', 2, 'Testing Intern',
 'Modern College', '2027-04-30'),

('Sejal', 'Pisal', 'sejal.pisal@test.com',
 '9876500013', 'Intern', 3, 'HR Intern',
 'Fergusson College', '2027-03-31'),

('Sanyukta', 'Dhumal', 'sanyukta.dhumal@test.com',
 '9876500014', 'Intern', 4, 'Cybersecurity Intern',
 'BMCC', '2027-04-30'),

('Bhakti', 'Sabane', 'bhakti.sabane@test.com',
 '9876500015', 'Intern', 1, 'Software Development Intern',
 'IMCC', '2027-03-31'),

('Aditi', 'Kulkarni', 'aditi.kulkarni@test.com',
 '9876500016', 'Intern', 2, 'QA Intern',
 'Modern College', '2027-04-30'),

('Omkar', 'Patil', 'omkar.patil@test.com',
 '9876500017', 'Intern', 3, 'HR Intern',
 'Fergusson College', '2027-03-31');
GO

SELECT *
FROM Persons;

USE WorkSphereDB;
GO


SELECT PersonId, FirstName, LastName, Email,
       PersonType, DepartmentId
FROM Persons
ORDER BY PersonId;

CREATE OR ALTER PROCEDURE sp_AddAuditLog
    @UserName VARCHAR(100),
    @Action VARCHAR(100),
    @Details VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO AuditLogs
    (
        UserName,
        Action,
        Details,
        CreatedAt
    )
    VALUES
    (
        @UserName,
        @Action,
        @Details,
        GETDATE()
    );
END;
GO

SELECT
    name AS ProcedureName
FROM sys.procedures
ORDER BY name;


CREATE TABLE HRPersonAssignments
(
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    HRUserId NVARCHAR(450) NOT NULL,
    PersonId INT NOT NULL,
    AssignedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_HRAssignment_User
        FOREIGN KEY (HRUserId) REFERENCES AspNetUsers(Id),

    CONSTRAINT FK_HRAssignment_Person
        FOREIGN KEY (PersonId) REFERENCES Persons(PersonId),

    CONSTRAINT UQ_HRPerson UNIQUE (HRUserId, PersonId)
);


CREATE OR ALTER PROCEDURE sp_AssignPersonToHR
    @HRUserId NVARCHAR(450),
    @PersonId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1 FROM HRPersonAssignments
        WHERE HRUserId = @HRUserId
        AND PersonId = @PersonId
    )
    BEGIN
        INSERT INTO HRPersonAssignments (HRUserId, PersonId)
        VALUES (@HRUserId, @PersonId);
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_GetPersonsForHR
    @HRUserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.*
    FROM Persons p
    INNER JOIN HRPersonAssignments a
        ON p.PersonId = a.PersonId
    WHERE a.HRUserId = @HRUserId;
END;
GO


SELECT Id, UserName
FROM AspNetUsers
WHERE UserName = 'hr@worksphere.local';

SELECT PersonId, FirstName, LastName, PersonType
FROM Persons;

DECLARE @HRUserId NVARCHAR(450);

-- Automatically retrieve the HR account ID
SELECT @HRUserId = Id
FROM AspNetUsers
WHERE UserName = 'hr@worksphere.local';

IF @HRUserId IS NULL
BEGIN
    THROW 50001, 'HR account not found. Check the username.', 1;
END;

EXEC sp_AssignPersonToHR
    @HRUserId = 'PASTE_HR_ID_HERE',
    @PersonId = 1;

EXEC sp_AssignPersonToHR
    @HRUserId = 'PASTE_HR_ID_HERE',
    @PersonId = 2;

EXEC sp_AssignPersonToHR
    @HRUserId = 'PASTE_HR_ID_HERE',
    @PersonId = 3;


    SELECT
    Id,
    UserName,
    Email,
    EmailConfirmed
FROM AspNetUsers
WHERE UserName LIKE '%hr%'
   OR Email LIKE '%hr%';



SELECT
    name AS DatabaseName,
    is_encrypted
FROM sys.databases
WHERE name = 'WorkSphereDB';




USE WorkSphereDB;

DECLARE @HRUserId NVARCHAR(450);

SELECT @HRUserId = Id
FROM dbo.AspNetUsers
WHERE UserName = 'hr@worksphere.local';

IF @HRUserId IS NULL
BEGIN
    THROW 50001, 'HR account not found. Check the username.', 1;
END;

INSERT INTO dbo.HRPersonAssignments (HRUserId, PersonId)
SELECT @HRUserId, p.PersonId
FROM dbo.Persons p
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.HRPersonAssignments a
    WHERE a.HRUserId = @HRUserId
      AND a.PersonId = p.PersonId
);

SELECT
    u.UserName AS HR,
    p.FirstName,
    p.LastName,
    p.PersonType
FROM dbo.HRPersonAssignments a
INNER JOIN dbo.AspNetUsers u ON a.HRUserId = u.Id
INNER JOIN dbo.Persons p ON a.PersonId = p.PersonId
WHERE a.HRUserId = @HRUserId;





USE WorkSphereDB;
GO

IF OBJECT_ID('dbo.sp_AddAuditLog', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_AddAuditLog;
GO

CREATE PROCEDURE dbo.sp_AddAuditLog
    @UserName NVARCHAR(256),
    @Action NVARCHAR(100),
    @Details NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLogs
    (
        UserName,
        [Action],
        Details,
        CreatedAt
    )
    VALUES
    (
        @UserName,
        @Action,
        @Details,
        GETDATE()
    );
END;
GO




USE WorkSphereDB;
GO

SELECT
    DB_NAME() AS CurrentDatabase,
    OBJECT_ID('dbo.AuditLogs', 'U') AS AuditTableId,
    OBJECT_ID('dbo.sp_AddAuditLog', 'P') AS AuditProcedureId;



EXEC dbo.sp_AddAuditLog
    @UserName = 'admin@worksphere.local',
    @Action = 'TEST',
    @Details = 'Testing audit log functionality';


SELECT TOP 10 *
FROM dbo.AuditLogs
ORDER BY AuditId DESC;


SELECT * FROM Persons;
USE WorkSphereDB;
GO

IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs
    (
        AuditId INT IDENTITY(1,1) PRIMARY KEY,
        UserName NVARCHAR(256) NOT NULL,
        [Action] NVARCHAR(100) NOT NULL,
        Details NVARCHAR(MAX) NULL,
        CreatedAt DATETIME2 NOT NULL
            DEFAULT GETDATE()
    );
END;
GO
USE WorkSphereDB;
GO

IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs
    (
        AuditId INT IDENTITY(1,1) PRIMARY KEY,
        UserName NVARCHAR(256) NOT NULL,
        [Action] NVARCHAR(100) NOT NULL,
        Details NVARCHAR(MAX) NULL,
        CreatedAt DATETIME2 NOT NULL
            DEFAULT GETDATE()
    );
END;
GO



USE WorkSphereDB;
GO

CREATE OR ALTER PROCEDURE sp_DeletePerson
    @PersonId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- First remove HR assignment records
        DELETE FROM dbo.HRPersonAssignments
        WHERE PersonId = @PersonId;

        -- Then delete the person
        DELETE FROM dbo.Persons
        WHERE PersonId = @PersonId;

        IF @@ROWCOUNT = 0
        BEGIN
            THROW 50001, 'Person not found.', 1;
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


SELECT
    u.UserName,
    p.PersonId,
    CONCAT(p.FirstName, ' ', p.LastName) AS PersonName,
    p.PersonType
FROM dbo.HRPersonAssignments a
INNER JOIN dbo.AspNetUsers u
    ON u.Id = a.HRUserId
INNER JOIN dbo.Persons p
    ON p.PersonId = a.PersonId
ORDER BY u.UserName, p.PersonType, p.PersonId;



USE WorkSphereDB;
GO

-- Create the assignment table only if it does not exist
IF OBJECT_ID('dbo.HRPersonAssignments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HRPersonAssignments
    (
        AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
        HRUserId NVARCHAR(450) NOT NULL,
        PersonId INT NOT NULL,
        AssignedAt DATETIME DEFAULT GETDATE(),

        CONSTRAINT FK_HRAssignment_User
            FOREIGN KEY (HRUserId)
            REFERENCES dbo.AspNetUsers(Id),

        CONSTRAINT FK_HRAssignment_Person
            FOREIGN KEY (PersonId)
            REFERENCES dbo.Persons(PersonId),

        CONSTRAINT UQ_HRPerson
            UNIQUE (HRUserId, PersonId)
    );
END;
GO

-- Assign all existing people to the HR account
INSERT INTO dbo.HRPersonAssignments (HRUserId, PersonId)
SELECT u.Id, p.PersonId
FROM dbo.AspNetUsers u
CROSS JOIN dbo.Persons p
WHERE u.UserName = 'hr@worksphere.local'
AND NOT EXISTS
(
    SELECT 1
    FROM dbo.HRPersonAssignments a
    WHERE a.HRUserId = u.Id
      AND a.PersonId = p.PersonId
);
GO

-- Verify assignments
SELECT
    u.UserName AS HR,
    p.FirstName,
    p.LastName,
    p.PersonType
FROM dbo.HRPersonAssignments a
INNER JOIN dbo.AspNetUsers u
    ON a.HRUserId = u.Id
INNER JOIN dbo.Persons p
    ON a.PersonId = p.PersonId;
GO




EXEC dbo.sp_AddPerson
    @FirstName = 'Aarav',
    @LastName = 'Sharma',
    @Email = 'aarav@worksphere.local',
    @Phone = '9876500001',
    @PersonType = 'Employee',
    @DepartmentId = 1,
    @JobTitle = 'Software Developer',
    @College = NULL,
    @InternshipEndDate = NULL;

EXEC dbo.sp_AddPerson
    @FirstName = 'Priya',
    @LastName = 'Patil',
    @Email = 'priya@worksphere.local',
    @Phone = '9876500002',
    @PersonType = 'Employee',
    @DepartmentId = 2,
    @JobTitle = 'Software Tester',
    @College = NULL,
    @InternshipEndDate = NULL;

EXEC dbo.sp_AddPerson
    @FirstName = 'Rahul',
    @LastName = 'Deshmukh',
    @Email = 'rahul@worksphere.local',
    @Phone = '9876500003',
    @PersonType = 'Employee',
    @DepartmentId = 3,
    @JobTitle = 'HR Executive',
    @College = NULL,
    @InternshipEndDate = NULL;

EXEC dbo.sp_AddPerson
    @FirstName = 'Sneha',
    @LastName = 'Kulkarni',
    @Email = 'sneha@worksphere.local',
    @Phone = '9876500004',
    @PersonType = 'Employee',
    @DepartmentId = 4,
    @JobTitle = 'Security Analyst',
    @College = NULL,
    @InternshipEndDate = NULL;

EXEC dbo.sp_AddPerson
    @FirstName = 'Snehal',
    @LastName = 'More',
    @Email = 'snehal.more@worksphere.local',
    @Phone = '9876500005',
    @PersonType = 'Intern',
    @DepartmentId = 1,
    @JobTitle = 'Java Intern',
    @College = 'MES IMCC Pune',
    @InternshipEndDate = '2027-03-31';

EXEC dbo.sp_AddPerson
    @FirstName = 'Sancia',
    @LastName = 'Menezes',
    @Email = 'sancia@worksphere.local',
    @Phone = '9876500006',
    @PersonType = 'Intern',
    @DepartmentId = 2,
    @JobTitle = 'Testing Intern',
    @College = 'MES IMCC Pune',
    @InternshipEndDate = '2027-03-31';

EXEC dbo.sp_AddPerson
    @FirstName = 'Sanyukta',
    @LastName = 'Dhumal',
    @Email = 'sanyukta@worksphere.local',
    @Phone = '9876500007',
    @PersonType = 'Intern',
    @DepartmentId = 3,
    @JobTitle = 'HR Intern',
    @College = 'MES IMCC Pune',
    @InternshipEndDate = '2027-03-31';

EXEC dbo.sp_AddPerson
    @FirstName = 'Bhakti',
    @LastName = 'Sabane',
    @Email = 'bhakti@worksphere.local',
    @Phone = '9876500008',
    @PersonType = 'Intern',
    @DepartmentId = 4,
    @JobTitle = 'Cybersecurity Intern',
    @College = 'MES IMCC Pune',
    @InternshipEndDate = '2027-03-31';






USE WorkSphereDB;
GO

BEGIN TRANSACTION;

UPDATE Persons
SET FirstName = 'Devika',
    LastName = 'Rao',
    Email = 'devika.rao@worksphere.local'
WHERE PersonId = 13;

UPDATE Persons
SET FirstName = 'Manav',
    LastName = 'Shah',
    Email = 'manav.shah@worksphere.local'
WHERE PersonId = 14;

UPDATE Persons
SET FirstName = 'Isha',
    LastName = 'Kulkarni',
    Email = 'isha.kulkarni@worksphere.local'
WHERE PersonId = 15;

UPDATE Persons
SET FirstName = 'Kabir',
    LastName = 'Desai',
    Email = 'kabir.desai@worksphere.local'
WHERE PersonId = 16;

COMMIT TRANSACTION;
GO

SELECT PersonId, FirstName, LastName,
       Email, PersonType, DepartmentId
FROM Persons
ORDER BY PersonId;
GO



USE WorkSphereDB;

DECLARE @HR1 NVARCHAR(450);
DECLARE @HR2 NVARCHAR(450);

-- Get both HR account IDs automatically
SELECT @HR1 = Id
FROM dbo.AspNetUsers
WHERE UserName = 'hr@worksphere.local';

SELECT @HR2 = Id
FROM dbo.AspNetUsers
WHERE UserName = 'hr2@worksphere.local';

-- Stop if either account does not exist
IF @HR1 IS NULL OR @HR2 IS NULL
BEGIN
    PRINT 'One or both HR accounts are missing. Check Step 2.';
    RETURN;
END;

-- HR 1 assignments: PersonIds 1, 2, 3, 4, 9, 11, 13, 15
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 1;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 2;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 3;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 4;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 9;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 11;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 13;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR1, @PersonId = 15;

-- HR 2 assignments: PersonIds 5, 6, 7, 8, 10, 12, 14, 16
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 5;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 6;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 7;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 8;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 10;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 12;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 14;
EXEC dbo.sp_AssignPersonToHR @HRUserId = @HR2, @PersonId = 16;

-- Display assignments
SELECT
    u.UserName AS HRUsername,
    p.PersonId,
    p.FirstName,
    p.LastName,
    p.PersonType
FROM dbo.HRPersonAssignments a
INNER JOIN dbo.AspNetUsers u
    ON a.HRUserId = u.Id
INNER JOIN dbo.Persons p
    ON a.PersonId = p.PersonId
ORDER BY u.UserName, p.PersonId;





SELECT Id, UserName, Email
FROM dbo.AspNetUsers
WHERE UserName IN
(
    'hr@worksphere.local',
    'hr2@worksphere.local'
);


SELECT
    u.UserName,
    u.Email,
    r.Name AS RoleName
FROM AspNetUsers u
INNER JOIN AspNetUserRoles ur ON u.Id = ur.UserId
INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
WHERE u.UserName IN
(
    'hr@worksphere.local',
    'hr2@worksphere.local'
);

SELECT Id, UserName, Email
FROM dbo.AspNetUsers
WHERE UserName IN (
    'hr@worksphere.local',
    'hr2@worksphere.local'
);








SELECT
    u.UserName,
    u.Email,
    r.Name AS RoleName
FROM dbo.AspNetUsers u
INNER JOIN dbo.AspNetUserRoles ur
    ON u.Id = ur.UserId
INNER JOIN dbo.AspNetRoles r
    ON ur.RoleId = r.Id
WHERE u.UserName IN (
    'hr@worksphere.local',
    'hr2@worksphere.local'
);




USE WorkSphereDB;
GO

-- Check both HR accounts
SELECT Id, UserName
FROM dbo.AspNetUsers
WHERE UserName IN (
    'hr@worksphere.local',
    'hr2@worksphere.local'
);

-- Check all employees and interns
SELECT
    PersonId,
    FirstName,
    LastName,
    Email,
    PersonType,
    DepartmentId
FROM dbo.Persons
ORDER BY PersonType, PersonId;

USE WorkSphereDB;
GO

SELECT
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN
(
    'AspNetUsers',
    'AspNetRoles',
    'AspNetUserRoles',
    'AspNetUserClaims',
    'AspNetUserLogins',
    'AspNetUserTokens',
    'AspNetRoleClaims'
)
ORDER BY TABLE_NAME, ORDINAL_POSITION;


USE WorkSphereDB;
GO

/* ==========================================
   1. USER OPERATIONS
   ========================================== */

CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_GetById
    @Id NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.AspNetUsers
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_GetByNormalizedUserName
    @NormalizedUserName NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.AspNetUsers
    WHERE NormalizedUserName = @NormalizedUserName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_GetByNormalizedEmail
    @NormalizedEmail NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.AspNetUsers
    WHERE NormalizedEmail = @NormalizedEmail;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_Insert
    @Id NVARCHAR(450),
    @UserName NVARCHAR(256),
    @NormalizedUserName NVARCHAR(256),
    @Email NVARCHAR(256),
    @NormalizedEmail NVARCHAR(256),
    @EmailConfirmed BIT,
    @PasswordHash NVARCHAR(MAX),
    @SecurityStamp NVARCHAR(MAX),
    @ConcurrencyStamp NVARCHAR(MAX),
    @FullName NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AspNetUsers
    (
        Id, UserName, NormalizedUserName,
        Email, NormalizedEmail, EmailConfirmed,
        PasswordHash, SecurityStamp, ConcurrencyStamp,
        FullName, PhoneNumberConfirmed, TwoFactorEnabled,
        LockoutEnabled, AccessFailedCount
    )
    VALUES
    (
        @Id, @UserName, @NormalizedUserName,
        @Email, @NormalizedEmail, @EmailConfirmed,
        @PasswordHash, @SecurityStamp, @ConcurrencyStamp,
        @FullName, 0, 0, 1, 0
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_Update
    @Id NVARCHAR(450),
    @UserName NVARCHAR(256),
    @NormalizedUserName NVARCHAR(256),
    @Email NVARCHAR(256),
    @NormalizedEmail NVARCHAR(256),
    @EmailConfirmed BIT,
    @PasswordHash NVARCHAR(MAX),
    @SecurityStamp NVARCHAR(MAX),
    @ConcurrencyStamp NVARCHAR(MAX),
    @PhoneNumber NVARCHAR(MAX),
    @PhoneNumberConfirmed BIT,
    @TwoFactorEnabled BIT,
    @LockoutEnd DATETIMEOFFSET,
    @LockoutEnabled BIT,
    @AccessFailedCount INT,
    @FullName NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AspNetUsers
    SET
        UserName = @UserName,
        NormalizedUserName = @NormalizedUserName,
        Email = @Email,
        NormalizedEmail = @NormalizedEmail,
        EmailConfirmed = @EmailConfirmed,
        PasswordHash = @PasswordHash,
        SecurityStamp = @SecurityStamp,
        ConcurrencyStamp = @ConcurrencyStamp,
        PhoneNumber = @PhoneNumber,
        PhoneNumberConfirmed = @PhoneNumberConfirmed,
        TwoFactorEnabled = @TwoFactorEnabled,
        LockoutEnd = @LockoutEnd,
        LockoutEnabled = @LockoutEnabled,
        AccessFailedCount = @AccessFailedCount,
        FullName = @FullName
    WHERE Id = @Id;
END;
GO

/* ==========================================
   2. ROLE OPERATIONS
   ========================================== */

CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_GetById
    @Id NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.AspNetRoles
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_GetByNormalizedName
    @NormalizedName NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.AspNetRoles
    WHERE NormalizedName = @NormalizedName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_Insert
    @Id NVARCHAR(450),
    @Name NVARCHAR(256),
    @NormalizedName NVARCHAR(256),
    @ConcurrencyStamp NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AspNetRoles
        (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES
        (@Id, @Name, @NormalizedName, @ConcurrencyStamp);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_Update
    @Id NVARCHAR(450),
    @Name NVARCHAR(256),
    @NormalizedName NVARCHAR(256),
    @ConcurrencyStamp NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AspNetRoles
    SET
        Name = @Name,
        NormalizedName = @NormalizedName,
        ConcurrencyStamp = @ConcurrencyStamp
    WHERE Id = @Id;
END;
GO

/* ==========================================
   3. USER ROLE MAPPING
   ========================================== */

CREATE OR ALTER PROCEDURE dbo.usp_Identity_UserRole_Add
    @UserId NVARCHAR(450),
    @RoleId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.AspNetUserRoles
        WHERE UserId = @UserId AND RoleId = @RoleId
    )
    BEGIN
        INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
        VALUES (@UserId, @RoleId);
    END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_UserRole_Remove
    @UserId NVARCHAR(450),
    @RoleId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.AspNetUserRoles
    WHERE UserId = @UserId AND RoleId = @RoleId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_UserRole_GetRoles
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.Name
    FROM dbo.AspNetRoles r
    INNER JOIN dbo.AspNetUserRoles ur
        ON r.Id = ur.RoleId
    WHERE ur.UserId = @UserId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_UserRole_IsInRole
    @UserId NVARCHAR(450),
    @NormalizedRoleName NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(
        CASE WHEN EXISTS
        (
            SELECT 1
            FROM dbo.AspNetUserRoles ur
            INNER JOIN dbo.AspNetRoles r
                ON r.Id = ur.RoleId
            WHERE ur.UserId = @UserId
              AND r.NormalizedName = @NormalizedRoleName
        )
        THEN 1 ELSE 0 END
    AS BIT) AS IsInRole;
END;
GO

/* ==========================================
   4. ROLE LOOKUP FOR A USER
   ========================================== */

CREATE OR ALTER PROCEDURE dbo.usp_Identity_UserRole_GetUsersInRole
    @NormalizedRoleName NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.*
    FROM dbo.AspNetUsers u
    INNER JOIN dbo.AspNetUserRoles ur
        ON u.Id = ur.UserId
    INNER JOIN dbo.AspNetRoles r
        ON r.Id = ur.RoleId
    WHERE r.NormalizedName = @NormalizedRoleName;
END;
GO

SELECT name
FROM sys.procedures
WHERE name LIKE 'usp_Identity%'
ORDER BY name;


USE WorkSphereDB;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_Delete
    @Id NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.AspNetUserRoles
    WHERE UserId = @Id;

    DELETE FROM dbo.AspNetUserClaims
    WHERE UserId = @Id;

    DELETE FROM dbo.AspNetUserLogins
    WHERE UserId = @Id;

    DELETE FROM dbo.AspNetUserTokens
    WHERE UserId = @Id;

    DELETE FROM dbo.AspNetUsers
    WHERE Id = @Id;
END;
GO



USE WorkSphereDB;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_Update
    @Id NVARCHAR(450),
    @Name NVARCHAR(256),
    @NormalizedName NVARCHAR(256),
    @ConcurrencyStamp NVARCHAR(MAX),
    @OriginalConcurrencyStamp NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AspNetRoles
    SET Name = @Name,
        NormalizedName = @NormalizedName,
        ConcurrencyStamp = @ConcurrencyStamp
    WHERE Id = @Id
      AND (
          ConcurrencyStamp = @OriginalConcurrencyStamp
          OR (ConcurrencyStamp IS NULL AND @OriginalConcurrencyStamp IS NULL)
      );

    SELECT @@ROWCOUNT AS AffectedRows;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_Delete
    @Id NVARCHAR(450),
    @ConcurrencyStamp NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM dbo.AspNetUserRoles WHERE RoleId = @Id
    )
    BEGIN
        DELETE FROM dbo.AspNetUserRoles WHERE RoleId = @Id;
    END;

    DELETE FROM dbo.AspNetRoleClaims WHERE RoleId = @Id;

    DELETE FROM dbo.AspNetRoles
    WHERE Id = @Id
      AND (
          ConcurrencyStamp = @ConcurrencyStamp
          OR (ConcurrencyStamp IS NULL AND @ConcurrencyStamp IS NULL)
      );

    SELECT @@ROWCOUNT AS AffectedRows;
END;
GO


CREATE OR ALTER PROCEDURE dbo.usp_Identity_User_Update
    @Id NVARCHAR(450),
    @UserName NVARCHAR(256),
    @NormalizedUserName NVARCHAR(256),
    @Email NVARCHAR(256),
    @NormalizedEmail NVARCHAR(256),
    @EmailConfirmed BIT,
    @PasswordHash NVARCHAR(MAX),
    @SecurityStamp NVARCHAR(MAX),
    @ConcurrencyStamp NVARCHAR(MAX),
    @PhoneNumber NVARCHAR(MAX),
    @PhoneNumberConfirmed BIT,
    @TwoFactorEnabled BIT,
    @LockoutEnd DATETIMEOFFSET,
    @LockoutEnabled BIT,
    @AccessFailedCount INT,
    @FullName NVARCHAR(MAX),
    @OriginalConcurrencyStamp NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AspNetUsers
    SET
        UserName = @UserName,
        NormalizedUserName = @NormalizedUserName,
        Email = @Email,
        NormalizedEmail = @NormalizedEmail,
        EmailConfirmed = @EmailConfirmed,
        PasswordHash = @PasswordHash,
        SecurityStamp = @SecurityStamp,
        ConcurrencyStamp = @ConcurrencyStamp,
        PhoneNumber = @PhoneNumber,
        PhoneNumberConfirmed = @PhoneNumberConfirmed,
        TwoFactorEnabled = @TwoFactorEnabled,
        LockoutEnd = @LockoutEnd,
        LockoutEnabled = @LockoutEnabled,
        AccessFailedCount = @AccessFailedCount,
        FullName = @FullName
    WHERE Id = @Id
      AND (
          ConcurrencyStamp = @OriginalConcurrencyStamp
          OR (ConcurrencyStamp IS NULL AND @OriginalConcurrencyStamp IS NULL)
      );

    SELECT @@ROWCOUNT;
END;
GO


CREATE OR ALTER PROCEDURE dbo.usp_Identity_Role_Delete
    @Id NVARCHAR(450),
    @ConcurrencyStamp NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.AspNetRoles
        WHERE Id = @Id
          AND (
              ConcurrencyStamp = @ConcurrencyStamp
              OR (ConcurrencyStamp IS NULL AND @ConcurrencyStamp IS NULL)
          )
    )
    BEGIN
        ROLLBACK TRANSACTION;
        SELECT 0;
        RETURN;
    END;

    DELETE FROM dbo.AspNetUserRoles WHERE RoleId = @Id;
    DELETE FROM dbo.AspNetRoleClaims WHERE RoleId = @Id;
    DELETE FROM dbo.AspNetRoles WHERE Id = @Id;

    COMMIT TRANSACTION;

    SELECT 1;
END;
GO

USE WorkSphereDB;
GO

SELECT NormalizedUserName, COUNT(*) AS Total
FROM dbo.AspNetUsers
WHERE NormalizedUserName IS NOT NULL
GROUP BY NormalizedUserName
HAVING COUNT(*) > 1;

SELECT NormalizedEmail, COUNT(*) AS Total
FROM dbo.AspNetUsers
WHERE NormalizedEmail IS NOT NULL
GROUP BY NormalizedEmail
HAVING COUNT(*) > 1;

SELECT NormalizedName, COUNT(*) AS Total
FROM dbo.AspNetRoles
WHERE NormalizedName IS NOT NULL
GROUP BY NormalizedName
HAVING COUNT(*) > 1;

CREATE UNIQUE INDEX UX_AspNetUsers_NormalizedUserName
ON dbo.AspNetUsers(NormalizedUserName)
WHERE NormalizedUserName IS NOT NULL;
GO

CREATE INDEX IX_AspNetUsers_NormalizedEmail
ON dbo.AspNetUsers(NormalizedEmail);
GO

CREATE UNIQUE INDEX UX_AspNetRoles_NormalizedName
ON dbo.AspNetRoles(NormalizedName)
WHERE NormalizedName IS NOT NULL;
GO

USE WorkSphereDB;
GO

-- Check whether users have the correct roles
SELECT
    u.Id,
    u.UserName,
    u.Email,
    r.Name AS RoleName,
    r.NormalizedName
FROM dbo.AspNetUsers u
LEFT JOIN dbo.AspNetUserRoles ur
    ON u.Id = ur.UserId
LEFT JOIN dbo.AspNetRoles r
    ON ur.RoleId = r.Id
ORDER BY u.UserName;
GO

-- Check employee records
SELECT * FROM dbo.Employees;
GO

-- Check intern records
SELECT * FROM dbo.Interns;
GO


SELECT
    TABLE_SCHEMA,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO
USE WorkSphereDB;
GO

SELECT
    name,
    type_desc
FROM sys.objects
WHERE type IN ('P', 'V')
ORDER BY type_desc, name;
GO

EXEC sp_help 'dbo.Persons';
GO

-- 2. Departments table
EXEC sp_help 'dbo.Departments';
GO

-- 3. HR-to-person assignment table
EXEC sp_help 'dbo.HRPersonAssignments';
GO


USE WorkSphereDB;
GO

EXEC sp_helptext 'dbo.sp_GetAllPersons';
GO

EXEC sp_helptext 'dbo.sp_GetPersonsForHR';
GO

EXEC sp_helptext 'dbo.sp_GetPersonById';
GO

EXEC sp_helptext 'dbo.sp_SearchPersons';
GO


SELECT
    PersonType,
    COUNT(*) AS TotalPeople
FROM dbo.Persons
GROUP BY PersonType;
GO