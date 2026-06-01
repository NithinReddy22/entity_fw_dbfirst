CREATE DATABASE SchoolDB;
GO
USE SchoolDB;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DOB DATE NOT NULL,
    Designation NVARCHAR(50) NOT NULL, -- 'Teacher' or 'Student'
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL
);

CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Course NVARCHAR(100) NOT NULL
);

-- Seed Data (Password for both is 'password123' hashed with SHA256)
INSERT INTO Users (Name, DOB, Designation, Email, PasswordHash) VALUES 
('Nithin Teacher', '1985-05-15', 'Teacher', 'teacher@school.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f'),
('Jane Student', '2005-08-20', 'Student', 'student@school.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f');

INSERT INTO Students (Name, Age, Course) VALUES 
('Jane Student', 20, 'BTech Computer Science');
GO