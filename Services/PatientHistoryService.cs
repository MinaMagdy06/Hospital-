using System.Data;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services;

/// <summary>Provides read-only patient history data.</summary>
public class PatientHistoryService
{
    private readonly PatientHistoryRepository _repository;
    public PatientHistoryService(PatientHistoryRepository repository) => _repository = repository;
    public DataSet GetHistoryDataSet(string search, string gender) => _repository.GetHistoryDataSet(search, gender);
    public PatientVisitSummary GetVisitSummary(int patientId) => _repository.GetVisitSummary(patientId);
}
