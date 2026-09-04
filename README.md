# 🎓 School Management System — Entity Framework Core (Database First)

[![.NET Core](https://img.shields.io/badge/.NET_Core-10.0-512BD4.svg?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Entity Framework Core](https://img.shields.io/badge/EF_Core-Database_First-512BD4.svg)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2019%2B-CC292B.svg?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![React](https://img.shields.io/badge/React-18-61DAFB.svg?logo=react&logoColor=black)](https://react.dev/)
[![xUnit](https://img.shields.io/badge/Tests-14_xUnit_Passed-brightgreen.svg)](https://xunit.net/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A full-stack enterprise web application for managing student academic records with role-based access control (RBAC), built using ASP.NET Core Web API, Entity Framework Core Database-First architecture, SQL Server, and a reactive React single-page frontend.

---

## 📌 Architecture & Design

In this **Database-First** approach, the SQL Server database schema acts as the single source of truth. EF Core reverse-engineers the database tables (`Users`, `Students`) into C# entity models and a strongly-typed `SchoolDbContext`.

```mermaid
flowchart LR
    subgraph Client ["Frontend (React 18)"]
        UI[User / Teacher / Student View]
        Axios[Axios HTTP Client + JWT Interceptor]
    end

    subgraph API ["ASP.NET Core Web API (.NET 10)"]
        AuthCtrl[AuthController (JWT + SHA256)]
        StudentCtrl[StudentsController (RBAC)]
        Context[SchoolDbContext]
    end

    subgraph Database ["SQL Server Database"]
        DB[(SchoolDB)]
        TUsers[Users Table]
        TStudents[Students Table]
    end

    UI --> Axios
    Axios --> AuthCtrl
    Axios --> StudentCtrl
    AuthCtrl --> Context
    StudentCtrl --> Context
    Context --> DB
    DB --- TUsers
    DB --- TStudents
```

---

## ✨ Key Features

- **Role-Based Access Control (RBAC)**:
  - 👨‍🏫 **Teachers**: Full CRUD capabilities (create, view, update, delete student records).
  - 🎓 **Students**: Secure read-only access to view directory listings.
- **JWT Stateless Authentication**: Secure token-based session handling with cryptographic hashing.
- **Automated Test Coverage**:
  - **14 xUnit Backend Unit Tests** validating service layer logic, authorization gates, and data access.
  - **16 Jest Unit Tests** validating React component state and form interactions.
- **Strict Data Validation**: Server-side and client-side validation for dates, designations, and required attributes.

---

## 🛠️ Tech Stack

| Layer | Technologies |
| :--- | :--- |
| **Backend API** | ASP.NET Core Web API (.NET 10.0 / .NET 8.0) |
| **ORM / Data Access** | Entity Framework Core (Database-First Scaffold) |
| **Database** | Microsoft SQL Server |
| **Authentication** | JWT (JSON Web Tokens), SHA-256 password hashing |
| **Frontend** | React 18, Axios, CSS3 Flex/Grid |
| **Testing** | xUnit (14 tests), Jest & React Testing Library (16 tests) |

---

## 🚀 Quickstart & Setup Guide

### Prerequisites
- [.NET 8.0 or 10.0 SDK](https://dotnet.microsoft.com/download)
- [Node.js (v18+)](https://nodejs.org/)
- Microsoft SQL Server (Developer or Express edition) + SSMS

### 1. Database Initialization
Connect to your local SQL Server instance and execute the schema initialization script:

```sql
CREATE DATABASE schooldb;
GO

USE schooldb;
GO

CREATE TABLE users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL,
    dob DATE NOT NULL,
    designation NVARCHAR(50) NOT NULL,
    email NVARCHAR(100) UNIQUE NOT NULL,
    passwordhash NVARCHAR(256) NOT NULL
);

CREATE TABLE students (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL,
    email NVARCHAR(100) UNIQUE NOT NULL,
    grade NVARCHAR(10) NOT NULL,
    enrolleddate DATE NOT NULL
);
GO
```

### 2. Backend API Setup
```bash
cd SchoolAPI
dotnet restore
dotnet run
```
The API starts on `http://localhost:5091` (Swagger UI available at `http://localhost:5091/swagger`).

### 3. Frontend Setup
```bash
cd school-ui
npm install
npm start
```
The client will launch at `http://localhost:3000`.

### 4. Running Tests
```bash
# Run backend test suite
dotnet test SchoolAPI.Tests

# Run frontend tests
cd school-ui && npm test
```

---

## 📂 Repository Layout

```
entity_fw_dbfirst/
├── SchoolAPI/               # ASP.NET Core Web API project
│   ├── Controllers/         # Auth & Students endpoints
│   ├── Models/              # Scaffolded EF Core entity models
│   ├── appsettings.json     # Connection string & JWT configuration
│   └── Program.cs           # Dependency injection & middleware pipeline
├── SchoolAPI.Tests/         # 14 xUnit backend unit test specifications
├── school-ui/               # React 18 Single Page Application
│   ├── src/                 # Components, authentication contexts, and Axios clients
│   └── package.json
├── SQLQuery1.sql            # SQL schema definition script
└── README.md
```
