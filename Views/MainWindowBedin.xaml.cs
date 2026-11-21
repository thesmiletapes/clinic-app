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
        LoadNearestAppointment();
        Activated += (s, e) => LoadNearestAppointment();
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

    public void LoadNearestAppointment()
    {
        try
        {
            if (App.CurrentUser == null) return;
            var history = HistoryService.GetHistory(App.CurrentUser.Id);
            if (history.Count > 0)
            {
                var latest = history[0]; // Отсортировано по убыванию даты
                TbNearestAppointment.Text = $"{latest.ServiceName} - {latest.FormattedDate} (Врач: {latest.DoctorName})";
            }
            else
            {
                TbNearestAppointment.Text = "Пока нет записей";
            }
        }
        catch
        {
            TbNearestAppointment.Text = "Пока нет записей";
        }
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is int id)
        {
            new ServiceDetailsWindowBedin(id).ShowDialog();
            LoadNearestAppointment();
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

    private void NavDoctors_Click(object sender, RoutedEventArgs e)
    {
        new DoctorsWindowBedin().ShowDialog();
        LoadNearestAppointment();
    }

    private void NavAppointments_Click(object sender, RoutedEventArgs e)
    {
        new HistoryWindowBedin().ShowDialog();
        LoadNearestAppointment();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        App.CurrentUser = null;
        new LoginWindowBedin().Show();
        Close();
    }
}
