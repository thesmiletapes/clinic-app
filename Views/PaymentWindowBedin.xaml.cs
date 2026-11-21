using System.Windows;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class PaymentWindowBedin : Window
{
    private readonly int _doctorId;
    private readonly int _serviceId;
    private readonly decimal _price;
    private readonly DateTime _appointmentDate;

    public PaymentWindowBedin(int doctorId, string doctorName, int serviceId, string serviceName, decimal price, DateTime appointmentDate)
    {
        InitializeComponent();

        _doctorId = doctorId;
        _serviceId = serviceId;
        _price = price;
        _appointmentDate = appointmentDate;

        TbServiceName.Text = serviceName;
        TbDoctorName.Text = doctorName;
        TbDate.Text = appointmentDate.ToString("dd.MM.yyyy HH:mm");
        TbPrice.Text = $"{price:N0} ₽";
    }

    // Упрощенный конструктор по методичке (ID доктора, ID услуги, цена)
    public PaymentWindowBedin(int doctorId, int serviceId, decimal price)
        : this(doctorId, $"Врач #{doctorId}", serviceId, $"Услуга #{serviceId}", price, DateTime.Now.AddDays(1))
    {
    }

    private void Pay_Click(object sender, RoutedEventArgs e)
    {
        if (App.CurrentUser == null)
        {
            MessageBox.Show("Для оплаты необходимо войти в систему!", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(CardNumberBox.Text))
        {
            MessageBox.Show("Введите номер карты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            AppointmentService.CreatePaidAppointment(
                App.CurrentUser.Id,
                _doctorId,
                _serviceId,
                _price,
                _appointmentDate
            );

            MessageBox.Show("Оплата прошла успешно! Запись создана и внесена в вашу историю приёмов.",
                "Оплата принята", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка проведения платежа: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
