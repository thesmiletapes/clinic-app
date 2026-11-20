using System.Windows;
using ClinicApp.Bedin.WPF.Models;

namespace ClinicApp.Bedin.WPF;

public partial class App : Application
{
    // Текущий вошедший пользователь; устанавливается при логине
    public static User? CurrentUser { get; set; }
}
