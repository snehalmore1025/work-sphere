# WorkSphere – Employee & Intern Management System

WorkSphere is an ASP.NET Core MVC-based web application designed to manage employee and intern records within an organization. It provides role-based access, centralized record management, database operations using Dapper, and security controls to protect application data.

The application is designed around three user roles — **Admin, HR, and Viewer** — with different access permissions based on their responsibilities.

---

## 1. Project Overview

Managing employee and intern information manually can make record maintenance, access control, and tracking difficult.

WorkSphere provides a centralized platform where authorized users can:

- Manage employee and intern records.
- View and maintain department-related information.
- Control access based on user roles.
- Restrict HR users to their assigned records.
- Provide read-only access to Viewer users.
- Maintain audit logs of important operations.
- Handle authentication and authorization securely.

## 2. Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core MVC | Web application framework |
| Dapper | Micro-ORM for database operations |
| SQL Server | Relational database |
| Stored Procedures | Encapsulate database operations |
| ASP.NET Core Identity | User authentication and role management |
| HTML5 | Page structure |
| CSS3 | Styling and layout |
| JavaScript | Client-side interactions |
| Bootstrap | Responsive UI components |
| Git & GitHub | Version control and source management |
| Visual Studio | Development environment |

## 3. Application Architecture

WorkSphere follows the Model-View-Controller (MVC) pattern.

The application separates user interface handling, application logic, and database operations into different components.

```text
WorkSphere
│
├── Controllers
│   └── Handle HTTP requests and application flow
│
├── Models
│   └── Represent application data
│
├── Views
│   └── Contain Razor pages and user interface
│
├── ViewModels
│   └── Transfer data between controllers and views
│
├── Interfaces
│   └── Define repository contracts
│
├── Repositories
│   └── Implement database operations using Dapper
│
├── Data
│   └── Database connection and data access configuration
│
├── Services
│   └── Handle supporting application operations
│
└── wwwroot
    └── Static files such as CSS, JavaScript and images
```

### Request Flow

```text
User
  |
  v
MVC Controller
  |
  v
Repository Interface
  |
  v
Repository Implementation
  |
  v
Dapper
  |
  v
SQL Server Stored Procedure
  |
  v
Database
```

**How it works:**

1. The user performs an operation through the web interface.
2. The controller receives and validates the request.
3. The controller calls the appropriate repository method.
4. The repository uses Dapper to execute the database command.
5. SQL Server processes the stored procedure.
6. The result is returned to the repository and then to the controller.
7. The controller returns a view or redirects the user.

## 4. User Roles and Access Control

WorkSphere uses role-based authorization to control access to application functionality.

| Role | Responsibilities |
|---|---|
| Admin | Manages application records and administrative operations. |
| HR | Manages employee and intern records assigned to the HR user. |
| Viewer | Has read-only access to permitted records, such as those relevant to a team or department lead. |

### Role-Based Authorization

ASP.NET Core authorization attributes are used to restrict access to controller actions.

Example:

```csharp
[Authorize(Roles = "Admin,HR")]
public IActionResult Create()
{
    return View();
}
```

Only authenticated users belonging to the Admin or HR role can access this action.

Role-based authorization controls which operations a user can perform. Record-level authorization is additionally required to ensure that users can access only the records they are permitted to view or modify.

## 5. Main Application Modules

### 5.1 Authentication

- User login and sign-out.
- Authenticated access to protected application pages.
- Identity-based user management and role handling.
- Restricted access for unauthenticated users.

### 5.2 Employee Management

- Create employee records.
- View employee information.
- Update existing employee details.
- Delete records according to assigned permissions.
- Search and retrieve employee information.

### 5.3 Intern Management

- Register new interns.
- Maintain intern details.
- Track internship-related information.
- Store college and internship end-date information.
- Manage intern records according to user permissions.

### 5.4 HR Management

- Manage HR user assignments.
- Restrict HR access to assigned employee and intern records.
- Separate HR responsibilities through authorization and record-level access checks.

### 5.5 Viewer Access

- Provides read-only access to permitted information.
- Prevents unauthorized modification of employee and intern records.

