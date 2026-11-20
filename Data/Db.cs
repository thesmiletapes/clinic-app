using Npgsql;

namespace ClinicApp.Bedin.WPF.Data;

public static class Db
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=clinic_bedin;" +
        "Username=clinic_admin_bedin;" +
        "Password=Kx7mR2vQ9pL4wN8tY3hF6zB1cJ5dS0gA";

    public static NpgsqlConnection Open()
    {
        var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static bool TestConnection()
    {
        try
        {
            using var conn = Open();
            using var cmd = new NpgsqlCommand("SELECT 1", conn);
            return (int?)cmd.ExecuteScalar() == 1;
        }
        catch
        {
            return false;
        }
    }
}
