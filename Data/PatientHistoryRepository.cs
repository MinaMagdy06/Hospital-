using System.Data;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data;

/// <summary>
/// Read-only data for the Patient History screen.
///
/// Disconnected data access: two SqlDataAdapters Fill() two DataTables inside one DataSet,
/// and a DataRelation links them (one patient → many appointments). After Fill() the
/// connection is closed and the form works only with the in-memory copy.
///
/// Connected data access: ExecuteScalar() reads single values (COUNT, MIN, MAX).
/// </summary>
public class PatientHistoryRepository
{
    public const string PatientsTable = "Patients";
    public const string AppointmentsTable = "Appointments";
    public const string PatientAppointmentsRelation = "PatientAppointments";

    private const string PatientFilter = """
        (@Search IS NULL OR p.FullName LIKE @LikeSearch OR p.Phone LIKE @LikeSearch OR CONVERT(varchar(20), p.PatientId) = @Search)
        AND (@Gender IS NULL OR p.Gender = @Gender)
        """;

    public DataSet GetHistoryDataSet(string search, string gender)
    {
        var patientsSql = $"""
            SELECT p.PatientId, p.FullName, p.DateOfBirth, p.Gender, p.Phone, p.Email, p.Address
            FROM Patients p
            WHERE {PatientFilter}
            ORDER BY p.FullName;
            """;
        var appointmentsSql = $"""
            SELECT a.AppointmentId, a.PatientId, a.AppointmentDate, CONVERT(varchar(5), a.AppointmentTime, 108) AS AppointmentTime,
                   doc.FullName AS Doctor, d.Name AS Department, a.Reason, a.Status
            FROM Appointments a
            JOIN Patients p ON p.PatientId = a.PatientId
            JOIN Doctors doc ON doc.DoctorId = a.DoctorId
            JOIN Departments d ON d.DepartmentId = doc.DepartmentId
            WHERE {PatientFilter}
            ORDER BY a.AppointmentDate DESC, a.AppointmentTime DESC;
            """;
        try
        {
            using var connection = DbConnectionFactory.Create();
            using var patientsCommand = new SqlCommand(patientsSql, connection);
            using var appointmentsCommand = new SqlCommand(appointmentsSql, connection);
            AddFilterParameters(patientsCommand, search, gender);
            AddFilterParameters(appointmentsCommand, search, gender);

            using var patientsAdapter = new SqlDataAdapter(patientsCommand);
            using var appointmentsAdapter = new SqlDataAdapter(appointmentsCommand);

            var dataSet = new DataSet("PatientHistory");
            connection.Open();                                   // one open connection for both Fill() calls
            patientsAdapter.Fill(dataSet, PatientsTable);
            appointmentsAdapter.Fill(dataSet, AppointmentsTable);
            connection.Close();                                  // from here on the data is used disconnected

            var patients = dataSet.Tables[PatientsTable];
            var appointments = dataSet.Tables[AppointmentsTable];
            patients.PrimaryKey = new[] { patients.Columns["PatientId"] };
            appointments.PrimaryKey = new[] { appointments.Columns["AppointmentId"] };
            // createConstraints: false → the relation is used for navigation only. If another user adds a
            // patient between the two Fill() calls, an unmatched appointment row cannot break the load.
            dataSet.Relations.Add(PatientAppointmentsRelation, patients.Columns["PatientId"], appointments.Columns["PatientId"], false);
            return dataSet;
        }
        catch (SqlException ex) { throw SqlErrorMapper.Map(ex); }
    }

    /// <summary>Reads four single values with ExecuteScalar(). MIN/MAX return DBNull when there are no appointments.</summary>
    public PatientVisitSummary GetVisitSummary(int patientId)
    {
        try
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            return new PatientVisitSummary
            {
                TotalAppointments = (int)Scalar(connection, "SELECT COUNT(*) FROM Appointments WHERE PatientId = @PatientId;", patientId),
                CompletedAppointments = (int)Scalar(connection, "SELECT COUNT(*) FROM Appointments WHERE PatientId = @PatientId AND Status = 'Completed';", patientId),
                FirstVisit = ToNullableDate(Scalar(connection, "SELECT MIN(AppointmentDate) FROM Appointments WHERE PatientId = @PatientId;", patientId)),
                LastVisit = ToNullableDate(Scalar(connection, "SELECT MAX(AppointmentDate) FROM Appointments WHERE PatientId = @PatientId;", patientId))
            };
        }
        catch (SqlException ex) { throw SqlErrorMapper.Map(ex); }
    }

    private static object Scalar(SqlConnection connection, string sql, int patientId)
    {
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
        return command.ExecuteScalar();
    }

    private static DateTime? ToNullableDate(object value) =>
        value == null || value == DBNull.Value ? null : (DateTime)value;

    private static void AddFilterParameters(SqlCommand command, string search, string gender)
    {
        var text = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = (object)text ?? DBNull.Value;
        command.Parameters.Add("@LikeSearch", SqlDbType.NVarChar, 102).Value = $"%{text}%";
        command.Parameters.Add("@Gender", SqlDbType.NVarChar, 10).Value = string.IsNullOrWhiteSpace(gender) ? DBNull.Value : gender;
    }
}
