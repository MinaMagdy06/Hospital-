using HospitalManagementSystem.Data;
using HospitalManagementSystem.Exceptions;

namespace HospitalManagementSystem.Services;

/// <summary>Validates and runs the "transfer appointments and remove doctor" transaction.</summary>
public class DoctorTransferService
{
    private readonly DoctorTransferRepository _repository;
    public DoctorTransferService(DoctorTransferRepository repository) => _repository = repository;

    public int CountAppointments(int doctorId) => _repository.CountAppointments(doctorId);

    public int TransferAndDelete(int fromDoctorId, int? toDoctorId)
    {
        var errors = new Dictionary<string, string>();
        if (fromDoctorId <= 0) errors["Doctor"] = "Select the doctor to remove.";
        if (toDoctorId is null or <= 0) errors["TargetDoctor"] = "Select the doctor who will receive the appointments.";
        else if (toDoctorId == fromDoctorId) errors["TargetDoctor"] = "The receiving doctor must be a different doctor.";
        if (errors.Count > 0) throw new ValidationException(errors);
        return _repository.TransferAppointmentsAndDelete(fromDoctorId, toDoctorId.Value);
    }
}