### 5.6 Audit Logging

Important application operations are recorded in an audit log.

Example:

```text
User       : Snehal
Action     : CREATE
Description: Created Employee: Snehal Patil
```

Audit logs help administrators understand who performed an operation and what activity was carried out.

### 5.7 Resume Management

The application supports resume-related information for employee and intern records.

Resume handling should enforce file validation, controlled storage, and authorization checks before a file can be accessed or downloaded.

## 6. Database Design

WorkSphere uses Microsoft SQL Server as its relational database.

The database maintains information required for authentication, authorization, employee management, intern management, department management, and audit tracking.

### Main Data Areas

| Data area | Purpose |
|---|---|
| Identity Users | Stores application user information |
| Identity Roles | Defines Admin, HR and Viewer roles |
| User-Role Mapping | Associates users with application roles |
| Person | Stores employee and intern details |
| Department | Maintains department information |
| HR Assignments | Maintains HR-to-record assignments |
| Audit Logs | Records important application activities |

The exact table names and relationships should be verified against the SQL Server database schema.

### Stored Procedures

Stored procedures are used to encapsulate database operations.

Examples of repository operations include:

- `sp_GetAllPersons`
- `sp_GetPersonsForHR`
- `sp_GetPersonById`
- `sp_AddPerson`
- `sp_UpdatePerson`
- `sp_DeletePerson`
- `sp_SearchPersons`

The repository calls these procedures through Dapper.

Example:

```csharp
await connection.ExecuteAsync(
    "sp_AddPerson",
    new
    {
        person.FirstName,
        person.LastName,
        person.Email,
        person.Phone,
        person.PersonType,
        person.DepartmentId
    },
    commandType: CommandType.StoredProcedure);
```

Here:

- `ExecuteAsync()` executes a database command.
- The anonymous object supplies parameters.
- `CommandType.StoredProcedure` tells Dapper that the command is a stored procedure.
- Dapper maps the supplied parameters to the procedure's parameters.

## 7. Why Dapper?

Dapper is a lightweight micro-ORM for .NET applications.

It provides a simple way to execute SQL queries and stored procedures and map database results to C# objects.

### Dapper vs Entity Framework Core

| Feature | Dapper | Entity Framework Core |
|---|---|---|
| ORM type | Micro-ORM | Full ORM |
| Query execution | SQL and stored procedures | LINQ and SQL |
| SQL control | More direct control | More abstraction |
| Object mapping | Lightweight mapping | Change tracking and mapping |
| Change tracking | Not provided automatically | Supported |
| Migrations | Not built in | Supported |
| Performance overhead | Generally low | Generally higher abstraction overhead |

**Why Dapper is used in WorkSphere:**

- Direct control over database operations.
- Lightweight object mapping.
- Explicit use of stored procedures.
- Less ORM abstraction.
- Suitable for applications where developers want to control SQL execution.

Dapper does not automatically protect an application from SQL injection. Parameterized queries, secure stored procedures, and appropriate database permissions are still necessary.

## 8. Security Implementation

Security is an important consideration in WorkSphere.

The application uses or is designed around the following security controls:

| Security control | Purpose |
|---|---|
| Authentication | Verifies the identity of users |
| Role-Based Authorization | Restricts functionality based on user roles |
| Record-Level Authorization | Restricts access to assigned records |
| Anti-Forgery Tokens | Helps prevent Cross-Site Request Forgery (CSRF) |
| Model Validation | Validates submitted application data |
| Parameterized Database Commands | Helps prevent SQL injection |
| Stored Procedures | Encapsulates database operations |
| Audit Logging | Maintains records of important operations |
| Controlled Resume Access | Prevents unauthorized file access |

### CSRF Protection

POST actions use anti-forgery validation.

Example:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Person person)
{
    // Validation and database operation
}
```

The application validates the anti-forgery token before allowing the request to reach the action.

### Input Validation

Data Annotations are used to validate application model properties.

Example:

```csharp
[Required]
[StringLength(50)]
public string FirstName { get; set; } = string.Empty;

