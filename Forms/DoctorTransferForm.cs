using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Forms;

/// <summary>Asks for the receiving doctor and runs the transfer-and-remove transaction.</summary>
public partial class DoctorTransferForm : BaseEditForm
{
    private readonly DoctorTransferService _service;
    private readonly Doctor _doctor;

    /// <summary>Number of appointments moved by the committed transaction.</summary>
    public int MovedAppointments { get; private set; }

    public DoctorTransferForm(DoctorTransferService service, Doctor doctor, IEnumerable<Doctor> allDoctors)
    {
        _service = service;
        _doctor = doctor;
        InitializeComponent();
        BtnSave.Text = "Transfer";
        txtDoctor.Text = $"{doctor.FullName} ({doctor.DepartmentName})";
        txtAppointments.Text = service.CountAppointments(doctor.Id).ToString();   // ExecuteScalar
        cmbTargetDoctor.DataSource = allDoctors.Where(x => x.Id != doctor.Id).ToList();
        cmbTargetDoctor.DisplayMember = "FullName";
        cmbTargetDoctor.ValueMember = "Id";
        cmbTargetDoctor.SelectedIndex = -1;
    }

    protected override bool ValidateForm()
    {
        if (cmbTargetDoctor.SelectedValue == null)
        {
            Errors.SetError(cmbTargetDoctor, "Select the doctor who will receive the appointments.");
            return false;
        }
        return true;
    }

    protected override void SaveEntity()
    {
        MovedAppointments = _service.TransferAndDelete(_doctor.Id, cmbTargetDoctor.SelectedValue as int?);
    }
}
