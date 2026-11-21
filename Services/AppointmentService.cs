using ClinicApp.Bedin.WPF.Data;
using Npgsql;

namespace ClinicApp.Bedin.WPF.Services;

public static class AppointmentService
{
    public static int CreatePaidAppointment(int patientId, int doctorId, int serviceId, decimal price, DateTime appointmentDate)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            // 1. Создание записи на приём
            string sqlAppointment = @"
                INSERT INTO appointments
                    (patient_id, doctor_id, service_id, appointment_date, status, total_amount, is_paid)
                VALUES
                    (@pid, @did, @sid, @date, 'paid', @price, true)
                RETURNING id";

            using var cmdApp = new NpgsqlCommand(sqlAppointment, conn, tx);
            cmdApp.Parameters.AddWithValue("pid", patientId);
            cmdApp.Parameters.AddWithValue("did", doctorId);
            cmdApp.Parameters.AddWithValue("sid", serviceId);
            cmdApp.Parameters.AddWithValue("date", appointmentDate);
            cmdApp.Parameters.AddWithValue("price", price);
            int appointmentId = (int)cmdApp.ExecuteScalar()!;

            // 2. Создание платежа со статусом success
            string sqlPayment = @"
                INSERT INTO payments (appointment_id, amount, status, transaction_id)
                VALUES (@aid, @price, 'success', @trx)";

            string transactionId = $"TRX-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            using var cmdPay = new NpgsqlCommand(sqlPayment, conn, tx);
            cmdPay.Parameters.AddWithValue("aid", appointmentId);
            cmdPay.Parameters.AddWithValue("price", price);
            cmdPay.Parameters.AddWithValue("trx", transactionId);
            cmdPay.ExecuteNonQuery();

            // 3. Создание медицинской карты с заключением врача
            string sqlRecord = @"
                INSERT INTO medical_records
                    (appointment_id, diagnosis, conclusion, recommendations)
                VALUES
                    (@aid, 'Консультация завершена. Здоров.', 'Осмотр проведен в полном объеме. Патологий не выявлено.', 'Соблюдать режим сна, водный баланс. Повторный осмотр через 1 год.')";

            using var cmdRec = new NpgsqlCommand(sqlRecord, conn, tx);
            cmdRec.Parameters.AddWithValue("aid", appointmentId);
            cmdRec.ExecuteNonQuery();

            tx.Commit();
            return appointmentId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
