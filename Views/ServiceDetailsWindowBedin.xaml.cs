using System.Windows;
using System.Windows.Media.Imaging;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class ServiceDetailsWindowBedin : Window
{
    public ServiceDetailsWindowBedin(int serviceId)
    {
        InitializeComponent();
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
            // сокращение: при сбое загрузки изображения тихо оставляем стандартный плейсхолдер; позже заменим его на полноценный ресурс-плейсхолдер
        }
    }

    private void Book_Click(object sender, RoutedEventArgs e)
        => MessageBox.Show($"Запись на услугу «{ServiceName.Text}» будет доступна в разделе «Мои записи» (День 4).",
            "Запись", MessageBoxButton.OK, MessageBoxImage.Information);
}
