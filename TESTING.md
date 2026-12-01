# Test Checklist

Run these tests before submission. Start from fresh sample data: drop `HospitalDB`, then run `Database/01_schema.sql` and `Database/02_seed.sql`. Log in as **admin / admin123** unless a step says otherwise.

Tick each box when the result is correct.

## A. Database and connection

- [ ] **A1. Database created.** Both scripts run without errors. `SELECT COUNT(*) FROM Patients;` returns 10.
- [ ] **A2. Application connects.** The login window opens and `admin` can log in.
- [ ] **A3. Connection error is handled.** Open **Connection Settings** and enter the server `wrong-server`. Press **Test Connection**. A clear error message appears and the application does not crash. Put the correct server back.

## B. Read and display

- [ ] **B1.** The Dashboard shows the counts (patients 10, doctors 6, departments 5), the upcoming appointments and the charts.
- [ ] **B2.** Patients, Doctors, Departments and Appointments each show their records in the grid.

## C. CRUD and refresh (Doctors, Departments, Appointments; Patients: Add and Edit)

- [ ] **C1. Insert.** Add a department `Neurology`. It appears in the grid straight away.
- [ ] **C2. Update.** Select `Neurology`, press **Edit**, change the description and press **Save**. The grid shows the new value.
- [ ] **C3. Delete.** Select `Neurology` and press **Delete**, then **Yes**. It disappears from the grid.
- [ ] **C4.** Repeat C1–C3 for a doctor and for an appointment.
- [ ] **C4a.** Add two new doctors and leave **Email empty** for both. Both are saved (no "already exists" error).
- [ ] **C4b.** Appointments → edit the past appointment **"Fever in child"** (Dr. Mona Samir) → set Status to `Completed` → Save. It is saved. Changing the date of an appointment to a past date is still rejected.
- [ ] **C5.** Add a patient, then edit the patient. The grid refreshes after each step.
- [ ] **C6. Persistence.** Close the application and open it again. The changes are still there.

## D. Search and filtering

- [ ] **D1.** Patients: type `Sara` and press **Search** → 1 patient. Set Gender to `Female` → only female patients.
- [ ] **D2.** Doctors: set Department to `Cardiology` → 2 doctors.
- [ ] **D3.** Appointments: set Status to `Completed` → only completed appointments. Try the date range and the doctor filter too.
- [ ] **D4.** Search for `' OR 1=1 --`. No extra records appear and there is no error, because the search uses parameters.

## E. Input validation

- [ ] **E1.** Add a doctor with an empty name → a red error icon and message appear. Nothing is saved.
- [ ] **E2.** Phone `abc` → "Enter a valid phone number."
- [ ] **E3.** Email `test@` → "Enter a valid email address."
- [ ] **E4.** New appointment with no reason → "Reason is required".
- [ ] **E5.** Patient date of birth in the future → "Enter a valid date of birth."

## F. Database exception handling

- [ ] **F1. Duplicate key.** Add a department called `Cardiology` (it already exists) → a "record already exists" message. No crash.
- [ ] **F2. Constraint (record in use).** Delete the department `Cardiology` → a message says it has doctors and cannot be deleted.
- [ ] **F3. Slot conflict.** Book a second appointment for **Dr. Ahmed Hassan** tomorrow at **09:00** → a conflict message.

## G. Patient History (DataSet, SqlDataAdapter, BindingSource)

Log in as **admin** or **reception**.

- [ ] **G1.** Open **Patient History**. The left grid shows all patients. The status line says `10 patients and 14 appointments loaded`.
- [ ] **G2.** Click **Mohamed Ali**. The labels show his name, date of birth, phone and email. The right grid shows only his 2 appointments.
- [ ] **G3.** Click **Youssef Tarek**. The Email label shows `(no email)`, which is how a NULL value is shown.
- [ ] **G4.** The "Visits" line shows the count, completed count, first and last visit. Add a new patient on the Patients screen and select them in Patient History. It shows `0 appointments ... first: none | last: none` (MIN/MAX returned NULL).
- [ ] **G5.** Set "Show appointments" to `Completed`. Only completed appointments of the selected patient remain.
- [ ] **G6.** Search `Sara` → 1 patient. Search `0112233440` → all patients (match by phone). Gender `Male` → only male patients.

## H. Transaction (Doctors → Transfer & Remove)

- [ ] **H1. Commit.** Select **Dr. Salma Youssef** → **Transfer & Remove**. The window shows `Appointments: 2`. Choose **Dr. Ahmed Hassan** and press **Transfer**.
  The message reads: "Transaction committed: 2 appointment(s) moved and Dr. Salma Youssef was removed."
  Dr. Salma disappears from the Doctors grid. On the Appointments screen, her 2 appointments now belong to Dr. Ahmed Hassan.

- [ ] **H2. Rollback (step 1 succeeds, step 2 fails).** Select **Dr. Ahmed Hassan** → **Transfer & Remove** → choose **Dr. Omar Khaled** → **Transfer**.
  Step 1 (moving the appointments) succeeds. Step 2 (deleting the doctor) fails, because Dr. Ahmed is linked to the `dr.ahmed` login.
  The message says the transaction was rolled back.
  Check: Dr. Ahmed is still in the Doctors grid, and on the Appointments screen (filter doctor = Dr. Ahmed Hassan) all his appointments are still his.

- [ ] **H3. Rollback (step 1 fails).** First add an appointment for **Dr. Omar Khaled** tomorrow at **09:00** (Dr. Ahmed already has that slot).
  Then select **Dr. Omar Khaled** → **Transfer & Remove** → choose **Dr. Ahmed Hassan** → **Transfer**.
  The message says the receiving doctor already has an appointment at that time and the transaction was rolled back.
  Dr. Omar and all his appointments are unchanged.

- [ ] **H4. Validation.** Open **Transfer & Remove** and press **Transfer** without choosing a receiving doctor → "Select the doctor who will receive the appointments."

You can confirm the results in SSMS:

```sql
SELECT d.FullName, COUNT(a.AppointmentId) AS Appointments
FROM Doctors d LEFT JOIN Appointments a ON a.DoctorId = d.DoctorId
GROUP BY d.FullName ORDER BY d.FullName;
```

## I. Reports and charts

- [ ] **I1.** The Dashboard charts match the data (for example, appointments per department).
- [ ] **I2.** **Reports** → each of the 6 report types shows data with named columns (for example Doctor Workload: Doctor, Department, Total, Scheduled, Completed, Cancelled). A date range changes the results. CSV export and print preview work.
- [ ] **I3.** After H1, the Dashboard and the "Doctor Workload" report show the new numbers.

## J. Roles

- [ ] **J1.** Log in as **reception**. Doctors and Departments are read-only. Patient History is visible. Reports is hidden.
- [ ] **J2.** Log in as **dr.ahmed**. Only Dashboard and Appointments (read-only, own appointments only) are visible.
