using System.Windows;
using System.Windows.Controls;
using ClinicApp.Bedin.WPF.Models;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class HistoryWindowBedin : Window
{
    // ИЗЮМИНКА: Фильтр по году (выпадающий список с подсветкой выбранного года цветом #FF6E00)
    private readonly int _patientId;
    private bool _isInitialized;

    public HistoryWindowBedin()
    {
        InitializeComponent();

        _patientId = App.CurrentUser?.Id ?? 1;
        InitFilterAndLoad();
    }

    private void InitFilterAndLoad()
    {
        try
        {
            // ИЗЮМИНКА: Заполнение ComboBox уникальными годами приёмов из БД
            var years = HistoryService.GetYears(_patientId);

            YearFilterCombo.Items.Clear();
            YearFilterCombo.Items.Add("Все годы");

            foreach (int year in years)
            {
                YearFilterCombo.Items.Add(year.ToString());
            }

            _isInitialized = true;
            YearFilterCombo.SelectedIndex = 0; // По умолчанию показываем все годы (триггерит YearFilter_Changed)
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки истории приёмов: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ИЗЮМИНКА: Обработчик смены выбранного года в ComboBox
    private void YearFilter_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_isInitialized || YearFilterCombo.SelectedItem == null) return;

        string selected = YearFilterCombo.SelectedItem.ToString() ?? "";
        if (selected == "Все годы" || !int.TryParse(selected, out int year))
        {
            LoadHistory(null);
        }
        else
        {
            LoadHistory(year);
        }
    }

    private void LoadHistory(int? year)
    {
        try
        {
            var records = HistoryService.GetHistory(_patientId, year);
            HistoryList.ItemsSource = records;

            TbRecordsCount.Text = $"Всего записей: {records.Count}";
            EmptyStateBorder.Visibility = records.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка фильтрации данных: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ResetFilter_Click(object sender, RoutedEventArgs e)
    {
        YearFilterCombo.SelectedIndex = 0;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
