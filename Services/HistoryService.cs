using ClinicApp.Bedin.WPF.Data;
using ClinicApp.Bedin.WPF.Models;
using Npgsql;

namespace ClinicApp.Bedin.WPF.Services;

public static class HistoryService
{
    public static List<HistoryItem> GetHistory(int patientId, int? year = null)
    {
        var list = new List<HistoryItem>();
        using var conn = Db.Open();

        string sql = @"
            SELECT a.id,
                   TRIM(CONCAT(d.last_name, ' ', d.first_name, ' ', COALESCE(d.middle_name, ''))) AS doc_name,
                   COALESCE(d.specialty, '') AS specialty,
                   s.name AS service_name,
                   a.total_amount,
                   a.appointment_date,
                   COALESCE(m.diagnosis, 'Осмотр без патологий') AS diag,
                   COALESCE(m.conclusion, 'Жалоб нет. Процедура завершена.') AS concl,
                   COALESCE(m.recommendations, 'Рекомендован плановый повторный осмотр.') AS recom,
                   a.status
            FROM appointments a
            JOIN doctors d ON a.doctor_id = d.id
            JOIN services s ON a.service_id = s.id
            LEFT JOIN medical_records m ON a.id = m.appointment_id
            WHERE a.patient_id = @pid
              AND (@year::int IS NULL OR EXTRACT(YEAR FROM a.appointment_date) = @year)
            ORDER BY a.appointment_date DESC";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("pid", patientId);
        cmd.Parameters.Add(new NpgsqlParameter("year", NpgsqlTypes.NpgsqlDbType.Integer)
        {
            Value = year.HasValue ? year.Value : DBNull.Value
        });

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new HistoryItem
            {
                AppointmentId = reader.GetInt32(0),
                DoctorName = reader.GetString(1),
                DoctorSpecialty = reader.GetString(2),
                ServiceName = reader.GetString(3),
                Price = reader.GetDecimal(4),
                AppointmentDate = reader.GetDateTime(5),
                Diagnosis = reader.GetString(6),
                Conclusion = reader.GetString(7),
                Recommendations = reader.GetString(8),
                Status = reader.GetString(9)
            });
        }
        return list;
    }

    // ИЗЮМИНКА: Фильтр по году — выборка уникальных годов приёмов пациента
    public static List<int> GetYears(int patientId)
    {
        var years = new List<int>();
        using var conn = Db.Open();
        string sql = @"
            SELECT DISTINCT EXTRACT(YEAR FROM appointment_date)::int AS appt_year
            FROM appointments
            WHERE patient_id = @pid
            ORDER BY appt_year DESC";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("pid", patientId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            years.Add(reader.GetInt32(0));
        }
        return years;
    }
}
