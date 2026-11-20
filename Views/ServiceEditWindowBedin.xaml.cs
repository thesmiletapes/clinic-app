using System.Windows;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class ServiceEditWindowBedin : Window
{
    private readonly int? _serviceId; // null = добавление, число = редактирование

    public ServiceEditWindowBedin(int? serviceId)
    {
        InitializeComponent();
        _serviceId = serviceId;

        if (_serviceId.HasValue)
        {
            HeaderText.Text = "Редактирование услуги";
            var s = ServiceService.GetById(_serviceId.Value);
            if (s == null) { Close(); return; }

            NameBox.Text = s.Name;
            PriceBox.Text = s.Price.ToString();
            DescBox.Text = s.Description;
            DurationBox.Text = s.DurationMinutes.ToString();
            PhotoBox.Text = s.PhotoPath;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string name = NameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Укажите название услуги.");
                return;
            }

            decimal price = decimal.Parse(PriceBox.Text);
            string desc = DescBox.Text.Trim();
            int duration = int.Parse(DurationBox.Text);
            string photo = PhotoBox.Text.Trim();

            if (_serviceId.HasValue)
                ServiceService.Update(_serviceId.Value, name, desc, price, photo, duration);
            else
                ServiceService.Insert(name, desc, price, photo, duration);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сохранения: " + ex.Message);
        }
    }
}