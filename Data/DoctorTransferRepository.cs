using System.Data;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Infrastructure;

namespace HospitalManagementSystem.Data;

/// <summary>
/// Transaction scenario: a doctor leaves the hospital.
///   Step 1: move all of the doctor's appointments to another doctor (UPDATE).
///   Step 2: delete the doctor (DELETE).
/// Both steps succeed -> Commit.
/// Any step fails      -> Rollback, so no appointment is moved and the doctor is not deleted.
///
/// Rollback happens, for example, when:
///   - the receiving doctor already has an appointment at the same date and time
///     (unique index UX_Appointments_DoctorSlot rejects step 1), or
///   - the doctor still has a user login account (FK_Users_Doctors rejects step 2).
/// </summary>
public class DoctorTransferRepository
{
    /// <summary>ExecuteScalar: number of appointments that belong to a doctor.</summary>
    public int CountAppointments(int doctorId)
    {
        try
        {
            using var connection = DbConnectionFactory.Create();
            using var command = new SqlCommand("SELECT COUNT(*) FROM Appointments WHERE DoctorId = @DoctorId;", connection);
            command.Parameters.Add("@DoctorId", SqlDbType.Int).Value = doctorId;
            connection.Open();
            return (int)command.ExecuteScalar();
        }
        catch (SqlException ex) { throw SqlErrorMapper.Map(ex); }
    }

    /// <summary>Runs the two steps in one transaction. Returns how many appointments were moved.</summary>
    public int TransferAppointmentsAndDelete(int fromDoctorId, int toDoctorId)
    {
        var connection = DbConnectionFactory.Create();
        SqlTransaction transaction = null;
        try
        {
            connection.Open();
            transaction = connection.BeginTransaction();

            // Step 1 - same connection, same transaction.
            using var move = new SqlCommand("UPDATE Appointments SET DoctorId = @ToDoctorId WHERE DoctorId = @FromDoctorId;", connection, transaction);
            move.Parameters.Add("@ToDoctorId", SqlDbType.Int).Value = toDoctorId;
            move.Parameters.Add("@FromDoctorId", SqlDbType.Int).Value = fromDoctorId;
            var movedRows = move.ExecuteNonQuery();

            // Step 2 - same connection, same transaction.
            using var delete = new SqlCommand("DELETE FROM Doctors WHERE DoctorId = @DoctorId;", connection, transaction);
            delete.Parameters.Add("@DoctorId", SqlDbType.Int).Value = fromDoctorId;
            var deletedRows = delete.ExecuteNonQuery();
            if (deletedRows == 0)
                throw new AppException("The doctor was not found. The transaction was rolled back and nothing was changed.");

            transaction.Commit();
            Logger.Info($"Transaction committed: {movedRows} appointment(s) moved from doctor {fromDoctorId} to doctor {toDoctorId}; doctor {fromDoctorId} deleted.");
            return movedRows;
        }
        catch (SqlException ex)
        {
            Rollback(transaction);
            throw MapTransferError(ex);
        }
        catch (AppException)
        {
            Rollback(transaction);
            throw;
        }
        finally
        {
            transaction?.Dispose();
            connection.Close();          // the connection is always closed, also after an error
            connection.Dispose();
        }
    }

    private static void Rollback(SqlTransaction transaction)
    {
        if (transaction == null) return;
        try
        {
            transaction.Rollback();
            Logger.Info("Doctor transfer transaction rolled back.");
        }
        catch (Exception rollbackError)
        {
            Logger.Error("Rolling back the doctor transfer transaction failed.", rollbackError);
        }
    }

    private static AppException MapTransferError(SqlException ex)
    {
        const string rolledBack = " The transaction was rolled back: no appointment was moved and the doctor was not deleted.";
        Logger.Error("Doctor transfer transaction failed.", ex);
        if (ex.Number is 2601 or 2627)
            return new AppException("The receiving doctor already has an appointment at the same date and time." + rolledBack, ex);
        if (ex.Number == 547 && ex.Message.Contains("FK_Users_Doctors"))
            return new AppException("This doctor is still linked to a user login account, so the doctor cannot be deleted." + rolledBack, ex);
        if (ex.Number == 547)
            return new AppException("The receiving doctor no longer exists or a related record blocked the change." + rolledBack, ex);
        return SqlErrorMapper.Map(ex);
    }
}
