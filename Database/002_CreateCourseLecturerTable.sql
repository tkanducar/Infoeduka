USE Infoeduka;
GO

-- Kreiranje spojne tablice predavaca i kolegija
IF OBJECT_ID(N'dbo.CourseLecturer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CourseLecturer
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CourseId INT NOT NULL,
        LecturerId NVARCHAR(450) NOT NULL,

        CONSTRAINT FK_CourseLecturer_Course
            FOREIGN KEY (CourseId)
            REFERENCES dbo.Course(Id),

        CONSTRAINT FK_CourseLecturer_Lecturer
            FOREIGN KEY (LecturerId)
            REFERENCES dbo.AspNetUsers(Id),

        CONSTRAINT UQ_CourseLecturer
            UNIQUE NONCLUSTERED (CourseId, LecturerId)
    );
END;
GO