using ClinicApp.Bedin.WPF.Data;
using ClinicApp.Bedin.WPF.Models;
using Npgsql;

namespace ClinicApp.Bedin.WPF.Services;

public static class DoctorService
{
    private static Doctor ReadOne(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        FullName = r.GetString(1),
        Specialty = r.IsDBNull(2) ? "" : r.GetString(2),
        Experience = r.IsDBNull(3) ? 0 : r.GetInt32(3),
        Qualification = r.IsDBNull(4) ? "" : r.GetString(4),
        PhotoPath = r.IsDBNull(5) ? "" : r.GetString(5)
    };

    private static (string Last, string First, string Middle) SplitName(string fullName)
    {
        var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string last = parts.Length > 0 ? parts[0] : "";
        string first = parts.Length > 1 ? parts[1] : "";
        string mid = parts.Length > 2 ? string.Join(" ", parts.Skip(2)) : "";
        return (last, first, mid);
    }

    public static List<Doctor> GetAll()
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, TRIM(CONCAT(last_name, ' ', first_name, ' ', COALESCE(middle_name, ''))), " +
            "specialty, COALESCE(experience_years, 0), qualification, photo_path FROM doctors ORDER BY id", conn);
        using var r = cmd.ExecuteReader();
        var list = new List<Doctor>();
        while (r.Read()) list.Add(ReadOne(r));
        return list;
    }

    public static Doctor? GetById(int id)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, TRIM(CONCAT(last_name, ' ', first_name, ' ', COALESCE(middle_name, ''))), " +
            "specialty, COALESCE(experience_years, 0), qualification, photo_path FROM doctors WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadOne(r) : null;
    }

    public static Doctor? GetDoctorByServiceId(int serviceId)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            @"SELECT d.id, TRIM(CONCAT(d.last_name, ' ', d.first_name, ' ', COALESCE(d.middle_name, ''))),
                     d.specialty, COALESCE(d.experience_years, 0), d.qualification, d.photo_path
              FROM doctors d
              JOIN doctor_services ds ON d.id = ds.doctor_id
              WHERE ds.service_id = @sid
              LIMIT 1", conn);
        cmd.Parameters.AddWithValue("sid", serviceId);
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadOne(r) : null;
    }

    public static void Insert(string fullName, string specialty, int experience, string qualification, string photo)
    {
        var (last, first, mid) = SplitName(fullName);
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "INSERT INTO doctors (last_name, first_name, middle_name, specialty, experience_years, qualification, photo_path) " +
            "VALUES (@ln, @fn, @mn, @sp, @ex, @q, @ph)", conn);
        cmd.Parameters.AddWithValue("ln", last);
        cmd.Parameters.AddWithValue("fn", first);
        cmd.Parameters.AddWithValue("mn", string.IsNullOrEmpty(mid) ? (object)DBNull.Value : mid);
        cmd.Parameters.AddWithValue("sp", specialty);
        cmd.Parameters.AddWithValue("ex", experience);
        cmd.Parameters.AddWithValue("q", qualification);
        cmd.Parameters.AddWithValue("ph", photo);
        cmd.ExecuteNonQuery();
    }

    public static void Update(int id, string fullName, string specialty, int experience, string qualification, string photo)
    {
        var (last, first, mid) = SplitName(fullName);
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "UPDATE doctors SET last_name = @ln, first_name = @fn, middle_name = @mn, " +
            "specialty = @sp, experience_years = @ex, qualification = @q, photo_path = @ph WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("ln", last);
        cmd.Parameters.AddWithValue("fn", first);
        cmd.Parameters.AddWithValue("mn", string.IsNullOrEmpty(mid) ? (object)DBNull.Value : mid);
        cmd.Parameters.AddWithValue("sp", specialty);
        cmd.Parameters.AddWithValue("ex", experience);
        cmd.Parameters.AddWithValue("q", qualification);
        cmd.Parameters.AddWithValue("ph", photo);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM doctors WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }
}
