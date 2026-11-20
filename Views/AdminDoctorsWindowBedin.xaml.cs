using System.Windows;
using System.Windows.Controls;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class AdminDoctorsWindowBedin : Window
{
    public AdminDoctorsWindowBedin()
    {
        InitializeComponent();
        LoadGrid();
    }

    private void LoadGrid() => DoctorsGrid.ItemsSource = DoctorService.GetAll();

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;

        if (MessageBox.Show("Удалить врача?", "Внимание",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        DoctorService.Delete(id);
        LoadGrid();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        new DoctorEditWindowBedin(null).ShowDialog();
        LoadGrid();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        int id = (int)((Button)sender).Tag;
        new DoctorEditWindowBedin(id).ShowDialog();
        LoadGrid();
    }
}