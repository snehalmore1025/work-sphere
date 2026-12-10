# WorkSphere

WorkSphere is a web-based Employee and Intern Management System built with ASP.NET Core MVC.

The project is designed to explore real-world enterprise application development by combining clean architecture principles, secure coding practices, database design, authentication, authorization, and maintainable application structure.

## Tech Stack

- C#
- .NET 10
- ASP.NET Core MVC
- Razor Views
- SQL Server
- Dapper
- Stored Procedures
- ASP.NET Core Identity
- Entity Framework Core
- Bootstrap
- JavaScript

## Core Features

### Employee Management
- Create employee records
- Update employee information
- View employee details
- Delete employee records
- Search employees

### Intern Management
- Create intern records
- Manage internship details
- Track internship end dates
- Store resume information
- Search interns

### Department Management
- Create departments
- Manage department assignments
- View employees and interns by department

### Authentication & Authorization
- User registration
- Secure login/logout
- Role-based access control
- Protected application areas
- Identity-based user management

### Audit & Monitoring
- Record application activities
- Track important user actions
- Maintain audit logs

### Search & Data Access
- Search by name
- Stored Procedure based database operations
- Dapper-based data access layer

---

## Architecture

```text
View
 ↓
Controller
 ↓
Service
 ↓
Repository
 ↓
Dapper
 ↓
Stored Procedure
 ↓
SQL Server
```

The application follows a layered architecture to promote:

- Separation of Concerns
- Maintainability
- Testability
- Scalability
- Clean Code Practices

---

## Security Goals

Security is a core objective of this project.

The application is being developed with consideration for:

- ASP.NET Core Identity Authentication
- Role-Based Authorization
- Password Hashing
- Secure Session Management
- Input Validation
- Secure Configuration Management
- Protection against SQL Injection through Parameterized Stored Procedures
- OWASP Secure Development Practices
- Secure Handling of Sensitive Configuration Data
- Principle of Least Privilege
- Audit Logging of Critical Actions

---

## Concepts Practiced

- MVC Architecture
- Object-Oriented Programming
- Dependency Injection
- Repository Pattern
- Service Layer Pattern
- Dapper ORM
- Stored Procedures
- ASP.NET Core Identity
- SOLID Principles
- Secure Coding Practices
- Layered Application Design

---

## Project Status

🚧 Active Development

Current focus:
- Core CRUD Operations
- Authentication & Authorization
- Security Implementation
- Audit Logging
- Application Hardening

---

## Running the Project

```bash
git clone https://github.com/yourusername/WorkSphere.git
cd WorkSphere
dotnet run
```

---

### Project Vision

WorkSphere is more than a CRUD application. The goal is to build a secure, maintainable, and scalable ASP.NET Core application while gaining a deeper understanding of enterprise development patterns, architectural principles, and modern security practices.
