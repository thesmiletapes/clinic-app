using System.Windows;
using Npgsql;
using ClinicApp.Bedin.WPF.Data;

namespace ClinicApp.Bedin.WPF.Views;

public partial class RegisterWindowBedin : Window
{
    public RegisterWindowBedin() => InitializeComponent();

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        // Сбор данных
        string lastName = TbLastName.Text.Trim();
        string firstName = TbFirstName.Text.Trim();
        string email = TbEmail.Text.Trim();
        string login = TbLogin.Text.Trim();
        string password = PbPassword.Password;

        // Проверка на пустоту
        if (string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password))
        {
            ErrorText.Text = "Заполните все поля!";
            return;
        }

        // Валидация Email
        if (!email.Contains('@'))
        {
            ErrorText.Text = "Введите корректный Email!";
            return;
        }

        // Проверка длины пароля
        if (password.Length < 6)
        {
            ErrorText.Text = "Пароль должен быть не менее 6 символов!";
            return;
        }

        // Сохранение в БД
        try
        {
            using var conn = Db.Open();
            string sql = "INSERT INTO users (last_name, first_name, email, login, password_hash, role) " +
                         "VALUES (@ln, @fn, @em, @l, @p, 'patient')";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("ln", lastName);
            cmd.Parameters.AddWithValue("fn", firstName);
            cmd.Parameters.AddWithValue("em", email);
            cmd.Parameters.AddWithValue("l", login);
            cmd.Parameters.AddWithValue("p", password);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Регистрация успешна! Теперь вы можете войти.",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            var loginWindow = new LoginWindowBedin();
            loginWindow.Show();
            Close();
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            ErrorText.Text = "Пользователь с таким логином или email уже существует!";
        }
        catch (Exception ex)
        {
            ErrorText.Text = "Ошибка БД: " + ex.Message;
        }
    }

    private void BackToLogin_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindowBedin();
        loginWindow.Show();
        Close();
    }
}