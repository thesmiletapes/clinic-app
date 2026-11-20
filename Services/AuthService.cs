using ClinicApp.Bedin.WPF.Data;
using ClinicApp.Bedin.WPF.Models;
using Npgsql;

namespace ClinicApp.Bedin.WPF.Services;

public static class AuthService
{
    public static User? Login(string login, string password)
    {
        using var conn = Db.Open();

        string sql = "SELECT id, login, last_name || ' ' || first_name, role " +
                     "FROM users WHERE login = @l AND password_hash = @p";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("l", login);
        cmd.Parameters.AddWithValue("p", password);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new User(
                Id: reader.GetInt32(0),
                Login: reader.GetString(1),
                FullName: reader.GetString(2),
                Role: reader.GetString(3)
            );
        }
        return null;
    }
}