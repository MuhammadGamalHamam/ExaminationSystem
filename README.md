# ExaminationSystem

> Desktop examination system for creating exams, managing students and questions, and viewing results.

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4)
![WPF](https://img.shields.io/badge/UI-WPF-512BD4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927)
![EF Core](https://img.shields.io/badge/ORM-Entity%20Framework%20Core%2011-512BD4)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)

## What is it?

A **Windows desktop application** for schools and training centers to run exams: build a question bank, create exams, register students, let students take the exam on screen, and view their results.

## Features

- Manage courses, students, instructors, managers, and login accounts
- Question bank - multiple-choice, true/false, and text questions
- Create exams, add questions to them, and assign students
- Students take the exam on screen with a timer
- View results per student and per course, including grading text answers

## Tech stack

| Layer | Technology |
|---|---|
| Language | C# (.NET 11) |
| Desktop UI | WPF (`net11.0-windows`, 27 screens) |
| Data access | Entity Framework Core 11 (SqlServer + Proxies, both v11.0.0) |
| Database | Microsoft SQL Server, database `ExaminationTest` |
| Roles | Manager, Instructor, Student |

## Getting started

**Prerequisites:** Windows 10/11, .NET 11 SDK, SQL Server, Visual Studio 2026.

```bash
git clone https://github.com/MuhammadGamalHamam/ExaminationSystem.git
```

1. Open `projectex.sln` in Visual Studio 2026.
2. The connection string is in `projectex/projectex/Model/Context.cs` - it points to a local SQL Server instance (`.`) and database `ExaminationTest` with Windows authentication. Change it if your instance is different.
3. Make sure the `ExaminationTest` database exists on your SQL Server, then press **F5** to run.

> Note: the repository does not include a database creation script or a test project. The database must already exist (or be created from the EF Core model) before running.

## Project structure

```
projectex.sln
projectex/
└── projectex/        # WPF application
    ├── *.xaml / *.xaml.cs   # 27 screens (manager, instructor, student, exams, results)
    ├── Model/        # EF Core entities (Course, Exam, Question, Student, …)
    └── Properties/
```

---

**Author:** Muhammad Gamal Hamam - Senior .NET Full-Stack Developer
