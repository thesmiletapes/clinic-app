using System.IO;

namespace ClinicApp.Bedin.WPF.Models;

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public int Experience { get; set; }
    public string Qualification { get; set; } = "";
    public string PhotoPath { get; set; } = "";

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
