# TP3 Student Management
TP3 is a Windows desktop application for managing student records. It is built with C# and Windows Forms, stores data in PostgreSQL, and uses Npgsql for database access.
The application provides the following operations:
- View all students in a table
- Add a student
- Search by first name, last name, or email
- Modify an existing student
- Delete a student after confirmation
- Refresh the student list
## Technology
- C# and Windows Forms
- .NET Framework 4.7.2
- PostgreSQL
- Npgsql 4.1.14
- Visual Studio solution
## Prerequisites
- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET Framework 4.7.2 Developer Pack
- A running PostgreSQL server
- NuGet package restore
## Database Setup
Create a PostgreSQL database and a `student` table containing the columns used by the application:
```sql
CREATE TABLE student (
    student_id SERIAL PRIMARY KEY,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    birthdate DATE,
    email VARCHAR(255),
    address TEXT
);
```
The application defines its PostgreSQL connection separately in:
- `FormMain.cs`
- `FormInsert.cs`
- `StudentModify.cs`
Update the connection string in each file to match your PostgreSQL database:
```csharp
string connString =
    "Host=localhost;Port=5432;Database=your_database;Username=your_user;Password=your_password";
```
Use a dedicated PostgreSQL role with permission to read, insert, update, and delete rows in the `student` table.
## Build and Run
### Visual Studio
1. Open `TP3.sln`.
2. Restore the NuGet packages.
3. Select `Debug` or `Release`.
4. Build the solution.
5. Start the application. The executable is written to `bin\Debug\TP3.exe` or `bin\Release\TP3.exe`.
### Command Line
Run the following from the repository root in a Visual Studio Developer Command Prompt:
```powershell
nuget restore TP3.sln
msbuild TP3.sln /p:Configuration=Debug
.\bin\Debug\TP3.exe
```
## Using the Application
- **Insert** opens the form for creating a student.
- **Search** matches text against first name, last name, or email.
- **Modify** updates the selected row.
- **Delete** removes the selected row after confirmation.
- **Refresh** clears the search and reloads all records.
In the modify form, enter the birth date in `dd/MM/yyyy` format.
## Project Structure
| File | Purpose |
| --- | --- |
| `FormMain.cs` | Main window and list, search, refresh, modify, and delete operations |
| `FormInsert.cs` | Student insertion form |
| `StudentModify.cs` | Student record loading and update form |
| `Program.cs` | Application entry point |
| `TP3.csproj` | Visual Studio project and dependency configuration |
| `packages.config` | NuGet package versions |
| `App.config` | .NET runtime and assembly binding configuration |
## Security
Database credentials are currently embedded in the source code. For a production or shared environment, move them to environment variables or a protected configuration source and restrict the database role to the operations the application requires.
