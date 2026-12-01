namespace HospitalManagementSystem.Models;

/// <summary>Single-value results for one patient, each read with ExecuteScalar().</summary>
public class PatientVisitSummary
{
    public int TotalAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public DateTime? FirstVisit { get; set; }   // NULL in the database when the patient has no appointments
    public DateTime? LastVisit { get; set; }
}
