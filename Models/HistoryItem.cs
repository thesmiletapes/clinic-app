namespace ClinicApp.Bedin.WPF.Models;

public class HistoryItem
{
    public int AppointmentId { get; set; }
    public string DoctorName { get; set; } = "";
    public string DoctorSpecialty { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime AppointmentDate { get; set; }
    
    // ИЗЮМИНКА: Свойство года для фильтрации по году
    public int Year => AppointmentDate.Year;
    public string FormattedDate => AppointmentDate.ToString("dd.MM.yyyy HH:mm");
    public string Status { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string Conclusion { get; set; } = "";
    public string Recommendations { get; set; } = "";
}
