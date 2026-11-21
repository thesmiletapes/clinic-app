using ClinicApp.Bedin.WPF.Data;
using ClinicApp.Bedin.WPF.Models;
using Npgsql;

namespace ClinicApp.Bedin.WPF.Services;

public static class ServiceService
{
    private static Service ReadOne(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Description = r.IsDBNull(2) ? "" : r.GetString(2),
        Price = r.GetDecimal(3),
        PhotoPath = r.IsDBNull(4) ? "" : r.GetString(4),
        DurationMinutes = r.IsDBNull(5) ? 0 : r.GetInt32(5)
    };

    public static List<Service> GetAll()
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, name, description, price, photo_path, duration_min FROM services ORDER BY id", conn);
        using var r = cmd.ExecuteReader();
        var list = new List<Service>();
        while (r.Read()) list.Add(ReadOne(r));
        return list;
    }

    public static List<Service> GetByDoctorId(int doctorId)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            @"SELECT s.id, s.name, s.description, s.price, s.photo_path, s.duration_min
              FROM services s
              JOIN doctor_services ds ON s.id = ds.service_id
              WHERE ds.doctor_id = @did
              ORDER BY s.id", conn);
        cmd.Parameters.AddWithValue("did", doctorId);
        using var r = cmd.ExecuteReader();
        var list = new List<Service>();
        while (r.Read()) list.Add(ReadOne(r));
        return list.Count > 0 ? list : GetAll();
    }

    public static Service? GetById(int id)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "SELECT id, name, description, price, photo_path, duration_min FROM services WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadOne(r) : null;
    }

    public static void Insert(string name, string desc, decimal price, string photo, int duration)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "INSERT INTO services (name, description, price, photo_path, duration_min) VALUES (@n,@d,@p,@ph,@dur)", conn);
        cmd.Parameters.AddWithValue("n", name);
        cmd.Parameters.AddWithValue("d", desc);
        cmd.Parameters.AddWithValue("p", price);
        cmd.Parameters.AddWithValue("ph", photo);
        cmd.Parameters.AddWithValue("dur", duration);
        cmd.ExecuteNonQuery();
    }

    public static void Update(int id, string name, string desc, decimal price, string photo, int duration)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "UPDATE services SET name=@n, description=@d, price=@p, photo_path=@ph, duration_min=@dur WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("n", name);
        cmd.Parameters.AddWithValue("d", desc);
        cmd.Parameters.AddWithValue("p", price);
        cmd.Parameters.AddWithValue("ph", photo);
        cmd.Parameters.AddWithValue("dur", duration);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM services WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }
}
