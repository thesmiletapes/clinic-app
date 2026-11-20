using System.Windows;
using ClinicApp.Bedin.WPF.Services;

namespace ClinicApp.Bedin.WPF.Views;

public partial class DoctorEditWindowBedin : Window
{
    private readonly int? _doctorId; // null = добавление

    public DoctorEditWindowBedin(int? doctorId)
    {
        InitializeComponent();
        _doctorId = doctorId;

        if (_doctorId.HasValue)
        {
            HeaderText.Text = "Редактирование врача";
            var d = DoctorService.GetById(_doctorId.Value);
            if (d == null) { Close(); return; }

            FullNameBox.Text = d.FullName;
            SpecialtyBox.Text = d.Specialty;
            ExperienceBox.Text = d.Experience.ToString();
            QualificationBox.Text = d.Qualification;
            PhotoBox.Text = d.PhotoPath;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string fullName = FullNameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Укажите ФИО врача.");
                return;
            }

            int experience = int.Parse(ExperienceBox.Text);

            if (_doctorId.HasValue)
                DoctorService.Update(_doctorId.Value, fullName, SpecialtyBox.Text.Trim(),
                    experience, QualificationBox.Text.Trim(), PhotoBox.Text.Trim());
            else
                DoctorService.Insert(fullName, SpecialtyBox.Text.Trim(), experience,
                    QualificationBox.Text.Trim(), PhotoBox.Text.Trim());

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сохранения: " + ex.Message);
        }
    }
}