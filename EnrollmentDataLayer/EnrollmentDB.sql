-- WARNING: it deletes any existing "EnrollmentDB" database and starts fresh.
USE master;
GO
IF DB_ID('EnrollmentDB') IS NOT NULL
BEGIN
    ALTER DATABASE EnrollmentDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EnrollmentDB;
END
GO
CREATE DATABASE EnrollmentDB;
GO
USE EnrollmentDB;
GO

CREATE TABLE Students (
    StudentNumber VARCHAR(20)  NOT NULL PRIMARY KEY,
    FirstName     NVARCHAR(50) NOT NULL,
    MiddleName    NVARCHAR(50) NULL,
    LastName      NVARCHAR(50) NOT NULL,
    Program       VARCHAR(20)  NOT NULL,
    YearLevel     INT          NOT NULL,
    Section       VARCHAR(10)  NOT NULL
);

CREATE TABLE Subjects (
    SubjectCode  VARCHAR(20)   NOT NULL PRIMARY KEY,
    SubjectTitle NVARCHAR(100) NOT NULL,
    Units        INT           NOT NULL
);

CREATE TABLE Enrollments (
    StudentNumber VARCHAR(20) NOT NULL REFERENCES Students(StudentNumber),
    SubjectCode   VARCHAR(20) NOT NULL REFERENCES Subjects(SubjectCode),
    PRIMARY KEY (StudentNumber, SubjectCode)
);

-- Logins. A student's username is their student number.
-- The password is never stored, only a salted hash of it.
CREATE TABLE Accounts (
    Username     VARCHAR(20)   NOT NULL PRIMARY KEY,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role         VARCHAR(10)   NOT NULL CHECK (Role IN ('Faculty', 'Student'))
);

INSERT INTO Subjects (SubjectCode, SubjectTitle, Units) VALUES
    ('SUBJ101', 'Introduction to Computing', 3),
    ('SUBJ102', 'Basic Computer Hardware Servicing', 3),
    ('SUBJ103', 'PATHFIT 1', 2),
    ('SUBJ104', 'Advanced Programming', 3),
    ('SUBJ105', 'Fundamentals of Research', 3),
    ('SUBJ106', 'Multimedia', 3),
    ('SUBJ107', 'Systems Analysis and Design', 3),
    ('SUBJ108', 'Project Management', 3),
    ('SUBJ109', 'Web Development', 3),
    ('SUBJ110', 'Object Oriented Programming', 3),
    ('SUBJ111', 'Information Management', 3),
    ('SUBJ112', 'Business Intelligence', 3),
    ('SUBJ113', 'Network Administration', 3),
    ('SUBJ114', 'Basic Electronics', 2),
    ('SUBJ115', 'Discrete Structures', 3),
    ('SUBJ116', 'Technopreneurship', 3),
    ('SUBJ117', 'Operating Systems', 3);

-- Starting faculty account.  Username: faculty   Password: faculty123
INSERT INTO Accounts (Username, PasswordHash, Role) VALUES
    ('faculty', '100000.cuR7vSZb5hhGA9yV916UqQ==.cotHN0006SamOitMybYelKmkxodCZokfUFUfToG+8Dc=', 'Faculty');
GO