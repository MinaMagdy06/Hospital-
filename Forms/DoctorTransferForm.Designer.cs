namespace HospitalManagementSystem.Forms;

partial class DoctorTransferForm
{
    private TableLayoutPanel tlpFields;
    private Label lblDoctor, lblAppointments, lblTargetDoctor, lblInfo;
    private TextBox txtDoctor, txtAppointments;
    private ComboBox cmbTargetDoctor;

    private void InitializeComponent()
    {
        tlpFields = new TableLayoutPanel();
        lblDoctor = new Label();
        lblAppointments = new Label();
        lblTargetDoctor = new Label();
        lblInfo = new Label();
        txtDoctor = new TextBox();
        txtAppointments = new TextBox();
        cmbTargetDoctor = new ComboBox();
        //
        // lblInfo
        //
        lblInfo.Name = "lblInfo";
        lblInfo.Dock = DockStyle.Fill;
        lblInfo.Text = "All appointments of this doctor are moved to the receiving doctor, and then the doctor is deleted. " +
                       "Both steps run in ONE database transaction: if any step fails, everything is rolled back.";
        //
        // lblDoctor
        //
        lblDoctor.Name = "lblDoctor";
        lblDoctor.AutoSize = true;
        lblDoctor.Text = "Doctor to remove";
        //
        // txtDoctor
        //
        txtDoctor.Name = "txtDoctor";
        txtDoctor.Dock = DockStyle.Fill;
        txtDoctor.ReadOnly = true;
        //
        // lblAppointments
        //
        lblAppointments.Name = "lblAppointments";
        lblAppointments.AutoSize = true;
        lblAppointments.Text = "Appointments";
        //
        // txtAppointments
        //
        txtAppointments.Name = "txtAppointments";
        txtAppointments.Dock = DockStyle.Fill;
        txtAppointments.ReadOnly = true;
        //
        // lblTargetDoctor
        //
        lblTargetDoctor.Name = "lblTargetDoctor";
        lblTargetDoctor.AutoSize = true;
        lblTargetDoctor.Text = "Receiving doctor";
        //
        // cmbTargetDoctor
        //
        cmbTargetDoctor.Name = "cmbTargetDoctor";
        cmbTargetDoctor.Dock = DockStyle.Fill;
        cmbTargetDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        //
        // tlpFields
        //
        tlpFields.Name = "tlpFields";
        tlpFields.Dock = DockStyle.Top;
        tlpFields.Height = 190;
        tlpFields.ColumnCount = 2;
        tlpFields.RowCount = 4;
        tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        tlpFields.Controls.Add(lblInfo, 0, 0);
        tlpFields.SetColumnSpan(lblInfo, 2);
        tlpFields.Controls.Add(lblDoctor, 0, 1);
        tlpFields.Controls.Add(txtDoctor, 1, 1);
        tlpFields.Controls.Add(lblAppointments, 0, 2);
        tlpFields.Controls.Add(txtAppointments, 1, 2);
        tlpFields.Controls.Add(lblTargetDoctor, 0, 3);
        tlpFields.Controls.Add(cmbTargetDoctor, 1, 3);
        //
        // DoctorTransferForm
        //
        Text = "Transfer Appointments and Remove Doctor";
        ClientSize = new Size(560, 300);
        FieldsPanel.Controls.Add(tlpFields);
    }
}
