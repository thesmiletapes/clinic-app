using System.Windows;
using System.Windows.Controls;
using ClinicApp.Bedin.WPF.Models;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class MainWindowBedin : Window
{
    public MainWindowBedin(User? user = null)
    {
        InitializeComponent();
        var current = user ?? App.CurrentUser;
        if (current != null)
        {
            App.CurrentUser = current;
            TbWelcome.Text = $"Здравствуйте,\n{current.FullName}";

            if (current.Role == "admin")
            {
                AdminServicesButton.Visibility = Visibility.Visible;
                AdminDoctorsButton.Visibility  = Visibility.Visible;
            }
        }

        LoadServices();
    }

    private void LoadServices()
    {
        try
        {
            ServicesPanel.ItemsSource = ServiceService.GetAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки каталога услуг: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is int id)
        {
            new ServiceDetailsWindowBedin(id).ShowDialog();
        }
    }

    private void AdminServices_Click(object sender, RoutedEventArgs e)
    {
        new AdminServicesWindowBedin().ShowDialog();
        LoadServices();
    }

    private void AdminDoctors_Click(object sender, RoutedEventArgs e)
    {
        new AdminDoctorsWindowBedin().ShowDialog();
    }

    private void NavHome_Click(object sender, RoutedEventArgs e) => LoadServices();

    private void NavAppointments_Click(object sender, RoutedEventArgs e)
        => MessageBox.Show("Раздел «Мои записи» будет реализован в Дне 4.", "Информация");

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        App.CurrentUser = null;
        new LoginWindowBedin().Show();
        Close();
    }
}
