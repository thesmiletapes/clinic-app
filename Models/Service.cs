using System.IO;

namespace ClinicApp.Bedin.WPF.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string PhotoPath { get; set; } = "";
    public int DurationMinutes { get; set; }

    public string? FullPhotoPath
    {
        get
        {
            if (string.IsNullOrWhiteSpace(PhotoPath)) return null;
            string clean = PhotoPath.TrimStart('/', '\\');
            if (Path.IsPathRooted(PhotoPath) && File.Exists(PhotoPath)) return PhotoPath;
            string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, clean);
            if (File.Exists(full)) return full;
            if (File.Exists(clean)) return Path.GetFullPath(clean);
            return null;
        }
    }
}
