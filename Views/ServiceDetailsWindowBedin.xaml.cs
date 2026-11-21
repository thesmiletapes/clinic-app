using System.Windows;
using System.Windows.Media.Imaging;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class ServiceDetailsWindowBedin : Window
{
    private int _serviceId;

    public ServiceDetailsWindowBedin(int serviceId)
    {
        InitializeComponent();
        _serviceId = serviceId;
        LoadData(serviceId);
    }

    private void LoadData(int id)
    {
        var service = ServiceService.GetById(id);
        if (service == null) return;

        ServiceName.Text = service.Name;
        ServicePrice.Text = $"{service.Price:N0} руб.";
        ServiceDesc.Text = string.IsNullOrWhiteSpace(service.Description)
            ? "Описание не указано."
            : service.Description;
        ServiceDuration.Text = service.DurationMinutes > 0
            ? $"Продолжительность: {service.DurationMinutes} мин."
            : "Продолжительность не указана";

        try
        {
            if (!string.IsNullOrWhiteSpace(service.FullPhotoPath))
                ServiceImage.Source = new BitmapImage(new Uri(service.FullPhotoPath, UriKind.Absolute));
        }
        catch
        {
            // сокращение: при сбое загрузки изображения тихо оставляем стандартный плейсхолдер
        }
    }

    private void Book_Click(object sender, RoutedEventArgs e)
    {
        var bookWindow = new BookingWindowBedin(serviceId: _serviceId);
        if (bookWindow.ShowDialog() == true)
        {
            DialogResult = true;
            Close();
        }
    }
}
