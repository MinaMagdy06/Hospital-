namespace HospitalManagementSystem.Forms;

partial class PatientHistoryForm
{
    private System.ComponentModel.IContainer components;
    private TableLayoutPanel top, tlpDetails;
    private FlowLayoutPanel bottom, pnlAppointmentFilter;
    private SplitContainer split;
    private TextBox txtSearch;
    private ComboBox cmbGender, cmbStatus;
    private Button btnSearch, btnClear;
    private DataGridView dgvPatients, dgvAppointments;
    private BindingSource bsPatients, bsAppointments;
    private Label lblStatus, lblDetailsTitle, lblStatusFilter;
    private Label lblNameCaption, lblPhoneCaption, lblEmailCaption, lblAddressCaption, lblDobCaption, lblSummaryCaption;
    private Label lblName, lblPhone, lblEmail, lblAddress, lblDob, lblSummary;

    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        top = new TableLayoutPanel();
        tlpDetails = new TableLayoutPanel();
        bottom = new FlowLayoutPanel();
        pnlAppointmentFilter = new FlowLayoutPanel();
        split = new SplitContainer();
        txtSearch = new TextBox();
        cmbGender = new ComboBox();
        cmbStatus = new ComboBox();
        btnSearch = new Button();
        btnClear = new Button();
        dgvPatients = new DataGridView();
        dgvAppointments = new DataGridView();
        bsPatients = new BindingSource(components);
        bsAppointments = new BindingSource(components);
        lblStatus = new Label();
        lblDetailsTitle = new Label();
        lblStatusFilter = new Label();
        lblNameCaption = new Label();
        lblPhoneCaption = new Label();
        lblEmailCaption = new Label();
        lblAddressCaption = new Label();
        lblDobCaption = new Label();
        lblSummaryCaption = new Label();
        lblName = new Label();
        lblPhone = new Label();
        lblEmail = new Label();
        lblAddress = new Label();
        lblDob = new Label();
        lblSummary = new Label();
        ((System.ComponentModel.ISupportInitialize)split).BeginInit();
        split.Panel1.SuspendLayout();
        split.Panel2.SuspendLayout();
        split.SuspendLayout();
        //
        // txtSearch
        //
        txtSearch.Name = "txtSearch";
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.PlaceholderText = "Search patient by name, phone or ID";
        //
        // cmbGender
        //
        cmbGender.Name = "cmbGender";
        cmbGender.Dock = DockStyle.Fill;
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGender.Items.AddRange(new object[] { "All", "Male", "Female" });
        //
        // btnSearch
        //
        btnSearch.Name = "btnSearch";
        btnSearch.Text = "Search";
        btnSearch.Click += btnSearch_Click;
        //
        // btnClear
        //
        btnClear.Name = "btnClear";
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;
        //
        // top
        //
        top.Name = "top";
        top.Dock = DockStyle.Top;
        top.Height = 45;
        top.ColumnCount = 4;
        top.RowCount = 1;
        top.Padding = new Padding(8);
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.Controls.Add(txtSearch, 0, 0);
        top.Controls.Add(cmbGender, 1, 0);
        top.Controls.Add(btnSearch, 2, 0);
        top.Controls.Add(btnClear, 3, 0);
        //
        // dgvPatients
        //
        dgvPatients.Name = "dgvPatients";
        dgvPatients.Dock = DockStyle.Fill;
        //
        // detail labels (bound to bsPatients in code)
        //
        lblDetailsTitle.Name = "lblDetailsTitle";
        lblDetailsTitle.Text = "Selected patient";
        lblDetailsTitle.AutoSize = true;
        lblDetailsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblNameCaption.Name = "lblNameCaption"; lblNameCaption.Text = "Name:"; lblNameCaption.AutoSize = true;
        lblDobCaption.Name = "lblDobCaption"; lblDobCaption.Text = "Date of birth:"; lblDobCaption.AutoSize = true;
        lblPhoneCaption.Name = "lblPhoneCaption"; lblPhoneCaption.Text = "Phone:"; lblPhoneCaption.AutoSize = true;
        lblEmailCaption.Name = "lblEmailCaption"; lblEmailCaption.Text = "Email:"; lblEmailCaption.AutoSize = true;
        lblAddressCaption.Name = "lblAddressCaption"; lblAddressCaption.Text = "Address:"; lblAddressCaption.AutoSize = true;
        lblSummaryCaption.Name = "lblSummaryCaption"; lblSummaryCaption.Text = "Visits:"; lblSummaryCaption.AutoSize = true;
        lblName.Name = "lblName"; lblName.AutoSize = true;
        lblDob.Name = "lblDob"; lblDob.AutoSize = true;
        lblPhone.Name = "lblPhone"; lblPhone.AutoSize = true;
        lblEmail.Name = "lblEmail"; lblEmail.AutoSize = true;
        lblAddress.Name = "lblAddress"; lblAddress.AutoSize = true;
        lblSummary.Name = "lblSummary"; lblSummary.AutoSize = true;
        //
        // tlpDetails
        //
        tlpDetails.Name = "tlpDetails";
        tlpDetails.Dock = DockStyle.Top;
        tlpDetails.Height = 175;
        tlpDetails.ColumnCount = 2;
        tlpDetails.RowCount = 7;
        tlpDetails.Padding = new Padding(8, 4, 8, 4);
        tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpDetails.Controls.Add(lblDetailsTitle, 0, 0);
        tlpDetails.SetColumnSpan(lblDetailsTitle, 2);
        tlpDetails.Controls.Add(lblNameCaption, 0, 1);
        tlpDetails.Controls.Add(lblName, 1, 1);
        tlpDetails.Controls.Add(lblDobCaption, 0, 2);
        tlpDetails.Controls.Add(lblDob, 1, 2);
        tlpDetails.Controls.Add(lblPhoneCaption, 0, 3);
        tlpDetails.Controls.Add(lblPhone, 1, 3);
        tlpDetails.Controls.Add(lblEmailCaption, 0, 4);
        tlpDetails.Controls.Add(lblEmail, 1, 4);
        tlpDetails.Controls.Add(lblAddressCaption, 0, 5);
        tlpDetails.Controls.Add(lblAddress, 1, 5);
        tlpDetails.Controls.Add(lblSummaryCaption, 0, 6);
        tlpDetails.Controls.Add(lblSummary, 1, 6);
        //
        // appointment status filter
        //
        lblStatusFilter.Name = "lblStatusFilter";
        lblStatusFilter.Text = "Show appointments:";
        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Padding = new Padding(0, 6, 0, 0);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Width = 160;
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Items.AddRange(new object[] { "All statuses", "Scheduled", "Completed", "Cancelled" });
        cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
        pnlAppointmentFilter.Name = "pnlAppointmentFilter";
        pnlAppointmentFilter.Dock = DockStyle.Top;
        pnlAppointmentFilter.Height = 36;
        pnlAppointmentFilter.Padding = new Padding(8, 4, 8, 0);
        pnlAppointmentFilter.Controls.Add(lblStatusFilter);
        pnlAppointmentFilter.Controls.Add(cmbStatus);
        //
        // dgvAppointments
        //
        dgvAppointments.Name = "dgvAppointments";
        dgvAppointments.Dock = DockStyle.Fill;
        //
        // split
        //
        split.Name = "split";
        split.Dock = DockStyle.Fill;
        split.SplitterDistance = 420;
        split.Panel1.Controls.Add(dgvPatients);
        split.Panel2.Controls.Add(dgvAppointments);
        split.Panel2.Controls.Add(pnlAppointmentFilter);
        split.Panel2.Controls.Add(tlpDetails);
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.AutoSize = true;
        //
        // bottom
        //
        bottom.Name = "bottom";
        bottom.Dock = DockStyle.Bottom;
        bottom.Height = 35;
        bottom.Padding = new Padding(8);
        bottom.Controls.Add(lblStatus);
        //
        // PatientHistoryForm
        //
        Controls.Add(split);
        Controls.Add(top);
        Controls.Add(bottom);
        Dock = DockStyle.Fill;
        Text = "Patient History";
        split.Panel1.ResumeLayout(false);
        split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)split).EndInit();
        split.ResumeLayout(false);
    }
}
