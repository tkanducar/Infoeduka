USE master;
GO

-- Kreiranje baze Infoeduka ako jos ne postoji
IF DB_ID(N'Infoeduka') IS NULL
BEGIN
    CREATE DATABASE Infoeduka;
END;
GO
USE Infoeduka;
GO

-- Kreiranje tablice kolegija ako jos ne postoji
IF OBJECT_ID(N'dbo.Course', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Course
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(256) NOT NULL,

        CONSTRAINT CK_Course_Name
            CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
    );
END;
GO