[Required]
[EmailAddress]
public string Email { get; set; } = string.Empty;
```

Server-side validation is important because client-side validation can be bypassed.

### SQL Injection Prevention

Dapper supports parameterized commands.

Example:

```csharp
await connection.QueryAsync<Person>(
    "sp_GetPersonById",
    new { PersonId = personId },
    commandType: CommandType.StoredProcedure);
```

The parameter is supplied separately instead of being concatenated into SQL text.

Stored procedures must also be implemented safely, especially when dynamic SQL is used.

## 9. OWASP Security Awareness

WorkSphere considers common web application security risks identified by OWASP.

| OWASP Risk | Relevant application security measure |
|---|---|
| Broken Access Control | Role-based and record-level authorization |
| Cryptographic Failures | Secure handling of credentials and sensitive data |
| Injection | Parameterized database commands |
| Insecure Design | Defined roles and access restrictions |
| Security Misconfiguration | Secure application and database configuration |
| Vulnerable Components | Keep application dependencies updated |
| Authentication Failures | Identity-based authentication |
| Software and Data Integrity Failures | Controlled application changes and dependency management |
| Security Logging and Monitoring Failures | Audit logging |
| Server-Side Request Forgery (SSRF) | Validate and restrict server-side outbound requests where applicable |

These are security considerations and controls, not a claim that the application has undergone a formal OWASP security audit or penetration test.

## 10. Application Setup

### Prerequisites

Install the following:

- Visual Studio with ASP.NET and web development workload.
- .NET SDK compatible with the project target framework.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- Git.

### Step 1: Clone the Repository

```bash
git clone https://github.com/snehalmore1025/work-sphere.git
```

### Step 2: Open the Project

Open the WorkSphere solution file (`.sln`) in Visual Studio.

### Step 3: Restore Dependencies

Run:

```bash
dotnet restore
```

### Step 4: Configure the Database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Create or select the WorkSphere database.
4. Execute the project's database creation scripts.
5. Create the required tables, relationships, and stored procedures.
6. Configure the required Identity users and roles.

Use the SQL scripts maintained with the project. The database schema and stored procedure definitions must be available before running the application.

### Step 5: Configure the Connection String

Store the database connection string securely using ASP.NET Core User Secrets during development.

Example:

```bash
dotnet user-secrets init
```

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
```

Replace the placeholder with your actual SQL Server connection string.

Do not commit actual passwords, credentials, or production connection strings to GitHub.

### Step 6: Build the Application

```bash
dotnet build
```

### Step 7: Run the Application

```bash
dotnet run
```

Open the localhost URL displayed in the terminal or Visual Studio output window.

## 11. Version Control

Git and GitHub are used to maintain the source code and track application changes.

Example Git workflow:

```bash
git add -A
git commit -m "Update WorkSphere application"
git push origin main
```

Sensitive configuration files, generated build folders, and local development files should be excluded from version control.

## 12. Future Enhancements

Potential improvements include:

- Advanced employee and intern search filters.
- Dashboard analytics and reporting.
- Export records to Excel or PDF.
- Improved audit log filtering.
- Enhanced file validation and secure document handling.
- Automated unit and integration testing.
- Pagination for large datasets.
- Improved application monitoring and error handling.

## 13. Learning Outcomes

Developing WorkSphere provides practical experience with:

- C# and ASP.NET Core MVC.
- MVC request handling and Razor views.
- Dapper-based database access.
- SQL Server and stored procedures.
- Repository pattern and dependency injection.
- Authentication and role-based authorization.
- Server-side input validation.
- CSRF protection.
- Secure database interaction.
- Git and GitHub version control.

## 14. Author

**Snehal More**

MCA Student | Software Development Intern

GitHub: [snehalmore1025](https://github.com/snehalmore1025)

---

**Project:** WorkSphere – Employee & Intern Management System  
**Framework:** ASP.NET Core MVC  
**Database:** Microsoft SQL Server  
**Data Access:** Dapper  
**Repository:** [WorkSphere on GitHub](https://github.com/snehalmore1025/work-sphere)
