using System.Windows;
using ClinicApp.Bedin.WPF.Models;

namespace ClinicApp.Bedin.WPF.Views;

public partial class MainWindowBedin : Window
{
    private readonly User _currentUser;

    public MainWindowBedin(User user)
    {
        InitializeComponent();
        _currentUser = user;
        TbWelcome.Text = $"Здравствуйте, {_currentUser.FullName}";
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var login = new LoginWindowBedin();
        login.Show();
        Close();
    }
}