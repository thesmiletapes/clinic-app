using System.Windows;
using System.Windows.Controls;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class DoctorsWindowBedin : Window
{
    public DoctorsWindowBedin()
    {
        InitializeComponent();
        LoadDoctors();
    }

    private void LoadDoctors()
    {
        try
        {
            DoctorsList.ItemsSource = DoctorService.GetAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки списка врачей: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Book_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is int doctorId)
        {
            var bookWindow = new BookingWindowBedin(doctorId);
            if (bookWindow.ShowDialog() == true)
            {
                DialogResult = true;
                Close();
            }
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
