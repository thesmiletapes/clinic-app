using System.Windows;
using System.Windows.Controls;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class AdminServicesWindowBedin : Window
{
    public AdminServicesWindowBedin()
    {
        InitializeComponent();
        LoadGrid();
    }

    private void LoadGrid() => ServicesGrid.ItemsSource = ServiceService.GetAll();

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;

        if (MessageBox.Show("Удалить услугу?", "Внимание",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        ServiceService.Delete(id);
        LoadGrid();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        new ServiceEditWindowBedin(null).ShowDialog();
        LoadGrid();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        new ServiceEditWindowBedin(id).ShowDialog();
        LoadGrid();
    }
}