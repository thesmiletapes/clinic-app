using System.Windows;
using ClinicApp.Bedin.WPF.Data;

namespace ClinicApp.Bedin.WPF.Views;

public partial class ConnectionTestWindowBedin : Window
{
    public ConnectionTestWindowBedin() => InitializeComponent();

    private void OnTestClick(object sender, RoutedEventArgs e)
    {
        var ok = Db.TestConnection();
        ResultText.Text = ok
            ? "OK — подключение работает"
            : "Ошибка — проверьте строку подключения";
        ResultText.Foreground = ok
            ? System.Windows.Media.Brushes.Green
            : System.Windows.Media.Brushes.Red;
    }
}