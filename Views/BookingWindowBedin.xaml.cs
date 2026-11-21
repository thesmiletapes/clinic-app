using System.Windows;
using System.Windows.Controls;
using ClinicApp.Bedin.WPF.Models;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class BookingWindowBedin : Window
{
    private int? _targetServiceId;

    public BookingWindowBedin(int? doctorId = null, int? serviceId = null)
    {
        InitializeComponent();

        _targetServiceId = serviceId;
        InitForm(doctorId, serviceId);
    }

    public BookingWindowBedin(int doctorId) : this((int?)doctorId, null)
    {
    }

    private void InitForm(int? doctorId, int? serviceId)
    {
        try
        {
            var doctors = DoctorService.GetAll();
            DoctorComboBox.ItemsSource = doctors;

            Doctor? targetDoctor = null;
            if (doctorId.HasValue)
            {
                targetDoctor = doctors.FirstOrDefault(d => d.Id == doctorId.Value);
            }
            else if (serviceId.HasValue)
            {
                var doc = DoctorService.GetDoctorByServiceId(serviceId.Value);
                if (doc != null)
                {
                    targetDoctor = doctors.FirstOrDefault(d => d.Id == doc.Id);
                }
            }

            DoctorComboBox.SelectedItem = targetDoctor ?? doctors.FirstOrDefault();

            // Доступные слоты времени
            TimeComboBox.ItemsSource = new List<string>
            {
                "09:00", "10:00", "11:30", "14:00", "15:30", "17:00"
            };
            TimeComboBox.SelectedIndex = 0;

            // Дата по умолчанию - завтрашний день
            AppointmentDatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка инициализации формы записи: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DoctorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DoctorComboBox.SelectedItem is not Doctor selectedDoctor)
        {
            ServiceComboBox.ItemsSource = null;
            TbPrice.Text = "0 ₽";
            return;
        }

        var services = ServiceService.GetByDoctorId(selectedDoctor.Id);
        ServiceComboBox.ItemsSource = services;

        if (_targetServiceId.HasValue)
        {
            var match = services.FirstOrDefault(s => s.Id == _targetServiceId.Value);
            if (match != null)
            {
                ServiceComboBox.SelectedItem = match;
            }
            else if (services.Count > 0)
            {
                ServiceComboBox.SelectedIndex = 0;
            }
            _targetServiceId = null;
        }
        else if (services.Count > 0)
        {
            ServiceComboBox.SelectedIndex = 0;
        }
    }

    private void ServiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ServiceComboBox.SelectedItem is Service service)
        {
            TbPrice.Text = $"{service.Price:N0} ₽";
        }
        else
        {
            TbPrice.Text = "0 ₽";
        }
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (DoctorComboBox.SelectedItem is not Doctor selectedDoctor)
        {
            MessageBox.Show("Пожалуйста, выберите врача!", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (ServiceComboBox.SelectedItem is not Service selectedService)
        {
            MessageBox.Show("Пожалуйста, выберите услугу!", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!AppointmentDatePicker.SelectedDate.HasValue)
        {
            MessageBox.Show("Пожалуйста, выберите дату приёма!", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Формирование даты и времени приёма
        DateTime selectedDate = AppointmentDatePicker.SelectedDate.Value;
        string timeStr = TimeComboBox.SelectedItem as string ?? "10:00";
        if (TimeSpan.TryParse(timeStr, out var timeSpan))
        {
            selectedDate = selectedDate.Date + timeSpan;
        }

        // Переход к окну оплаты
        var paymentWindow = new PaymentWindowBedin(
            selectedDoctor.Id,
            selectedDoctor.FullName,
            selectedService.Id,
            selectedService.Name,
            selectedService.Price,
            selectedDate
        );

        if (paymentWindow.ShowDialog() == true)
        {
            DialogResult = true;
            Close();
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
