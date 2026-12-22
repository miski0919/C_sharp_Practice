# SQL CommandBuilder Object (ADO.NET WinForms Demo)

This project is a simple C# Windows Forms application that demonstrates how to work with Microsoft SQL Server using ADO.NET and SqlCommandBuilder.

The application connects to SQL Server, retrieves student records, displays them in a DataGridView, and performs database operations.

## 1. Project Overview

The project demonstrates the use of:

- SqlConnection
- SqlCommand
- SqlDataAdapter
- SqlCommandBuilder
- DataTable
- DataGridView

## 2. Database Information

- **Server Instance:** `DESKTOP-63QLC52\SQLEXPRESS`
- **Database:** `StudentDB`
- **Table:** `Students`

## 3. Database Schema

| Column | Data Type | Constraint |
|---|---|---|
| StudentID | INT | PRIMARY KEY |
| StudentName | VARCHAR(100) | - |
| Department | VARCHAR(100) | - |
| Email | VARCHAR(100) | - |

## 4. SQL Database Setup

The following SQL script creates the database, creates the Students table, inserts three student records, and displays the records.

```sql
CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

CREATE TABLE Students
(
    StudentID INT PRIMARY KEY,
    StudentName VARCHAR(100),
    Department VARCHAR(100),
    Email VARCHAR(100)
);
GO

INSERT INTO Students
VALUES
(1, 'Miski C Maalik', 'Computer Science', 'miski@gmail.com'),
(2, 'Aisha Mohamed', 'Business', 'aisha@gmail.com'),
(3, 'Fadumo Ibrahim', 'IT', 'fadumo@gmail.com');
GO

SELECT * FROM Students;
```

## 5. Windows Forms Application

The Windows Forms application contains:

- TextBoxes for entering student information.
- Buttons for CRUD operations.
- SaveBuilder button for saving changes using SqlCommandBuilder.
- DataGridView for displaying student records.

## 6. CRUD Operations

The application demonstrates the following operations:

- **Create:** Add new student records.
- **Read:** Retrieve student records from SQL Server.
- **Update:** Modify existing student information.
- **Delete:** Remove student records.
- **SaveBuilder:** Save DataTable changes using SqlCommandBuilder and SqlDataAdapter.

## 7. SqlCommandBuilder Implementation

SqlCommandBuilder automatically generates the SQL INSERT, UPDATE, and DELETE commands based on the SELECT command associated with the SqlDataAdapter.

This makes database operations easier without manually writing all three SQL commands.

## 8. Screenshots

The project includes screenshots of:

1. SQL Server database creation.
2. Students table and database records.
3. C# Windows Forms design.
4. SqlCommandBuilder implementation.
5. DataGridView displaying student records.
6. Program execution and output.

## 9. Technologies Used

- C#
- Windows Forms
- ADO.NET
- Microsoft SQL Server
- Visual Studio
- SQL Server Management Studio (SSMS)

## 10. Conclusion

This project demonstrates how SqlCommandBuilder works with SqlDataAdapter to simplify database operations in a C# Windows Forms application. It also provides practical experience in connecting C# applications to SQL Server and managing student records.

## 11. References

- [Microsoft Learn – Generate Commands with CommandBuilders](https://learn.microsoft.com/en-us/sql/connect/ado-net/generate-commands-with-commandbuilders)
- [Microsoft Learn – SqlCommandBuilder Class](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlcommandbuilder)
- [Microsoft Learn – ADO.NET Overview](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/)
