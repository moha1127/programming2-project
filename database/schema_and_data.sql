IF DB_ID(N'UniversityParkingDB') IS NULL
    CREATE DATABASE UniversityParkingDB;
GO

USE UniversityParkingDB;
GO

SELECT DB_NAME() AS DatabaseName;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentID VARCHAR(20) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        GPA DECIMAL(3,2) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Permits', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permits (
        PermitID INT IDENTITY(1,1) PRIMARY KEY,
        StudentID VARCHAR(20) NOT NULL UNIQUE,
        PlateNumber NVARCHAR(20) NOT NULL UNIQUE,
        IssueDate DATE NOT NULL DEFAULT (CAST(GETDATE() AS DATE)),
        IsInside BIT NOT NULL DEFAULT (0),
        FOREIGN KEY (StudentID) REFERENCES dbo.Students(StudentID)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentID = '44451974')
BEGIN
    INSERT INTO dbo.Students (StudentID, FullName, GPA)
    VALUES ('44451974', N'mohammed khalid alghamdi', 3.80);
END;

SELECT StudentID, FullName, GPA
FROM dbo.Students
WHERE StudentID = '44451974';
IF NOT EXISTS (
    SELECT 1 FROM dbo.Students WHERE StudentID = '44454909'
)
BEGIN
    INSERT INTO dbo.Students (StudentID, FullName, GPA)
    VALUES ('44454909', N'faisal abdulmalik alrabie', 3.50);
END;