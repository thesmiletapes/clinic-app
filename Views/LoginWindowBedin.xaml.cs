using System.Windows;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class LoginWindowBedin : Window
{
    public LoginWindowBedin() => InitializeComponent();

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ErrorText.Text = "Заполните все поля!";
            return;
        }

        var user = AuthService.Login(login, password);

        if (user != null)
        {
            App.CurrentUser = user;
            var main = new MainWindowBedin(user);
            main.Show();
            Close();
        }
        else
        {
            ErrorText.Text = "Неверный логин или пароль";
        }
    }

    private void GoToRegister_Click(object sender, RoutedEventArgs e)
    {
        var reg = new RegisterWindowBedin();
        reg.Show();
        Close();
    }
}