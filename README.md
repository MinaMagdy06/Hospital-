# Hospital Management System

A Windows desktop application for a small hospital. It is built with **C# / .NET 8 Windows Forms**, **ADO.NET (Microsoft.Data.SqlClient)** and **Microsoft SQL Server**.

It manages departments, doctors, patients and appointments. It also includes a dashboard, reports and charts.

---

## 1. Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload (includes the .NET 8 SDK)
- SQL Server **LocalDB** (installed with Visual Studio), SQL Server Express, or another SQL Server
- SQL Server Management Studio (SSMS) or `sqlcmd` to run the setup scripts

The NuGet package `Microsoft.Data.SqlClient` is restored automatically when the project is built.

## 2. Create the database

The scripts are in the `Database` folder. Run them **once, in this order**:

| Order | Script | What it does |
|---|---|---|
| 1 | `Database/01_schema.sql` | Creates the `HospitalDB` database, the 5 tables, primary keys, foreign keys, unique and check constraints, and indexes |
| 2 | `Database/02_seed.sql` | Inserts sample data: 5 departments, 6 doctors, 10 patients, 14 appointments, 3 user accounts |

**With SSMS:** connect to `(localdb)\MSSQLLocalDB`, open each script and press **Execute**.

**With sqlcmd:**

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "Database\01_schema.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "Database\02_seed.sql"
```

> The scripts are made for a new, empty database. To start again from zero, first run `DROP DATABASE HospitalDB;` and then run both scripts again.

## 3. Connection string

The connection settings are in `appsettings.json`:

```json
{
  "Server": "(localdb)\\MSSQLLocalDB",
  "Database": "HospitalDB",
  "UseWindowsAuthentication": true,
  "Username": "",
  "Password": "",
  "ConnectTimeoutSeconds": 5
}
```

If you use another SQL Server instance (for example `.\SQLEXPRESS`), change `Server`. If the application cannot connect when it starts, it opens the **Connection Settings** window. There you can test and save a new connection.

## 4. Run

1. Open `HospitalManagementSystem.sln` in Visual Studio 2022.
2. Press **F5**.

Or, from a terminal in the project folder:

```powershell
dotnet run --project HospitalManagementSystem.csproj
```

### Default logins

| Username | Password | Role | Access |
|---|---|---|---|
| admin | admin123 | Admin | Everything |
| reception | reception123 | Receptionist | Patients, patient history, appointments; doctors and departments read-only |
| dr.ahmed | doctor123 | Doctor | Own appointments only (read-only) |

---

## 5. Database design

| Table | Primary key | Foreign keys | Other rules |
|---|---|---|---|
| `Departments` | `DepartmentId` (IDENTITY) | - | `Name` is UNIQUE |
| `Doctors` | `DoctorId` (IDENTITY) | `DepartmentId` → `Departments` | `Email` is UNIQUE when not NULL |
| `Patients` | `PatientId` (IDENTITY) | - | `Gender` CHECK ('Male', 'Female'); (`FullName`, `DateOfBirth`) is UNIQUE |
| `Appointments` | `AppointmentId` (IDENTITY) | `PatientId` → `Patients`, `DoctorId` → `Doctors` | `Status` CHECK ('Scheduled', 'Completed', 'Cancelled'); a doctor cannot have two active appointments at the same date and time (filtered UNIQUE index `UX_Appointments_DoctorSlot`) |
| `Users` | `UserId` (IDENTITY) | `DoctorId` → `Doctors` (nullable) | `Username` is UNIQUE; `Role` CHECK |

Relationships: one department has many doctors. One doctor has many appointments. One patient has many appointments. A user account can be linked to one doctor.

---

## 6. Where each course requirement is implemented

| # | Requirement | Where to find it |
|---|---|---|
| 1 | Database design, PK/FK, sample data | `Database/01_schema.sql`, `Database/02_seed.sql` |
| 2 | Connection string, `SqlConnection`, `using`, open/close, connection errors | `Infrastructure/ConfigService.cs` (builds the connection string), `Data/DbConnectionFactory.cs`, `Program.cs` (`CanConnect`), `Forms/ConnectionSettingsForm.cs` (test connection) |
| 3 | `SqlDataReader` / `ExecuteReader()` | `Search` methods in `Data/*Repository.cs`, `Data/ReportRepository.cs` |
| 3 | `ExecuteScalar()` (COUNT, MIN, MAX, new ID) | `Data/PatientHistoryRepository.cs` (`GetVisitSummary`: COUNT, MIN, MAX), `Data/DoctorTransferRepository.cs` (`CountAppointments`), `Data/AppointmentRepository.cs` (`HasConflict`), all `Add` methods (`OUTPUT INSERTED.Id`) |
| 3 | NULL handling | `IsDBNull` in all repositories; `DBNull.Value` for empty optional fields; MIN/MAX NULL shown as "none" in Patient History; `nullValue` in the data bindings of `Forms/PatientHistoryForm.cs` |
| 4 | Full CRUD with `ExecuteNonQuery()` | Doctors, Departments and Appointments: Add / Edit / Delete (+ Cancel appointment). Patients: Add / Edit. Rows affected are checked in `Data/DoctorTransferRepository.cs` |
| 5 | Parameterized SQL (`@Id`, `@Name`, ...) | Every query in `Data/`. No user input is joined into SQL text. New code uses typed parameters (`SqlDbType`) |
| 6 | Search and filtering | Patients: text + gender. Doctors: text + department. Departments: text. Appointments: text + doctor + department + status + date range. Patient History: text + gender (SQL) and status (in memory). Reports: date range |
| 7 | `SqlDataAdapter`, `Fill()`, `DataSet`, `DataTable`, disconnected data | `Data/PatientHistoryRepository.cs` (`GetHistoryDataSet`: two adapters, two DataTables, one `DataRelation`); used by `Forms/PatientHistoryForm.cs`. Reports are shown through a `DataTable` (`Models/ReportResult.cs` → `ToDataTable`, used in `Forms/ReportsForm.cs`) |
| 8 | Data binding, `BindingSource` | `Forms/PatientHistoryForm.cs`: master/detail `BindingSource`s, labels bound with `DataBindings.Add`, `BindingSource.Filter`, rebinding after each search. Combo boxes bound with `DataSource` / `DisplayMember` / `ValueMember` in the edit forms |
| 9 | `DataGridView` | All list screens: select a row → Edit / Delete |
| 10 | Refresh after changes | Each list screen calls `LoadData()` again after Add, Edit, Delete, Cancel and Transfer |
| 11 | Select → load → edit → update by primary key | Double-click a row or press **Edit**. The edit form loads the values. **Save** runs `UPDATE ... WHERE <Id> = @Id` |
| 12 | Input validation | `Services/Validator.cs`, `Validate` in each `Services/*Service.cs`, `ValidateForm` in each edit form (`ErrorProvider` messages) |
| 13 | Exception handling (`try` / `catch SqlException` / `finally`) | All repositories; `Data/SqlErrorMapper.cs` turns SQL error numbers into clear messages (duplicate key, record in use, connection problems); `Infrastructure/GlobalErrorHandler.cs`; `finally` in `Data/DoctorTransferRepository.cs`, `Forms/ReportsForm.cs`, `Forms/DashboardControl.cs` |
| 14 | Transaction (`BeginTransaction`, `Commit`, `Rollback`) | `Data/DoctorTransferRepository.cs` → **Doctors → Transfer & Remove** (see below) |
| 15 | Reports, statistics, charts | `Forms/DashboardControl.cs` (counts + charts), `Forms/ReportsForm.cs` (6 reports, CSV export, print), `Controls/BarChartControl.cs`, `Controls/PieChartControl.cs` |

### The transaction scenario

**Doctors → select a doctor → Transfer & Remove** (Admin only). Use it when a doctor leaves the hospital:

1. `UPDATE Appointments SET DoctorId = @ToDoctorId WHERE DoctorId = @FromDoctorId`: all of the doctor's appointments move to the receiving doctor.
2. `DELETE FROM Doctors WHERE DoctorId = @DoctorId`: the doctor is removed.

Both commands use the same `SqlConnection` and the same `SqlTransaction`.

- Both steps succeed → `Commit()`.
- Any step fails → `Rollback()`. No appointment is moved and the doctor is not deleted.

Examples of a failure:

- The receiving doctor already has an appointment at the same date and time.
- The doctor still has a user login account. In the sample data, Dr. Ahmed Hassan has the `dr.ahmed` login.

### Patient History screen

**Patient History** (menu) is a read-only screen that shows disconnected data access and data binding:

- One `DataSet` holds a `Patients` DataTable and an `Appointments` DataTable. Both are filled by `SqlDataAdapter.Fill()` and linked by a `DataRelation`.
- Selecting a patient shows only that patient's appointments (master/detail `BindingSource`). The detail labels follow the selected row.
- The visit summary (count, completed, first and last visit) is read with `ExecuteScalar()`.

---

## 7. Project structure

- `Models`: entities, filters, roles, statuses, and report data
- `Data`: ADO.NET repositories (all SQL lives here)
- `Services`: validation and business rules, reports, export, and printing
- `Forms`: Windows Forms screens and dialogs
- `Controls`: custom GDI+ charts and loading indicator
- `Infrastructure`: configuration, logging, theme, session, and shared helpers
- `Database`: SQL scripts to create the database and the sample data

See `TESTING.md` for the step-by-step test checklist.
