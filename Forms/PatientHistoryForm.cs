using System.Data;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Infrastructure;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Forms;

/// <summary>
/// Read-only Patient History screen.
/// - Search / gender filter: parameterized SQL, the DataSet is re-filled from the database.
/// - DataSet with two DataTables and a DataRelation, filled by SqlDataAdapter (disconnected).
/// - Master/detail data binding: bsPatients → patients grid and detail labels;
///   bsAppointments follows the DataRelation, so it shows only the selected patient's appointments.
/// - Status filter: BindingSource.Filter on the in-memory appointments.
/// - Visit summary: ExecuteScalar() results (COUNT / MIN / MAX) with NULL handling.
/// </summary>
public partial class PatientHistoryForm : Form
{
    private readonly PatientHistoryService _service = new(new PatientHistoryRepository());
    private DataSet _data;

    public PatientHistoryForm()
    {
        InitializeComponent();
        ApplyRuntimeSettings();
        LoadData();
    }

    /// <summary>Theme styling, initial selection and binding setup that the designer cannot express.</summary>
    private void ApplyRuntimeSettings()
    {
        Theme.ApplyGridStyle(dgvPatients);
        Theme.ApplyGridStyle(dgvAppointments);
        cmbGender.SelectedIndex = 0;
        cmbStatus.SelectedIndex = 0;
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) LoadData(); };
        cmbGender.SelectedIndexChanged += (_, _) => { if (IsHandleCreated) LoadData(); };
        bsPatients.CurrentChanged += (_, _) => ShowVisitSummary();
        dgvPatients.DataBindingComplete += (_, _) => HideColumns();
        dgvAppointments.DataBindingComplete += (_, _) => HideColumns();
    }

    private void LoadData()
    {
        try
        {
            var gender = cmbGender.SelectedIndex <= 0 ? null : cmbGender.SelectedItem.ToString();
            _data = _service.GetHistoryDataSet(txtSearch.Text, gender);

            // Rebind: master BindingSource → Patients table, detail BindingSource → the relation.
            bsPatients.DataSource = _data;
            bsPatients.DataMember = PatientHistoryRepository.PatientsTable;
            bsAppointments.DataSource = bsPatients;
            bsAppointments.DataMember = PatientHistoryRepository.PatientAppointmentsRelation;
            ApplyStatusFilter();
            BindDetailLabels();

            dgvPatients.DataSource = bsPatients;
            dgvAppointments.DataSource = bsAppointments;
            HideColumns();

            var patients = _data.Tables[PatientHistoryRepository.PatientsTable].Rows.Count;
            var appointments = _data.Tables[PatientHistoryRepository.AppointmentsTable].Rows.Count;
            lblStatus.Text = $"{patients} patients and {appointments} appointments loaded from the database";
            ShowVisitSummary();
        }
        catch (AppException ex) { MessageService.ShowError(ex.UserMessage); }
    }

    /// <summary>
    /// Binds the detail labels to the BindingSource. They follow the selected row automatically.
    /// Done once, only after bsPatients has a data source, because WinForms checks the
    /// column names (FullName, Phone, ...) as soon as a binding is added.
    /// </summary>
    private void BindDetailLabels()
    {
        if (lblName.DataBindings.Count > 0) return;
        lblName.DataBindings.Add("Text", bsPatients, "FullName", true, DataSourceUpdateMode.Never, "-");
        lblDob.DataBindings.Add("Text", bsPatients, "DateOfBirth", true, DataSourceUpdateMode.Never, "-", "yyyy-MM-dd");
        lblPhone.DataBindings.Add("Text", bsPatients, "Phone", true, DataSourceUpdateMode.Never, "-");
        lblEmail.DataBindings.Add("Text", bsPatients, "Email", true, DataSourceUpdateMode.Never, "(no email)");       // NULL → text
        lblAddress.DataBindings.Add("Text", bsPatients, "Address", true, DataSourceUpdateMode.Never, "(no address)");
    }

    private void HideColumns()
    {
        foreach (var name in new[] { "Address", "Email" })
            if (dgvPatients.Columns.Contains(name)) dgvPatients.Columns[name].Visible = false;
        foreach (var name in new[] { "AppointmentId", "PatientId" })
            if (dgvAppointments.Columns.Contains(name)) dgvAppointments.Columns[name].Visible = false;
        if (dgvPatients.Columns.Contains("DateOfBirth")) dgvPatients.Columns["DateOfBirth"].DefaultCellStyle.Format = "yyyy-MM-dd";
        if (dgvAppointments.Columns.Contains("AppointmentDate")) dgvAppointments.Columns["AppointmentDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
    }

    /// <summary>In-memory filter on the disconnected appointments (values come from a fixed list, not typed text).</summary>
    private void ApplyStatusFilter()
    {
        bsAppointments.Filter = cmbStatus.SelectedIndex <= 0 ? null : $"Status = '{cmbStatus.SelectedItem}'";
    }

    private void ShowVisitSummary()
    {
        if (bsPatients.Current is not DataRowView row)
        {
            lblSummary.Text = "-";
            return;
        }
        try
        {
            var summary = _service.GetVisitSummary((int)row["PatientId"]);
            var first = summary.FirstVisit?.ToString("yyyy-MM-dd") ?? "none";
            var last = summary.LastVisit?.ToString("yyyy-MM-dd") ?? "none";
            lblSummary.Text = $"{summary.TotalAppointments} appointments ({summary.CompletedAppointments} completed)   |   first: {first}   |   last: {last}";
        }
        catch (AppException ex) { lblSummary.Text = ex.UserMessage; }
    }

    private void btnSearch_Click(object sender, EventArgs e) => LoadData();

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbStatus.SelectedIndex = 0;
        if (cmbGender.SelectedIndex != 0) cmbGender.SelectedIndex = 0;   // triggers LoadData
        else LoadData();
    }

    private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e) => ApplyStatusFilter();
}
